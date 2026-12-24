namespace MidasPay
{
	[Serializable]
	public class APMidasResponse : JsonSerializable
	{
		[JsonProp("resultCode")]
		public int resultCode;

		[JsonProp("resultInerCode")]
		public string resultInerCode;

		[JsonProp("realSaveNum")]
		public string realSaveNum;

		[JsonProp("payChannel")]
		public string payChannel;

		[JsonProp("resultMsg")]
		public string resultMsg;

		[JsonProp("appExtends")]
		public string appExtends;

		[JsonProp("reqType")]
		public string reqType;

		[JsonProp("payReserve1")]
		public string payReserve1;

		[JsonProp("payReserve2")]
		public string payReserve2;

		[JsonProp("payReserve3")]
		public string payReserve3;

		public APMidasResponse(string param)
			: base(param)
		{
		}

		public APMidasResponse(object json)
			: base(json)
		{
		}
	}
}
