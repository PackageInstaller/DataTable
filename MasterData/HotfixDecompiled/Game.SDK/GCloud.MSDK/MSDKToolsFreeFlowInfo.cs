namespace GCloud.MSDK
{
	public class MSDKToolsFreeFlowInfo : JsonSerializable
	{
		private string ipAll;

		private string ipConnect;

		private int isFree;

		private int ccType;

		[JsonProp("ip_all")]
		public string IPAll
		{
			get
			{
				return ipAll;
			}
			set
			{
				ipAll = value;
			}
		}

		[JsonProp("ipConnect")]
		public string IPConnect
		{
			get
			{
				return ipConnect;
			}
			set
			{
				ipConnect = value;
			}
		}

		[JsonProp("is_free")]
		public int ISFree
		{
			get
			{
				return isFree;
			}
			set
			{
				isFree = value;
			}
		}

		[JsonProp("cc_type")]
		public int CCType
		{
			get
			{
				return ccType;
			}
			set
			{
				ccType = value;
			}
		}

		public MSDKToolsFreeFlowInfo()
		{
		}

		public MSDKToolsFreeFlowInfo(string param)
			: base(param)
		{
		}

		public MSDKToolsFreeFlowInfo(object json)
			: base(json)
		{
		}
	}
}
