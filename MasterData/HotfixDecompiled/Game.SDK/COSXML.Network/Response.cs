namespace COSXML.Network
{
	public class Response
	{
		public int Code { get; set; }

		public string Message { get; set; }

		public Dictionary<string, List<string>> Headers { get; set; }

		public long ContentLength { get; set; }

		public string ContentType { get; set; }

		public ResponseBody Body { get; set; }

		public virtual void HandleResponseHeader()
		{
		}

		public virtual void OnFinish(bool isSuccess, Exception ex)
		{
		}
	}
}
