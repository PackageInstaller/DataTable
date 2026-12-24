namespace Unity.IO.Archive
{
	[NativeHeader("Runtime/VirtualFileSystem/ArchiveFileSystem/ArchiveFileHandle.h")]
	[RequiredByNativeCode]
	public struct ArchiveFileInfo
	{
		public string Filename;

		public ulong FileSize;
	}
}
