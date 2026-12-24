namespace COSXML.Model
{
	public class CosDataResult<T> : CosResult
	{
		protected T _data;

		internal override void ParseResponseBody(Stream inputStream, string contentType, long contentLength)
		{
			if (contentLength != 0L)
			{
				_data = XmlParse.Deserialize<T>(inputStream);
			}
		}

		public override string GetResultInfo()
		{
			string text = base.GetResultInfo();
			MethodInfo method = typeof(T).GetMethod("GetInfo");
			if (method != null && _data != null)
			{
				text = text + "\n" + method.Invoke(_data, null);
			}
			return text;
		}
	}
}
