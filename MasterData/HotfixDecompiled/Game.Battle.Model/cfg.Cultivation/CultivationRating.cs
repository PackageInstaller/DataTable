namespace cfg.Cultivation
{
	[Serializable]
	public sealed class CultivationRating : BeanBase
	{
		[fsSerializeAs("GradeID")]
		[LubanName("GradeID")]
		private int __GradeID;

		[fsSerializeAs("GradeName")]
		[LubanName("GradeName")]
		private int __GradeName;

		[fsSerializeAs("GradeType")]
		[LubanName("GradeType")]
		private EMemoryCardGradeType __GradeType;

		[fsSerializeAs("Limit")]
		[LubanName("Limit")]
		private int __Limit;

		[fsSerializeAs("MaxQualityType")]
		[LubanName("MaxQualityType")]
		private int __MaxQualityType;

		[fsSerializeAs("Style")]
		[LubanName("Style")]
		private int __Style;

		[fsSerializeAs("MaxNum")]
		[LubanName("MaxNum")]
		private int __MaxNum;

		public const int __ID__ = -1187454101;

		public int GradeID
		{
			get
			{
				return __GradeID;
			}
			set
			{
				__GradeID = value;
			}
		}

		public int GradeName
		{
			get
			{
				return __GradeName;
			}
			set
			{
				__GradeName = value;
			}
		}

		public Text GradeName_Ref { get; private set; }

		public EMemoryCardGradeType GradeType
		{
			get
			{
				return __GradeType;
			}
			set
			{
				__GradeType = value;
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

		public int MaxQualityType
		{
			get
			{
				return __MaxQualityType;
			}
			set
			{
				__MaxQualityType = value;
			}
		}

		public int Style
		{
			get
			{
				return __Style;
			}
			set
			{
				__Style = value;
			}
		}

		public int MaxNum
		{
			get
			{
				return __MaxNum;
			}
			set
			{
				__MaxNum = value;
			}
		}

		public CultivationRating(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivationRating)(this)).GradeID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).GradeType = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).MaxQualityType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).Style = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).MaxNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CultivationRating)(this)).GradeID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).GradeType = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).MaxQualityType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).Style = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CultivationRating)(this)).MaxNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivationRating DeserializeCultivationRating(ByteBuf _buf)
		{
			return new CultivationRating(_buf);
		}

		public override int GetTypeId()
		{
			return -1187454101;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CultivationRating)(this)).GradeName_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CultivationRating)(this)).GradeName)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ GradeID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CultivationRating)(this)).GradeID.ToString();
			array[2] = ",GradeName:";
			array[3] = ((cfg.Cultivation.CultivationRating)(this)).GradeName.ToString();
			array[4] = ",GradeType:";
			array[5] = ((cfg.Cultivation.CultivationRating)(this)).GradeType.ToString();
			array[6] = ",Limit:";
			array[7] = ((cfg.Cultivation.CultivationRating)(this)).Limit.ToString();
			array[8] = ",MaxQualityType:";
			array[9] = ((cfg.Cultivation.CultivationRating)(this)).MaxQualityType.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Style:";
			array[11] = ((cfg.Cultivation.CultivationRating)(this)).Style.ToString();
			array[12] = ",MaxNum:";
			array[13] = ((cfg.Cultivation.CultivationRating)(this)).MaxNum.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CultivationRating)(this)).GradeName.ToString();
		}
	}
}
