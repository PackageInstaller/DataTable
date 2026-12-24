namespace GUA
{
	public class GUAAccountProfile
	{
		private string userName;

		private string birthday;

		private int isReceiveEmail;

		private string region;

		private string langType;

		private string extraJson;

		private string email = "";

		private string phone = "";

		private string phoneAreaCode = "";

		private int accountType = -1;

		private string nickName = "";

		private int usernamePassVerify = -1;

		public int BirthdayYear = 1970;

		public int BirthdayMonth = 1;

		public int BirthdayDay = 1;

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

		public string Birthday
		{
			get
			{
				return birthday;
			}
			set
			{
				birthday = value;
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

		public string Region
		{
			get
			{
				return region;
			}
			set
			{
				region = value;
			}
		}

		public string LangType
		{
			get
			{
				return langType;
			}
			set
			{
				langType = value;
			}
		}

		public string ExtraJson
		{
			get
			{
				return extraJson;
			}
			set
			{
				extraJson = value;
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

		public string Phone
		{
			get
			{
				return phone;
			}
			set
			{
				phone = value;
			}
		}

		public string PhoneAreaCode
		{
			get
			{
				return phoneAreaCode;
			}
			set
			{
				phoneAreaCode = value;
			}
		}

		public int AccountType
		{
			get
			{
				return accountType;
			}
			set
			{
				accountType = value;
			}
		}

		public string NickName
		{
			get
			{
				return nickName;
			}
			set
			{
				nickName = value;
			}
		}

		private int UsernamePassVerify
		{
			get
			{
				return usernamePassVerify;
			}
			set
			{
				usernamePassVerify = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" userName:").Append(userName).Append(",\n");
			stringBuilder.Append(" birthday:").Append(birthday).Append(",\n");
			stringBuilder.Append(" isReceiveEmail:").Append(isReceiveEmail).Append(",\n");
			stringBuilder.Append(" region:").Append(region).Append(",\n");
			stringBuilder.Append(" langType:").Append(langType).Append(",\n");
			stringBuilder.Append(" extraJson:").Append(extraJson).Append(",\n");
			stringBuilder.Append(" email:").Append(email).Append(",\n");
			stringBuilder.Append(" phone:").Append(phone).Append(",\n");
			stringBuilder.Append(" phoneAreaCode:").Append(phoneAreaCode).Append(",\n");
			stringBuilder.Append(" isReceiveEmail:").Append(isReceiveEmail).Append(",\n");
			stringBuilder.Append(" accountType:").Append(accountType).Append(",\n");
			stringBuilder.Append(" nickName:").Append(nickName).Append(",\n");
			stringBuilder.Append(" usernamePassVerify:").Append(usernamePassVerify).Append(",\n");
			stringBuilder.Append(" BirthdayYear:").Append(BirthdayYear).Append(",\n");
			stringBuilder.Append(" BirthdayMonth:").Append(BirthdayMonth).Append(",\n");
			stringBuilder.Append(" BirthdayDay:").Append(BirthdayDay).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
