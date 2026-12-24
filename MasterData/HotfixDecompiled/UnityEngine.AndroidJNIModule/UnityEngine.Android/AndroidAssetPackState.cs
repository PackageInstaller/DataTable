namespace UnityEngine.Android
{
	public class AndroidAssetPackState
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string <name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly AndroidAssetPackStatus <status>k__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly AndroidAssetPackError <error>k__BackingField;

		internal AndroidAssetPackState(string name, AndroidAssetPackStatus status, AndroidAssetPackError error)
		{
			<name>k__BackingField = name;
			<status>k__BackingField = status;
			<error>k__BackingField = error;
		}
	}
}
