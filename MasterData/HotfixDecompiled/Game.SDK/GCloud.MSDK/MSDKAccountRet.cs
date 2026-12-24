namespace GCloud.MSDK
{
	public class MSDKAccountRet : MSDKBaseRet
	{
		private int channelID;

		private string channel;

		private string seqID;

		private string username;

		private string uid;

		private string token;

		private string expiretime;

		private int isRegister;

		private int isSetPassword;

		private int isReceiveEmail;

		private int verifyCodeExpireTime;

		[JsonProp("channelID")]
		public int ChannelID
		{
			get
			{
				return channelID;
			}
			set
			{
				channelID = value;
			}
		}

		[JsonProp("channel")]
		public string Channel
		{
			get
			{
				return channel;
			}
			set
			{
				channel = value;
			}
		}

		[JsonProp("seq")]
		public string SeqID
		{
			get
			{
				return seqID;
			}
			set
			{
				seqID = value;
			}
		}

		[JsonProp("user_name")]
		public string Username
		{
			get
			{
				return username;
			}
			set
			{
				username = value;
			}
		}

		[JsonProp("uid")]
		public string Uid
		{
			get
			{
				return uid;
			}
			set
			{
				uid = value;
			}
		}

		[JsonProp("token")]
		public string Token
		{
			get
			{
				return token;
			}
			set
			{
				token = value;
			}
		}

		[JsonProp("expire")]
		public string Expiretime
		{
			get
			{
				return expiretime;
			}
			set
			{
				expiretime = value;
			}
		}

		[JsonProp("is_register")]
		public int IsRegister
		{
			get
			{
				return isRegister;
			}
			set
			{
				isRegister = value;
			}
		}

		[JsonProp("isset_pwd")]
		public int IsSetPassword
		{
			get
			{
				return isSetPassword;
			}
			set
			{
				isSetPassword = value;
			}
		}

		[JsonProp("is_receive_email")]
		public int IsReceiveEmail
		{
			get
			{
				return isReceiveEmail;
			}
			set
			{
				isReceiveEmail = value;
			}
		}

		[JsonProp("expire_time")]
		public int VerifyCodeExpireTime
		{
			get
			{
				return verifyCodeExpireTime;
			}
			set
			{
				verifyCodeExpireTime = value;
			}
		}

		public MSDKAccountRet()
		{
		}

		public MSDKAccountRet(string param)
			: base(param)
		{
		}

		public MSDKAccountRet(object json)
			: base(json)
		{
		}
	}
}
