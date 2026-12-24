namespace cfg.Cultivation
{
	[Serializable]
	public sealed class CAttributeGradeStyle : BeanBase
	{
		[fsSerializeAs("GradeType")]
		[LubanName("GradeType")]
		private EAttributeGradeType __GradeType;

		[fsSerializeAs("GradeName")]
		[LubanName("GradeName")]
		private int __GradeName;

		[fsSerializeAs("ImageColor")]
		[LubanName("ImageColor")]
		private string __ImageColor;

		[fsSerializeAs("TextColor1")]
		[LubanName("TextColor1")]
		private string __TextColor1;

		[fsSerializeAs("TextColor2")]
		[LubanName("TextColor2")]
		private string __TextColor2;

		public const int __ID__ = -1914815117;

		public EAttributeGradeType GradeType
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

		public string TextColor1
		{
			get
			{
				return __TextColor1;
			}
			set
			{
				__TextColor1 = value;
			}
		}

		public string TextColor2
		{
			get
			{
				return __TextColor2;
			}
			set
			{
				__TextColor2 = value;
			}
		}

		public CAttributeGradeStyle(ByteBuf _buf)
		{
			((CAttributeGradeStyle)(this)).GradeType = (cfg.Cultivation.EAttributeGradeType)(((ByteBuf)(_buf)).ReadInt());
			((CAttributeGradeStyle)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((CAttributeGradeStyle)(this)).ImageColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CAttributeGradeStyle)(this)).TextColor1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CAttributeGradeStyle)(this)).TextColor2 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CAttributeGradeStyle)(this)).GradeType = (cfg.Cultivation.EAttributeGradeType)(((ByteBuf)(_buf)).ReadInt());
			((CAttributeGradeStyle)(this)).GradeName = (((ByteBuf)(_buf)).ReadInt());
			((CAttributeGradeStyle)(this)).ImageColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CAttributeGradeStyle)(this)).TextColor1 = (string)(((ByteBuf)(_buf)).ReadString());
			((CAttributeGradeStyle)(this)).TextColor2 = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CAttributeGradeStyle DeserializeCAttributeGradeStyle(ByteBuf _buf)
		{
			return new CAttributeGradeStyle(_buf);
		}

		public override int GetTypeId()
		{
			return -1914815117;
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
			array[0] = "{ GradeType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CAttributeGradeStyle)(this)).GradeType.ToString();
			array[2] = ",GradeName:";
			array[3] = ((CAttributeGradeStyle)(this)).GradeName.ToString();
			array[4] = ",ImageColor:";
			array[5] = ((CAttributeGradeStyle)(this)).ImageColor;
			array[6] = ",TextColor1:";
			array[7] = ((CAttributeGradeStyle)(this)).TextColor1;
			array[8] = ",TextColor2:";
			array[9] = ((CAttributeGradeStyle)(this)).TextColor2;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAttributeGradeStyle)(this)).GradeName.ToString();
		}
	}
}
