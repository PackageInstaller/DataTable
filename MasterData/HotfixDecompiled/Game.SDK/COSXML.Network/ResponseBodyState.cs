namespace COSXML.Network
{
	public class ResponseBodyState
	{
		public Stream inputStream;

		public byte[] buffer;

		public long completed;

		public EndResponseBody endResponseBody;

		public void Clear()
		{
			if (inputStream != null)
			{
				inputStream.Close();
			}
			if (buffer != null)
			{
				buffer = null;
			}
		}
	}
}
