namespace cfg.ActBless
{
	[Serializable]
	[Name("主播Q版头像", 0)]
	public sealed class CVtuberBlessCharacterIcon : BeanBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("NormalIcon")]
		[LubanName("NormalIcon")]
		private string __NormalIcon;

		[fsSerializeAs("SelectedIcon")]
		[LubanName("SelectedIcon")]
		private string __SelectedIcon;

		[fsSerializeAs("LockIcon")]
		[LubanName("LockIcon")]
		private string __LockIcon;

		public const int __ID__ = -1810757315;

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public string NormalIcon
		{
			get
			{
				return __NormalIcon;
			}
			set
			{
				__NormalIcon = value;
			}
		}

		public string SelectedIcon
		{
			get
			{
				return __SelectedIcon;
			}
			set
			{
				__SelectedIcon = value;
			}
		}

		public string LockIcon
		{
			get
			{
				return __LockIcon;
			}
			set
			{
				__LockIcon = value;
			}
		}

		public CVtuberBlessCharacterIcon(ByteBuf _buf)
		{
			((CVtuberBlessCharacterIcon)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberBlessCharacterIcon)(this)).NormalIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CVtuberBlessCharacterIcon)(this)).SelectedIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CVtuberBlessCharacterIcon)(this)).LockIcon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVtuberBlessCharacterIcon)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberBlessCharacterIcon)(this)).NormalIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CVtuberBlessCharacterIcon)(this)).SelectedIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CVtuberBlessCharacterIcon)(this)).LockIcon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CVtuberBlessCharacterIcon DeserializeCVtuberBlessCharacterIcon(ByteBuf _buf)
		{
			return new CVtuberBlessCharacterIcon(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-559975450), (1250786011));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ IpID:";
			array[1] = ((CVtuberBlessCharacterIcon)(this)).IpID.ToString();
			array[2] = ",NormalIcon:";
			array[3] = ((CVtuberBlessCharacterIcon)(this)).NormalIcon;
			array[4] = ",SelectedIcon:";
			array[5] = ((CVtuberBlessCharacterIcon)(this)).SelectedIcon;
			array[6] = ",LockIcon:";
			array[7] = ((CVtuberBlessCharacterIcon)(this)).LockIcon;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
