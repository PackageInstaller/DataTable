namespace RedSaw.CommandLineInterface
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public class CommandValueParserAttribute : System.Attribute
	{
		public readonly System.Type type;

		public string Alias { get; set; }

		public CommandValueParserAttribute(System.Type type)
		{
			this.type = type;
			((CommandValueParserAttribute)(this)).Alias = (string)(null);
		}
	}
}
