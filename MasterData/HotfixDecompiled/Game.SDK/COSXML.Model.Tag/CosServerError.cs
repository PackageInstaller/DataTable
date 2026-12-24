namespace COSXML.Model.Tag
{
	[XmlRoot("Error")]
	public sealed class CosServerError
	{
		[XmlElement("Code")]
		public string code;

		[XmlElement("Message")]
		public string message;

		[XmlElement("Resource")]
		public string resource;

		[XmlElement("RequestId")]
		public string requestId;

		[XmlElement("TraceId")]
		public string traceId;
	}
}
