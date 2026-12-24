namespace UnityEngine.Android
{
	public class AndroidAssetPackInfo
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string <name>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly AndroidAssetPackStatus <status>k__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly ulong <size>k__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ulong <bytesDownloaded>k__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly float <transferProgress>k__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly AndroidAssetPackError <error>k__BackingField;

		internal AndroidAssetPackInfo(string name, AndroidAssetPackStatus status, ulong size, ulong bytesDownloaded, float transferProgress, AndroidAssetPackError error)
		{
			<name>k__BackingField = name;
			<status>k__BackingField = status;
			<size>k__BackingField = size;
			<bytesDownloaded>k__BackingField = bytesDownloaded;
			<transferProgress>k__BackingField = transferProgress;
			<error>k__BackingField = error;
		}
	}
}
