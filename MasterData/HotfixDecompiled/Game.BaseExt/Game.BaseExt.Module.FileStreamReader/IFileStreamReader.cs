namespace Game.BaseExt.Module.FileStreamReader
{
	public interface IFileStreamReader
	{
		void MkDir(string path);

		int OpenFile(int fileIndex, string filePath);

		void CloseFile(int fileIndex);

		void CopyFile(short fileIndex, string sourcePath, string targetPath);

		byte[] LoadFromFile(short fileIndex, long position, int length);

		byte[] LoadAllBytes(short fileIndex);

		int GetFileLength(short fileIndex);

		void LoadAllBytes(short fileIndex, byte[] buffer, int length);

		void Release();
	}
}
