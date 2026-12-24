namespace MidasPay
{
	public class APMidasGetInfoResult : JsonSerializable
	{
		[JsonProp("type")]
		public string type = "mp";

		[JsonProp("ret")]
		public int ret;

		public APMidasGetInfoResult(string param)
			: base(param)
		{
		}

		public APMidasGetInfoResult(object json)
			: base(json)
		{
		}
	}
}
