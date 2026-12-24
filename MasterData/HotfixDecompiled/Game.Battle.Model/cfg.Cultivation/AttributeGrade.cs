namespace cfg.Cultivation
{
	[Serializable]
	public sealed class AttributeGrade : BeanBase
	{
		[fsSerializeAs("GradeType")]
		[LubanName("GradeType")]
		private EAttributeGradeType __GradeType;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Limit")]
		[LubanName("Limit")]
		private int __Limit;

		[fsSerializeAs("GrowthSmallLimit")]
		[LubanName("GrowthSmallLimit")]
		private int __GrowthSmallLimit;

		[fsSerializeAs("GrowthMidLimit")]
		[LubanName("GrowthMidLimit")]
		private int __GrowthMidLimit;

		[fsSerializeAs("GrowthLargeLimit")]
		[LubanName("GrowthLargeLimit")]
		private int __GrowthLargeLimit;

		public const int __ID__ = -1080457829;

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

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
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

		public int GrowthSmallLimit
		{
			get
			{
				return __GrowthSmallLimit;
			}
			set
			{
				__GrowthSmallLimit = value;
			}
		}

		public int GrowthMidLimit
		{
			get
			{
				return __GrowthMidLimit;
			}
			set
			{
				__GrowthMidLimit = value;
			}
		}

		public int GrowthLargeLimit
		{
			get
			{
				return __GrowthLargeLimit;
			}
			set
			{
				__GrowthLargeLimit = value;
			}
		}

		public AttributeGrade(ByteBuf _buf)
		{
			((cfg.Cultivation.AttributeGrade)(this)).GradeType = (cfg.Cultivation.EAttributeGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.AttributeGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.AttributeGrade)(this)).GradeType = (cfg.Cultivation.EAttributeGradeType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.AttributeGrade)(this)).Limit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AttributeGrade DeserializeAttributeGrade(ByteBuf _buf)
		{
			return new AttributeGrade(_buf);
		}

		public override int GetTypeId()
		{
			return -1080457829;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ GradeType:";
			array[1] = ((cfg.Cultivation.AttributeGrade)(this)).GradeType.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Cultivation.AttributeGrade)(this)).Name;
			array[4] = ",Limit:";
			array[5] = ((cfg.Cultivation.AttributeGrade)(this)).Limit.ToString();
			array[6] = ",GrowthSmallLimit:";
			array[7] = ((cfg.Cultivation.AttributeGrade)(this)).GrowthSmallLimit.ToString();
			array[8] = ",GrowthMidLimit:";
			array[9] = ((cfg.Cultivation.AttributeGrade)(this)).GrowthMidLimit.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",GrowthLargeLimit:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Cultivation.AttributeGrade)(this)).GrowthLargeLimit.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Cultivation.AttributeGrade)(this)).Name.ToString();
		}
	}
}
