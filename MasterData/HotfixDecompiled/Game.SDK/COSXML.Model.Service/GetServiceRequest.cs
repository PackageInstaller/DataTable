namespace COSXML.Model.Service
{
	public sealed class GetServiceRequest : CosRequest
	{
		public string host { get; set; }

		public GetServiceRequest()
		{
			method = "GET";
			path = "/";
			host = "service.cos.myqcloud.com";
		}

		public override string GetHost()
		{
			return host;
		}

		public override RequestBody GetRequestBody()
		{
			return null;
		}

		public override void CheckParameters()
		{
		}
	}
}
