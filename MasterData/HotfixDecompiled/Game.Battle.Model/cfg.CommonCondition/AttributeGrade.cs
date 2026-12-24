namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色属性级别", 0)]
	public sealed class AttributeGrade : CultivationConditionBase
	{
		[fsSerializeAs("CharacterCount")]
		[LubanName("CharacterCount")]
		private int __CharacterCount;

		[fsSerializeAs("AttrType")]
		[LubanName("AttrType")]
		private int __AttrType;

		[fsSerializeAs("AttrGrade")]
		[LubanName("AttrGrade")]
		private int __AttrGrade;

		public const int __ID__ = -1498600167;

		public int CharacterCount
		{
			get
			{
				return __CharacterCount;
			}
			set
			{
				__CharacterCount = value;
			}
		}

		public int AttrType
		{
			get
			{
				return __AttrType;
			}
			set
			{
				__AttrType = value;
			}
		}

		public int AttrGrade
		{
			get
			{
				return __AttrGrade;
			}
			set
			{
				__AttrGrade = value;
			}
		}

		public AttributeGrade(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.AttributeGrade)(this)).CharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.AttributeGrade)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.AttributeGrade)(this)).AttrGrade = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.AttributeGrade)(this)).CharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.AttributeGrade)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.AttributeGrade)(this)).AttrGrade = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AttributeGrade DeserializeAttributeGrade(ByteBuf _buf)
		{
			return new AttributeGrade(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1949480739), (484191379));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ CharacterCount:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.AttributeGrade)(this)).CharacterCount.ToString();
			array[2] = ",AttrType:";
			array[3] = ((cfg.CommonCondition.AttributeGrade)(this)).AttrType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",AttrGrade:";
			array[5] = ((cfg.CommonCondition.AttributeGrade)(this)).AttrGrade.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
