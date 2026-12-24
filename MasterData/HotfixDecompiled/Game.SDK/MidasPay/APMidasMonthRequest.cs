namespace MidasPay
{
	public class APMidasMonthRequest : APMidasBaseRequest
	{
		public enum SERVICE_TYPE
		{
			SERVICETYPE_NORMAL = 1,
			SERVICETYPE_RENEW,
			SERVICETYPE_UPGRADE
		}

		[JsonProp("serviceCode")]
		public string serviceCode = "";

		[JsonProp("serviceName")]
		public string serviceName = "";

		[JsonProp("serviceType")]
		public int serviceType = 1;

		[JsonProp("autoPay")]
		public bool autoPay;
	}
}
