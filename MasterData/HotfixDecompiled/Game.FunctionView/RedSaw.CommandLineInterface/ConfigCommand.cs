namespace RedSaw.CommandLineInterface
{
	public class ConfigCommand : Command
	{
		public readonly string parametersString;

		public ConfigCommand(string name, string description, string tag, MethodInfo method, int configGroup)
			: base(name, description, tag, method, configGroup, 0)
		{
			parametersString = name.Replace("_", " ");
		}

		public override string TransInputTxt(string inputTxt)
		{
			return ZString.Format((string)("{0} {1}"), (string)(((StackCallable)(this)).GetKey()), (string)(parametersString));
		}
	}
}
