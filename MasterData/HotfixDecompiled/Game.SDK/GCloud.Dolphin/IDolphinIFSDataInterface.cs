namespace GCloud.Dolphin
{
	public interface IDolphinIFSDataInterface
	{
		bool Init(DataIFSInitInfo initinfo);

		bool Uninit();

		bool IsFileNewestInIFS(string fileName);

		uint GetLastError();

		string GetIFSPath(bool bIfsInAPK);

		string GetFileName(uint fileId);

		uint GetFileId(string fileName);

		uint GetFileSize(uint fileId);

		bool IsDirectory(uint fileId);

		bool Read(uint fileId, ulong offsetInFile, byte[] buff, ref uint readlength);
	}
}
