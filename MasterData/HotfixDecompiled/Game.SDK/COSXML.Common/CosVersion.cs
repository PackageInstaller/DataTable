namespace COSXML.Common
{
	public sealed class CosVersion
	{
		private static string SDKVersion = "5.4.42.0";

		public static string GetUserAgent()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("cos-net-sdk").Append('.').Append(SDKVersion);
			return stringBuilder.ToString();
		}
	}
}
