namespace cfg.Loading
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSystemLoading : BeanBase
	{
		[fsSerializeAs("LoadingID")]
		[LubanName("LoadingID")]
		private int __LoadingID;

		[fsSerializeAs("PrevDomainCategory")]
		[LubanName("PrevDomainCategory")]
		private cfg.SysCommon.ESystemDomainCategory __PrevDomainCategory;

		[fsSerializeAs("NextDomainCategory")]
		[LubanName("NextDomainCategory")]
		private cfg.SysCommon.ESystemDomainCategory __NextDomainCategory;

		[fsSerializeAs("PrevDomainType")]
		[LubanName("PrevDomainType")]
		private cfg.SysCommon.ESystemDomainType __PrevDomainType;

		[fsSerializeAs("NextDomainType")]
		[LubanName("NextDomainType")]
		private cfg.SysCommon.ESystemDomainType __NextDomainType;

		[fsSerializeAs("UIPath")]
		[LubanName("UIPath")]
		private string __UIPath;

		[fsSerializeAs("OverrideSceneLoading")]
		[LubanName("OverrideSceneLoading")]
		private int __OverrideSceneLoading;

		public const int __ID__ = -1971209316;

		public int LoadingID
		{
			get
			{
				return __LoadingID;
			}
			set
			{
				__LoadingID = value;
			}
		}

		public cfg.SysCommon.ESystemDomainCategory PrevDomainCategory
		{
			get
			{
				return __PrevDomainCategory;
			}
			set
			{
				__PrevDomainCategory = value;
			}
		}

		public cfg.SysCommon.ESystemDomainCategory NextDomainCategory
		{
			get
			{
				return __NextDomainCategory;
			}
			set
			{
				__NextDomainCategory = value;
			}
		}

		public cfg.SysCommon.ESystemDomainType PrevDomainType
		{
			get
			{
				return __PrevDomainType;
			}
			set
			{
				__PrevDomainType = value;
			}
		}

		public cfg.SysCommon.ESystemDomainType NextDomainType
		{
			get
			{
				return __NextDomainType;
			}
			set
			{
				__NextDomainType = value;
			}
		}

		public string UIPath
		{
			get
			{
				return __UIPath;
			}
			set
			{
				__UIPath = value;
			}
		}

		public int OverrideSceneLoading
		{
			get
			{
				return __OverrideSceneLoading;
			}
			set
			{
				__OverrideSceneLoading = value;
			}
		}

		public CSystemLoading(ByteBuf _buf)
		{
			((CSystemLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).PrevDomainCategory = (cfg.SysCommon.ESystemDomainCategory)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).NextDomainCategory = (cfg.SysCommon.ESystemDomainCategory)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).PrevDomainType = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).NextDomainType = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
			((CSystemLoading)(this)).OverrideSceneLoading = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CSystemLoading)(this)).LoadingID = (((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).PrevDomainCategory = (cfg.SysCommon.ESystemDomainCategory)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).NextDomainCategory = (cfg.SysCommon.ESystemDomainCategory)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).PrevDomainType = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).NextDomainType = (cfg.SysCommon.ESystemDomainType)(((ByteBuf)(_buf)).ReadInt());
			((CSystemLoading)(this)).UIPath = (string)(((ByteBuf)(_buf)).ReadString());
			((CSystemLoading)(this)).OverrideSceneLoading = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CSystemLoading DeserializeCSystemLoading(ByteBuf _buf)
		{
			return new CSystemLoading(_buf);
		}

		public override int GetTypeId()
		{
			return -1191424321 ^ 0x327DF523;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ LoadingID:";
			array[1] = ((CSystemLoading)(this)).LoadingID.ToString();
			array[2] = ",PrevDomainCategory:";
			array[3] = ((CSystemLoading)(this)).PrevDomainCategory.ToString();
			array[4] = ",NextDomainCategory:";
			array[5] = ((CSystemLoading)(this)).NextDomainCategory.ToString();
			array[6] = ",PrevDomainType:";
			array[7] = ((CSystemLoading)(this)).PrevDomainType.ToString();
			array[8] = ",NextDomainType:";
			array[9] = ((CSystemLoading)(this)).NextDomainType.ToString();
			array[10] = ",UIPath:";
			array[11] = ((CSystemLoading)(this)).UIPath;
			array[12] = ",OverrideSceneLoading:";
			array[13] = ((CSystemLoading)(this)).OverrideSceneLoading.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
