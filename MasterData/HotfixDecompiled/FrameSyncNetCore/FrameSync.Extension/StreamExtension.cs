namespace FrameSync.Extension
{
	public static class StreamExtension
	{
		public static long CopyTo(this Stream source, Stream destination)
		{
			byte[] array = new byte[2048];
			long num = 0L;
			int num2;
			while ((num2 = source.Read(array, 0, array.Length)) > 0)
			{
				destination.Write(array, 0, num2);
				num += num2;
			}
			return num;
		}
	}
}
