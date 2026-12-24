namespace System
{
	public class ResolveEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly Assembly <RequestingAssembly>k__BackingField;

		public string Name { get; }

		public ResolveEventArgs(string name)
		{
			Name = name;
		}

		public ResolveEventArgs(string name, Assembly requestingAssembly)
		{
			Name = name;
			<RequestingAssembly>k__BackingField = requestingAssembly;
		}
	}
}
