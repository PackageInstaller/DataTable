namespace GUA
{
	public class GUAAccountResult : GUABaseResult
	{
		private int channelID;

		private string channel;

		private string seqID;

		private string username;

		private string uid;

		private string token;

		private long expiretime;

		private int isRegister;

		private int isSetPassword;

		private int isReceiveEmail;

		private int verifyCodeExpireTime;

		private int canBind;

		private int loginDays;

		private int isUserNameAvailable;

		private GUAAccountProfile profile;

		private string tosAcceptanceVersion;

		private string ppAcceptanceVersion;

		private long tosAcceptanceTime;

		private long ppAcceptanceTime;

		public GUAAccountProfile Profile
		{
			get
			{
				return profile;
			}
			set
			{
				profile = value;
			}
		}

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

		public long Expiretime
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

		public int CanBind
		{
			get
			{
				return canBind;
			}
			set
			{
				canBind = value;
			}
		}

		public int LoginDays
		{
			get
			{
				return loginDays;
			}
			set
			{
				loginDays = value;
			}
		}

		public int IsUserNameAvailable
		{
			get
			{
				return isUserNameAvailable;
			}
			set
			{
				isUserNameAvailable = value;
			}
		}

		public string TosAcceptanceVersion
		{
			get
			{
				return tosAcceptanceVersion;
			}
			set
			{
				tosAcceptanceVersion = value;
			}
		}

		public string PpAcceptanceVersion
		{
			get
			{
				return ppAcceptanceVersion;
			}
			set
			{
				ppAcceptanceVersion = value;
			}
		}

		public long TosAcceptanceTime
		{
			get
			{
				return tosAcceptanceTime;
			}
			set
			{
				tosAcceptanceTime = value;
			}
		}

		public long PpAcceptanceTime
		{
			get
			{
				return ppAcceptanceTime;
			}
			set
			{
				ppAcceptanceTime = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" channelID:").Append(channelID).Append(",\n");
			stringBuilder.Append(" channel:").Append(channel).Append(",\n");
			stringBuilder.Append(" seqID:").Append(seqID).Append(",\n");
			stringBuilder.Append(" username:").Append(username).Append(",\n");
			stringBuilder.Append(" uid:").Append(uid).Append(",\n");
			stringBuilder.Append(" token:").Append(token).Append(",\n");
			stringBuilder.Append(" expiretime:").Append(expiretime).Append(",\n");
			stringBuilder.Append(" isRegister:").Append(isRegister).Append(",\n");
			stringBuilder.Append(" isSetPassword:").Append(isSetPassword).Append(",\n");
			stringBuilder.Append(" isReceiveEmail:").Append(isReceiveEmail).Append(",\n");
			stringBuilder.Append(" verifyCodeExpireTime:").Append(verifyCodeExpireTime).Append(",\n");
			stringBuilder.Append(" canBind:").Append(canBind).Append(",\n");
			stringBuilder.Append(" loginDays:").Append(loginDays).Append(",\n");
			stringBuilder.Append(" isUserNameAvailable:").Append(isUserNameAvailable).Append(",\n");
			stringBuilder.Append(" profile:").Append(profile).Append(",\n");
			stringBuilder.Append(" tosAcceptanceVersion:").Append(tosAcceptanceVersion).Append(",\n");
			stringBuilder.Append(" ppAcceptanceVersion:").Append(ppAcceptanceVersion).Append(",\n");
			stringBuilder.Append(" tosAcceptanceTime:").Append(tosAcceptanceTime).Append(",\n");
			stringBuilder.Append(" ppAcceptanceTime:").Append(ppAcceptanceTime).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
