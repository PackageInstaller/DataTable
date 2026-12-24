namespace MidasPay
{
	[Serializable]
	public class APMidasGoodsRequest : APMidasBaseRequest
	{
		public enum TOKEN_TYPE
		{
			GETTOKENTYPE_SERVER = 1,
			GETTOKENTYPE_SDK,
			GETTOKENTYPE_CLIENT,
			GETTOKENTYPE_SHOPPING_CART
		}

		[JsonProp("tokenType")]
		public int tokenType = -1;

		[JsonProp("goodsTokenUrl")]
		public string goodsTokenUrl;

		[JsonProp("developerPayload")]
		public string developerPayload;

		[JsonProp("isReceiptMode")]
		public bool isReceiptMode;
	}
}
