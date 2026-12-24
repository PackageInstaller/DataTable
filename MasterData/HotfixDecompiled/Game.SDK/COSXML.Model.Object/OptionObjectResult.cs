namespace COSXML.Model.Object
{
	public sealed class OptionObjectResult : CosResult
	{
		public string accessControlAllowOrigin;

		public long accessControlMaxAge;

		public List<string> accessControlAllowHeaders;

		public List<string> accessControlAllowMethods;

		public List<string> accessControlAllowExposeHeaders;

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("Access-Control-Allow-Origin", out var value);
			if (value != null && value.Count > 0)
			{
				accessControlAllowOrigin = value[0];
			}
			responseHeaders.TryGetValue("Access-Control-Max-Age", out value);
			if (value != null && value.Count > 0)
			{
				long.TryParse(value[0], out accessControlMaxAge);
			}
			responseHeaders.TryGetValue("Access-Control-Allow-Methods", out value);
			if (value != null && value.Count > 0)
			{
				accessControlAllowMethods = new List<string>(value[0].Split(','));
			}
			responseHeaders.TryGetValue("Access-Control-Allow-Headers", out value);
			if (value != null && value.Count > 0)
			{
				accessControlAllowHeaders = new List<string>(value[0].Split(','));
			}
			responseHeaders.TryGetValue("Access-Control-Expose-Headers", out value);
			if (value != null && value.Count > 0)
			{
				accessControlAllowExposeHeaders = new List<string>(value[0].Split(','));
			}
		}

		public override string GetResultInfo()
		{
			return base.GetResultInfo() + "\n" + accessControlAllowOrigin;
		}
	}
}
