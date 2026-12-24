namespace RedSaw.CommandLineInterface
{
	[MeansImplicitUse]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
	public class CommandAttribute : System.Attribute
	{
		public int ConfigGroup = 1;

		public string Desc { get; set; }

		public string Tag { get; set; }

		public int Privoty { get; set; }

		public CommandAttribute(string desc, int privoty = 0)
		{
			((CommandAttribute)(this)).Tag = (string)(null);
			((CommandAttribute)(this)).Privoty = (privoty);
			((CommandAttribute)(this)).Desc = (string)(desc);
		}

		public CommandAttribute(string desc)
		{
			((CommandAttribute)(this)).Tag = (string)(null);
			((CommandAttribute)(this)).Desc = (string)(desc);
		}

		public CommandAttribute()
		{
			((CommandAttribute)(this)).Tag = (string)(null);
			((CommandAttribute)(this)).Desc = (string)("command has no description");
		}
	}
}
