namespace MidasPay
{
	[Serializable]
	public class APMidasBaseRequest : JsonSerializable
	{
		public const string WECHAT = "wechat";

		public const string BANK = "bank";

		public const string QQWALLET = "qqwallet";

		public const string GOOGLEPLAY = "googleplay";

		public const string APPLEIAP = "APPLEIAP";

		[JsonProp("offerId")]
		public string offerId;

		[JsonProp("openId")]
		public string openId;

		[JsonProp("openKey")]
		public string openKey;

		[JsonProp("zoneId")]
		public string zoneId;

		[JsonProp("sessionId")]
		public string sessionId;

		[JsonProp("sessionType")]
		public string sessionType;

		[JsonProp("pf")]
		public string pf;

		[JsonProp("pfKey")]
		public string pfKey;

		[JsonProp("goodsZoneId")]
		public string goodsZoneId;

		[JsonProp("productId")]
		public string productId;

		[JsonProp("payItem")]
		public string payItem;

		[JsonProp("saveValue")]
		public string saveValue;

		[JsonProp("appExtends")]
		public string appExtends;

		[JsonProp("channelExtras")]
		public string channelExtras;

		[JsonProp("productList")]
		public List<string> productList;

		[JsonProp("currencyType")]
		public string currencyType;

		[JsonProp("country")]
		public string country;

		[JsonProp("payChannel")]
		public string payChannel;

		private string acctType = "common";

		[JsonProp("stopPaymentAfterReproviding")]
		public bool stopPaymentAfterReproviding;

		[JsonProp("useOrderTransparentMode")]
		public bool useOrderTransparentMode = true;

		[JsonProp("quantity")]
		public int quantity = 1;

		[JsonProp("timeoutLimit")]
		public double timeoutLimit;

		[JsonProp("extras")]
		public string extras;

		[JsonProp("mobileInfo")]
		public string mobileInfo;

		[JsonProp("mobileInfoLen")]
		public string mobileInfoLen;
	}
}
