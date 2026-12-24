namespace cfg.setting
{
	[Serializable]
	[Name("", 0)]
	public sealed class CClientSetting : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("setting_param")]
		[LubanName("setting_param")]
		private string __setting_param;

		[fsSerializeAs("setting_name")]
		[LubanName("setting_name")]
		private string __setting_name;

		[fsSerializeAs("platform_type")]
		[LubanName("platform_type")]
		private EPlatformType __platform_type;

		[fsSerializeAs("major_type")]
		[LubanName("major_type")]
		private EMajorType __major_type;

		[fsSerializeAs("minor_type")]
		[LubanName("minor_type")]
		private EMinorType __minor_type;

		[fsSerializeAs("performance_type")]
		[LubanName("performance_type")]
		private EPerformanceType __performance_type;

		[fsSerializeAs("option_type")]
		[LubanName("option_type")]
		private EOptionType __option_type;

		[fsSerializeAs("default")]
		[LubanName("default")]
		private int __default;

		[fsSerializeAs("index")]
		[LubanName("index")]
		private int __index;

		[fsSerializeAs("url_path")]
		[LubanName("url_path")]
		private string __url_path;

		public const int __ID__ = -1728283680;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string SettingParam
		{
			get
			{
				return __setting_param;
			}
			set
			{
				__setting_param = value;
			}
		}

		public string SettingName
		{
			get
			{
				return __setting_name;
			}
			set
			{
				__setting_name = value;
			}
		}

		public EPlatformType PlatformType
		{
			get
			{
				return __platform_type;
			}
			set
			{
				__platform_type = value;
			}
		}

		public EMajorType MajorType
		{
			get
			{
				return __major_type;
			}
			set
			{
				__major_type = value;
			}
		}

		public EMinorType MinorType
		{
			get
			{
				return __minor_type;
			}
			set
			{
				__minor_type = value;
			}
		}

		public EPerformanceType PerformanceType
		{
			get
			{
				return __performance_type;
			}
			set
			{
				__performance_type = value;
			}
		}

		public EOptionType OptionType
		{
			get
			{
				return __option_type;
			}
			set
			{
				__option_type = value;
			}
		}

		public int Default
		{
			get
			{
				return __default;
			}
			set
			{
				__default = value;
			}
		}

		public int Index
		{
			get
			{
				return __index;
			}
			set
			{
				__index = value;
			}
		}

		public string UrlPath
		{
			get
			{
				return __url_path;
			}
			set
			{
				__url_path = value;
			}
		}

		public CClientSetting(ByteBuf _buf)
		{
			((CClientSetting)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).SettingParam = (string)(((ByteBuf)(_buf)).ReadString());
			((CClientSetting)(this)).SettingName = (string)(((ByteBuf)(_buf)).ReadString());
			((CClientSetting)(this)).PlatformType = (cfg.setting.EPlatformType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).MajorType = (cfg.setting.EMajorType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).MinorType = (cfg.setting.EMinorType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).PerformanceType = (cfg.setting.EPerformanceType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).OptionType = (cfg.setting.EOptionType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).Default = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).Index = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).UrlPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CClientSetting)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).SettingParam = (string)(((ByteBuf)(_buf)).ReadString());
			((CClientSetting)(this)).SettingName = (string)(((ByteBuf)(_buf)).ReadString());
			((CClientSetting)(this)).PlatformType = (cfg.setting.EPlatformType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).MajorType = (cfg.setting.EMajorType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).MinorType = (cfg.setting.EMinorType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).PerformanceType = (cfg.setting.EPerformanceType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).OptionType = (cfg.setting.EOptionType)(((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).Default = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).Index = (((ByteBuf)(_buf)).ReadInt());
			((CClientSetting)(this)).UrlPath = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CClientSetting DeserializeCClientSetting(ByteBuf _buf)
		{
			return new CClientSetting(_buf);
		}

		public override int GetTypeId()
		{
			return -1728283680;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[23];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CClientSetting)(this)).Id.ToString();
			array[2] = ",SettingParam:";
			array[3] = ((CClientSetting)(this)).SettingParam;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",SettingName:";
			array[5] = ((CClientSetting)(this)).SettingName;
			array[6] = ",PlatformType:";
			array[7] = ((CClientSetting)(this)).PlatformType.ToString();
			array[8] = ",MajorType:";
			array[9] = ((CClientSetting)(this)).MajorType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",MinorType:";
			array[11] = ((CClientSetting)(this)).MinorType.ToString();
			array[12] = ",PerformanceType:";
			array[13] = ((CClientSetting)(this)).PerformanceType.ToString();
			array[14] = ",OptionType:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CClientSetting)(this)).OptionType.ToString();
			array[16] = ",Default:";
			array[17] = ((CClientSetting)(this)).Default.ToString();
			array[18] = ",Index:";
			array[19] = ((CClientSetting)(this)).Index.ToString();
			array[20] = ",UrlPath:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CClientSetting)(this)).UrlPath;
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CClientSetting)(this)).SettingName.ToString();
		}
	}
}
