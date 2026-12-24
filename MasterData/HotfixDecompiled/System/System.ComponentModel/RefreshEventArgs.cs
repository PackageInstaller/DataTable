namespace System.ComponentModel
{
	public class RefreshEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly object <ComponentChanged>k__BackingField;

		[CompilerGenerated]
		private readonly Type <TypeChanged>k__BackingField;

		public RefreshEventArgs(object componentChanged)
		{
			<ComponentChanged>k__BackingField = componentChanged;
			<TypeChanged>k__BackingField = componentChanged.GetType();
		}

		public RefreshEventArgs(Type typeChanged)
		{
			<TypeChanged>k__BackingField = typeChanged;
		}
	}
}
