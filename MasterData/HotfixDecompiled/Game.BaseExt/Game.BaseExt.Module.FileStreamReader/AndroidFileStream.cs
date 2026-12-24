namespace Game.BaseExt.Module.FileStreamReader
{
	public class AndroidFileStream
	{
		[DllImport("FileStreamNative")]
		public static extern void ReleaseAll();

		[DllImport("FileStreamNative")]
		public static extern int OpenFile(int index, string fileName);

		[DllImport("FileStreamNative")]
		public static extern void Mkdir(string pathName);

		[DllImport("FileStreamNative")]
		public unsafe static extern int WriteFile(int index, string fileName, byte* data, long offset, int length);

		[DllImport("FileStreamNative")]
		public static extern void CloseFile(int index);

		[DllImport("FileStreamNative")]
		public static extern int GetLength(int index, string fileName);

		[DllImport("FileStreamNative")]
		public unsafe static extern int ReadAssetsBytesWithOffset(int index, string fileName, byte* result, long offset, int length);

		[DllImport("FileStreamNative")]
		public static extern void JNIReleaseAll();

		[DllImport("FileStreamNative")]
		public static extern void JNICloseFile(int index);

		[DllImport("FileStreamNative")]
		public static extern int JNIGetLength(int index, string fileName);

		[DllImport("FileStreamNative")]
		public unsafe static extern int JNIReadAssetsBytesWithOffset(int index, string fileName, byte* result, long offset, int length);
	}
}
