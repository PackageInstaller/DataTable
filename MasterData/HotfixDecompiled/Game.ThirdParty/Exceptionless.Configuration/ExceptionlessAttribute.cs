namespace Exceptionless.Configuration
{
	[AttributeUsage(AttributeTargets.Assembly)]
	public class ExceptionlessAttribute : Attribute
	{
		public string ServerUrl { get; set; }

		public string ApiKey { get; set; }

		public bool Enabled { get; set; }

		public ExceptionlessAttribute(string apiKey)
		{
			ApiKey = apiKey;
			Enabled = true;
		}
	}
}
