namespace GCloud.MSDK
{
	public class MSDKWebViewRet : MSDKBaseRet
	{
		private int msgType;

		private string msgJsonData;

		private float embedProgress;

		private string embedUrl;

		[JsonProp("msgType")]
		public int MsgType
		{
			get
			{
				return msgType;
			}
			set
			{
				msgType = value;
			}
		}

		[JsonProp("msgJsonData")]
		public string MsgJsonData
		{
			get
			{
				return msgJsonData;
			}
			set
			{
				msgJsonData = value;
			}
		}

		[JsonProp("embedProgress")]
		public float EmbedProgress
		{
			get
			{
				return embedProgress;
			}
			set
			{
				embedProgress = value;
			}
		}

		[JsonProp("embedUrl")]
		public string EmbedUrl
		{
			get
			{
				return embedUrl;
			}
			set
			{
				embedUrl = value;
			}
		}

		public MSDKWebViewRet()
		{
		}

		public MSDKWebViewRet(string param)
			: base(param)
		{
		}

		public MSDKWebViewRet(object json)
			: base(json)
		{
		}
	}
}
