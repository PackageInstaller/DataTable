namespace GCloud.MSDK
{
	public class MSDKLoginRet : MSDKBaseRet
	{
		private string openID;

		private string token;

		private long tokenExpire;

		private int firstLogin;

		private string regChannelDis;

		private string userName;

		private int gender;

		private string birthdate;

		private string pictureUrl;

		private string pf;

		private string pfKey;

		private bool realNameAuth;

		private int channelID;

		private string channel;

		private string channelInfo;

		private string confirmCode;

		private long confirmCodeExpireTime;

		private string bindList;

		[JsonProp("openid")]
		public string OpenId
		{
			get
			{
				return openID;
			}
			set
			{
				openID = value;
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

		[JsonProp("token_expire_time")]
		public long TokenExpire
		{
			get
			{
				return tokenExpire;
			}
			set
			{
				tokenExpire = value;
			}
		}

		[JsonProp("first")]
		public int FirstLogin
		{
			get
			{
				return firstLogin;
			}
			set
			{
				firstLogin = value;
			}
		}

		[JsonProp("reg_channel_dis")]
		public string RegChannelDis
		{
			get
			{
				return regChannelDis;
			}
			set
			{
				regChannelDis = value;
			}
		}

		[JsonProp("user_name")]
		public string UserName
		{
			get
			{
				return userName;
			}
			set
			{
				userName = value;
			}
		}

		[JsonProp("gender")]
		public int Gender
		{
			get
			{
				return gender;
			}
			set
			{
				gender = value;
			}
		}

		[JsonProp("birthdate")]
		public string Birthdate
		{
			get
			{
				return birthdate;
			}
			set
			{
				birthdate = value;
			}
		}

		[JsonProp("picture_url")]
		public string PictureUrl
		{
			get
			{
				return pictureUrl;
			}
			set
			{
				pictureUrl = value;
			}
		}

		[JsonProp("pf")]
		public string Pf
		{
			get
			{
				return pf;
			}
			set
			{
				pf = value;
			}
		}

		[JsonProp("pfKey")]
		public string PfKey
		{
			get
			{
				return pfKey;
			}
			set
			{
				pfKey = value;
			}
		}

		[JsonProp("need_name_auth")]
		public bool RealNameAuth
		{
			get
			{
				return realNameAuth;
			}
			set
			{
				realNameAuth = value;
			}
		}

		[JsonProp("channelid")]
		public int ChannelId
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

		[JsonProp("channel_info")]
		public string ChannelInfo
		{
			get
			{
				return channelInfo;
			}
			set
			{
				channelInfo = value;
			}
		}

		[JsonProp("confirm_code")]
		public string ConfirmCode
		{
			get
			{
				return confirmCode;
			}
			set
			{
				confirmCode = value;
			}
		}

		[JsonProp("confirm_code_expire_time")]
		public long ConfirmCodeExpireTime
		{
			get
			{
				return confirmCodeExpireTime;
			}
			set
			{
				confirmCodeExpireTime = value;
			}
		}

		[JsonProp("bind_list")]
		public string BindList
		{
			get
			{
				return bindList;
			}
			set
			{
				bindList = value;
			}
		}

		public MSDKLoginRet()
		{
		}

		public MSDKLoginRet(string param)
			: base(param)
		{
		}

		public MSDKLoginRet(object json)
			: base(json)
		{
		}
	}
}
