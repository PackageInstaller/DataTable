namespace Exceptionless.Models.Data
{
	public class ManualStackingInfo
	{
		public string Title { get; set; }

		public IDictionary<string, string> SignatureData { get; set; }

		public ManualStackingInfo()
		{
			SignatureData = new Dictionary<string, string>();
		}

		public ManualStackingInfo(string title)
			: this()
		{
			if (!string.IsNullOrWhiteSpace(title))
			{
				Title = title.Trim();
			}
		}

		public ManualStackingInfo(string title, IDictionary<string, string> signatureData)
			: this(title)
		{
			if (signatureData != null && signatureData.Count > 0)
			{
				SignatureData.AddRange(signatureData);
			}
		}

		public ManualStackingInfo(IDictionary<string, string> signatureData)
			: this(null, signatureData)
		{
		}
	}
}
