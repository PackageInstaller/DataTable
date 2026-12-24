namespace COSXML.Model
{
	public class CosDataStringResult : CosResult
	{
		protected string _data;

		internal override void ParseResponseBody(Stream inputStream, string contentType, long contentLength)
		{
			if (contentLength != 0L)
			{
				using (BinaryReader binaryReader = new BinaryReader(inputStream))
				{
					char[] value = binaryReader.ReadChars((int)contentLength);
					_data = new string(value);
				}
			}
		}
	}
}
