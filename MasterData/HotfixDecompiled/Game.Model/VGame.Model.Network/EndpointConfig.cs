namespace VGame.Model.Network
{
	public class EndpointConfig
	{
		public const string DH = "";

		public const string WX_AppId = "wx5f4b11e4b7b9f475";

		public const string QQ_AppId = "1112417644";

		public const string MSDK_Key = "6d6fd55bd75e661d9aa8ac7fc6f72ab7";

		public const string MSDK_GMAE_ID = "28310";

		public const string MSDK_SDK_KEY = "05a2f9201506d61b709744658d0efb7c";

		public const EncryptMethod Encrypt_Method = EncryptMethod.Aes;

		public const KeyMaking Key_Making = KeyMaking.Server;

		public const string DevUrlDefault = "tcp://";

		public const string ReleaseUrlDefault = "tcp://";

		public ChannelType Platform;

		public string EditorOpenID = "";

		public string Url = "tcp://";

		public string VersionServerUrl = "tcp://";

		public string VersionTestAppId = "5";

		public string CurrentAppid
		{
			get
			{
				switch (0)
				{
				default:
					if (Platform == (ChannelType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return "wx5f4b11e4b7b9f475";
					}
					return "1112417644";
				}
			}
		}

		public EndpointConfig Clone()
		{
			return MemberwiseClone() as EndpointConfig;
		}

		public void setValue(EndpointConfig config)
		{
		}

		public bool IsQQPlatform()
		{
			return Platform == (ChannelType)2;
		}

		public bool IsWechatPlatform()
		{
			return Platform == (ChannelType)ExprUtility.Xor((-2097817526), (-2097817525));
		}
	}
}
