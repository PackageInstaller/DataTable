namespace RedSaw.CommandLineInterface
{
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class DebugInfoAttribute : System.Attribute
	{
		public string Key { get; protected set; }

		public string Color { get; set; }

		public DebugInfoAttribute(string key)
		{
			((DebugInfoAttribute)(this)).Key = (string)(key);
			((DebugInfoAttribute)(this)).Color = (string)("#ffffff");
		}

		public DebugInfoAttribute()
		{
			((DebugInfoAttribute)(this)).Key = (string)(string.Empty);
			((DebugInfoAttribute)(this)).Color = (string)("#ffffff");
		}
	}
}
