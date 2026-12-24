namespace cfg.SysCommon
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSystemOpenConf : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ESystemType __Type;

		[fsSerializeAs("IsClose")]
		[LubanName("IsClose")]
		private int __IsClose;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("DescTextID")]
		[LubanName("DescTextID")]
		private int __DescTextID;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		public const int __ID__ = 1702149130;

		public ESystemType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public int IsClose
		{
			get
			{
				return __IsClose;
			}
			set
			{
				__IsClose = value;
			}
		}

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public int DescTextID
		{
			get
			{
				return __DescTextID;
			}
			set
			{
				__DescTextID = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public CSystemOpenConf(ByteBuf _buf)
		{
			((cfg.SysCommon.CSystemOpenConf)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).IsClose = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.SysCommon.CSystemOpenConf)(this)).Type = (cfg.SysCommon.ESystemType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).IsClose = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.SysCommon.CSystemOpenConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CSystemOpenConf DeserializeCSystemOpenConf(ByteBuf _buf)
		{
			return new CSystemOpenConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1702149130;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ Type:";
			array[1] = ((cfg.SysCommon.CSystemOpenConf)(this)).Type.ToString();
			array[2] = ",IsClose:";
			array[3] = ((cfg.SysCommon.CSystemOpenConf)(this)).IsClose.ToString();
			array[4] = ",NameTextID:";
			array[5] = ((cfg.SysCommon.CSystemOpenConf)(this)).NameTextID.ToString();
			array[6] = ",DescTextID:";
			array[7] = ((cfg.SysCommon.CSystemOpenConf)(this)).DescTextID.ToString();
			array[8] = ",Icon:";
			array[9] = ((cfg.SysCommon.CSystemOpenConf)(this)).Icon;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.SysCommon.CSystemOpenConf)(this)).NameTextID.ToString();
		}
	}
}
