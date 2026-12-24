namespace RedSaw.CommandLineInterface
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true, Inherited = false)]
	public class DebugObjectAttribute : System.Attribute
	{
		public string Title { get; protected set; }

		public DebugObjectAttribute(string title)
		{
			((DebugObjectAttribute)(this)).Title = (string)(title);
		}

		public DebugObjectAttribute()
		{
			((DebugObjectAttribute)(this)).Title = (string)(null);
		}
	}
}
