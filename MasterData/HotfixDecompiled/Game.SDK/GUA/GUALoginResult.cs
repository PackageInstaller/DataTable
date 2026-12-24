namespace GUA
{
	public class GUALoginResult : GUABaseResult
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

		private string bindList;

		private string legalDocumentsAcceptedVersion;

		private int deleteAccountStatus;

		private string email;

		private string deleteAccountInfo;

		private string transferCode;

		private long transferCodeExpire;

		private long confirmCodeExpireTime;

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

		public bool NeedRealNameAuth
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

		public string LegalDocumentsAcceptedVersion
		{
			get
			{
				return legalDocumentsAcceptedVersion;
			}
			set
			{
				legalDocumentsAcceptedVersion = value;
			}
		}

		public int DeleteAccountStatus
		{
			get
			{
				return deleteAccountStatus;
			}
			set
			{
				deleteAccountStatus = value;
			}
		}

		public string Email
		{
			get
			{
				return email;
			}
			set
			{
				email = value;
			}
		}

		public string DeleteAccountInfo
		{
			get
			{
				return deleteAccountInfo;
			}
			set
			{
				deleteAccountInfo = value;
			}
		}

		public string TransferCode
		{
			get
			{
				return transferCode;
			}
			set
			{
				transferCode = value;
			}
		}

		public long TransferCodeExpire
		{
			get
			{
				return transferCodeExpire;
			}
			set
			{
				transferCodeExpire = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append("\n");
			stringBuilder.Append(" openID:").Append(openID).Append(",\n");
			stringBuilder.Append(" token:").Append(token).Append(",\n");
			stringBuilder.Append(" tokenExpire:").Append(tokenExpire).Append(",\n");
			stringBuilder.Append(" firstLogin:").Append(firstLogin).Append(",\n");
			stringBuilder.Append(" regChannelDis:").Append(regChannelDis).Append(",\n");
			stringBuilder.Append(" userName:").Append(userName).Append(",\n");
			stringBuilder.Append(" gender:").Append(gender).Append(",\n");
			stringBuilder.Append(" birthdate:").Append(birthdate).Append(",\n");
			stringBuilder.Append(" pictureUrl:").Append(pictureUrl).Append(",\n");
			stringBuilder.Append(" pf:").Append(pf).Append(",\n");
			stringBuilder.Append(" pfKey:").Append(pfKey).Append(",\n");
			stringBuilder.Append(" realNameAuth:").Append(realNameAuth).Append(",\n");
			stringBuilder.Append(" channelID:").Append(channelID).Append(",\n");
			stringBuilder.Append(" channel:").Append(channel).Append(",\n");
			stringBuilder.Append(" channelInfo:").Append(channelInfo).Append(",\n");
			stringBuilder.Append(" confirmCode:").Append(confirmCode).Append(",\n");
			stringBuilder.Append(" confirmCodeExpireTime:").Append(confirmCodeExpireTime).Append(",\n");
			stringBuilder.Append(" bindList:").Append(bindList).Append(",\n");
			stringBuilder.Append(" legalDocumentsAcceptedVersion:").Append(legalDocumentsAcceptedVersion).Append(",\n");
			stringBuilder.Append(" deleteAccountStatus:").Append(deleteAccountStatus).Append(",\n");
			stringBuilder.Append(" email:").Append(email).Append(",\n");
			stringBuilder.Append(" deleteAccountInfo:").Append(deleteAccountInfo).Append(",\n");
			stringBuilder.Append(" transferCode:").Append(transferCode).Append(",\n");
			stringBuilder.Append(" transferCodeExpire:").Append(transferCodeExpire).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
