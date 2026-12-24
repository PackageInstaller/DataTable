namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationStandby : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("SceneID")]
		[LubanName("SceneID")]
		private int __SceneID;

		[fsSerializeAs("SceneSubLevelType")]
		[LubanName("SceneSubLevelType")]
		private SceneSubLevel __SceneSubLevelType;

		[fsSerializeAs("TemplateID")]
		[LubanName("TemplateID")]
		private int __TemplateID;

		[fsSerializeAs("InitialCamID")]
		[LubanName("InitialCamID")]
		private int __InitialCamID;

		[fsSerializeAs("PlayerACamID")]
		[LubanName("PlayerACamID")]
		private int __PlayerACamID;

		[fsSerializeAs("PlayerBCamID")]
		[LubanName("PlayerBCamID")]
		private int __PlayerBCamID;

		[fsSerializeAs("PlayerCCamID")]
		[LubanName("PlayerCCamID")]
		private int __PlayerCCamID;

		[fsSerializeAs("PlayerDCamID")]
		[LubanName("PlayerDCamID")]
		private int __PlayerDCamID;

		public const int __ID__ = -835951006;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int SceneID
		{
			get
			{
				return __SceneID;
			}
			set
			{
				__SceneID = value;
			}
		}

		public SceneSubLevel SceneSubLevelType
		{
			get
			{
				return __SceneSubLevelType;
			}
			set
			{
				__SceneSubLevelType = value;
			}
		}

		public int TemplateID
		{
			get
			{
				return __TemplateID;
			}
			set
			{
				__TemplateID = value;
			}
		}

		public int InitialCamID
		{
			get
			{
				return __InitialCamID;
			}
			set
			{
				__InitialCamID = value;
			}
		}

		public int PlayerACamID
		{
			get
			{
				return __PlayerACamID;
			}
			set
			{
				__PlayerACamID = value;
			}
		}

		public int PlayerBCamID
		{
			get
			{
				return __PlayerBCamID;
			}
			set
			{
				__PlayerBCamID = value;
			}
		}

		public int PlayerCCamID
		{
			get
			{
				return __PlayerCCamID;
			}
			set
			{
				__PlayerCCamID = value;
			}
		}

		public int PlayerDCamID
		{
			get
			{
				return __PlayerDCamID;
			}
			set
			{
				__PlayerDCamID = value;
			}
		}

		public CCultivationStandby(ByteBuf _buf)
		{
			((CCultivationStandby)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).SceneID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).SceneSubLevelType = (cfg.Cultivation.SceneSubLevel)(((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).TemplateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).InitialCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerACamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerBCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerCCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerDCamID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CCultivationStandby)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).SceneID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).SceneSubLevelType = (cfg.Cultivation.SceneSubLevel)(((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).TemplateID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).InitialCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerACamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerBCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerCCamID = (((ByteBuf)(_buf)).ReadInt());
			((CCultivationStandby)(this)).PlayerDCamID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationStandby DeserializeCCultivationStandby(ByteBuf _buf)
		{
			return new CCultivationStandby(_buf);
		}

		public override int GetTypeId()
		{
			return -835951006;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[0] = "{ ID:";
			array[1] = ((CCultivationStandby)(this)).ID.ToString();
			array[2] = ",SceneID:";
			array[3] = ((CCultivationStandby)(this)).SceneID.ToString();
			array[4] = ",SceneSubLevelType:";
			array[5] = ((CCultivationStandby)(this)).SceneSubLevelType.ToString();
			array[6] = ",TemplateID:";
			array[7] = ((CCultivationStandby)(this)).TemplateID.ToString();
			array[8] = ",InitialCamID:";
			array[9] = ((CCultivationStandby)(this)).InitialCamID.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",PlayerACamID:";
			array[11] = ((CCultivationStandby)(this)).PlayerACamID.ToString();
			array[12] = ",PlayerBCamID:";
			array[13] = ((CCultivationStandby)(this)).PlayerBCamID.ToString();
			array[14] = ",PlayerCCamID:";
			array[0x7FE0CA88 ^ 2145438343] = ((CCultivationStandby)(this)).PlayerCCamID.ToString();
			array[16] = ",PlayerDCamID:";
			array[17] = ((CCultivationStandby)(this)).PlayerDCamID.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
