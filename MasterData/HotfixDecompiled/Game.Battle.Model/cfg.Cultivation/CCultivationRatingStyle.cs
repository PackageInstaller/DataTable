namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationRatingStyle : BeanBase
	{
		[fsSerializeAs("RatingGradeType")]
		[LubanName("RatingGradeType")]
		private EMemoryCardGradeType __RatingGradeType;

		[fsSerializeAs("GradeName")]
		[LubanName("GradeName")]
		private int __GradeName;

		[fsSerializeAs("ImageColor")]
		[LubanName("ImageColor")]
		private string __ImageColor;

		[fsSerializeAs("TextColor")]
		[LubanName("TextColor")]
		private string __TextColor;

		public const int __ID__ = -706066615;

		public EMemoryCardGradeType RatingGradeType
		{
			get
			{
				return __RatingGradeType;
			}
			set
			{
				__RatingGradeType = value;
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

		public string ImageColor
		{
			get
			{
				return __ImageColor;
			}
			set
			{
				__ImageColor = value;
			}
		}

		public string TextColor
		{
			get
			{
				return __TextColor;
			}
			set
			{
				__TextColor = value;
			}
		}

		public CCultivationRatingStyle(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType = (cfg.Cultivation.EMemoryCardGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CCultivationRatingStyle DeserializeCCultivationRatingStyle(ByteBuf _buf)
		{
			return new CCultivationRatingStyle(_buf);
		}

		public override int GetTypeId()
		{
			return -706066615;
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
			array[0] = "{ RatingGradeType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CCultivationRatingStyle)(this)).RatingGradeType.ToString();
			array[2] = ",GradeName:";
			array[3] = ((cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName.ToString();
			array[4] = ",ImageColor:";
			array[5] = ((cfg.Cultivation.CCultivationRatingStyle)(this)).ImageColor;
			array[6] = ",TextColor:";
			array[7] = ((cfg.Cultivation.CCultivationRatingStyle)(this)).TextColor;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.CCultivationRatingStyle)(this)).GradeName.ToString();
		}
	}
}
