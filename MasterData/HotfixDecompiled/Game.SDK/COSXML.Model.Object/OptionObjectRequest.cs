namespace COSXML.Model.Object
{
	public sealed class OptionObjectRequest : ObjectRequest
	{
		private string origin;

		private string accessControlMethod;

		public OptionObjectRequest(string bucket, string key, string origin, string accessControlMethod)
			: base(bucket, key)
		{
			method = "OPTIONS";
			this.origin = origin;
			if (accessControlMethod != null)
			{
				this.accessControlMethod = accessControlMethod.ToUpper();
			}
		}

		public void SetAccessControlHeaders(List<string> accessControlHeaders)
		{
			if (accessControlHeaders == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string accessControlHeader in accessControlHeaders)
			{
				if (accessControlHeader != null)
				{
					stringBuilder.Append(accessControlHeader).Append(",");
				}
			}
			string text = stringBuilder.ToString();
			if (text.EndsWith(","))
			{
				text = text.Substring(0, text.Length - 1);
				SetRequestHeader("Access-Control-Request-Headers", text);
			}
		}

		public override void CheckParameters()
		{
			if (origin == null)
			{
				throw new CosClientException(10000, "origin = null");
			}
			if (accessControlMethod == null)
			{
				throw new CosClientException(10000, "accessControlMethod = null");
			}
			base.CheckParameters();
		}

		protected override void InteranlUpdateHeaders()
		{
			try
			{
				headers.Add("Origin", origin);
			}
			catch (ArgumentException)
			{
				headers["Origin"] = origin;
			}
			try
			{
				headers.Add("Access-Control-Request-Method", accessControlMethod);
			}
			catch (ArgumentException)
			{
				headers["Access-Control-Request-Method"] = accessControlMethod;
			}
		}
	}
}
