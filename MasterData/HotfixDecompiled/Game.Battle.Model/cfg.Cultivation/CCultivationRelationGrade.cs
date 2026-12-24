namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationRelationGrade : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private ERelationGradeType __ID;

		[fsSerializeAs("Limit")]
		[LubanName("Limit")]
		private int __Limit;

		[fsSerializeAs("TextBgColor")]
		[LubanName("TextBgColor")]
		private string __TextBgColor;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		public const int __ID__ = -547648720;

		public ERelationGradeType ID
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

		public int Limit
		{
			get
			{
				return __Limit;
			}
			set
			{
				__Limit = value;
			}
		}

		public string TextBgColor
		{
			get
			{
				return __TextBgColor;
			}
			set
			{
				__TextBgColor = value;
			}
		}

		public int TextID
		{
			get
			{
				return __TextID;
			}
			set
			{
				__TextID = value;
			}
		}

		public Text TextID_Ref { get; private set; }

		public CCultivationRelationGrade(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationRelationGrade)(this)).ID = (cfg.Cultivation.ERelationGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationRelationGrade)(this)).ID = (cfg.Cultivation.ERelationGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CCultivationRelationGrade)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationRelationGrade DeserializeCCultivationRelationGrade(ByteBuf _buf)
		{
			return new CCultivationRelationGrade(_buf);
		}

		public override int GetTypeId()
		{
			return -1086777741 ^ 0x60629D43;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CCultivationRelationGrade)(this)).TextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationRelationGrade)(this)).TextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationRelationGrade)(this)).ID.ToString();
			array[2] = ",Limit:";
			array[3] = ((cfg.Cultivation.CCultivationRelationGrade)(this)).Limit.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",TextBgColor:";
			array[5] = ((cfg.Cultivation.CCultivationRelationGrade)(this)).TextBgColor;
			array[6] = ",TextID:";
			array[7] = ((cfg.Cultivation.CCultivationRelationGrade)(this)).TextID.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
