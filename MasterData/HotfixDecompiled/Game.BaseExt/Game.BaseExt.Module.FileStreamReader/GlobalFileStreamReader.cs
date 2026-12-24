namespace Game.BaseExt.Module.FileStreamReader
{
	public static class GlobalFileStreamReader
	{
		public static IFileStreamReader FileStreamReader;

		static GlobalFileStreamReader()
		{
			FileStreamReader = new AndroidFileStreamReader();
		}
	}
}
