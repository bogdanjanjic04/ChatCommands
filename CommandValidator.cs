using ChatCommands.Util;
using StardewModdingAPI;
using System.Reflection;

namespace ChatCommands
{
    /// <summary>Checks whether a command is a real SMAPI command, and can invoke it directly.</summary>
    /// <remarks>
    ///     Reflecting into SMAPI internals is discouraged, but we need to know if the command is real or not :).
    ///     As of SMAPI 4.0 (Stardew Valley 1.6), <see cref="ICommandHelper" /> no longer exposes a public
    ///     <c>Trigger</c> method, so we look up the registered <c>Command</c> ourselves and invoke its
    ///     public <c>Callback</c> delegate directly - this mirrors exactly what SMAPI's own console does
    ///     internally (see SMAPI's <c>SCore.cs</c>, which calls <c>command.Callback.Invoke(name, args)</c>).
    /// </remarks>
    internal class CommandValidator
    {
        private readonly object commandManager;
        private readonly MethodInfo commandManagerGet;
        private readonly PropertyInfo commandCallbackProperty;

        public CommandValidator(ICommandHelper helper)
        {
            // SMAPI's CommandHelper still stores its CommandManager in a private field of this name.
            FieldInfo info = helper.GetType()
                .GetField("CommandManager", BindingFlags.NonPublic | BindingFlags.Instance);

            this.commandManager = info?.GetValue(helper);
            this.commandManagerGet = this.commandManager?.GetType()
                .GetMethod("Get", BindingFlags.Public | BindingFlags.Instance);

            // The internal Command class returned by Get(...) exposes a public Callback property.
            this.commandCallbackProperty = this.commandManagerGet?.ReturnType
                .GetProperty("Callback", BindingFlags.Public | BindingFlags.Instance);
        }

        public bool IsValidCommand(string input)
        {
            string first = Utils.ParseArgs(input)[0];
            switch (first)
            {
                //change help to halp
                case "halp":
                    return true;

                case "help":
                    return false;
                //disallow use of /w and /r
                case "w":
                case "r":
                    return false;

                default:
                    return this.GetCommandObject(first) != null;
            }
        }

        /// <summary>Look up the registered SMAPI command object by name, or <c>null</c> if none exists.</summary>
        private object GetCommandObject(string name)
        {
            return this.commandManagerGet?.Invoke(this.commandManager, new object[] { name });
        }

        /// <summary>Invoke a registered SMAPI console command directly, bypassing the removed <c>ICommandHelper.Trigger</c> API.</summary>
        /// <param name="name">The command name (first word of the input).</param>
        /// <param name="args">The remaining arguments.</param>
        /// <returns>Whether a matching command was found and invoked.</returns>
        public bool TryInvoke(string name, string[] args)
        {
            object command = this.GetCommandObject(name);
            if (command == null || this.commandCallbackProperty == null)
                return false;

            if (this.commandCallbackProperty.GetValue(command) is not System.Action<string, string[]> callback)
                return false;

            callback.Invoke(name, args);
            return true;
        }
    }
}

