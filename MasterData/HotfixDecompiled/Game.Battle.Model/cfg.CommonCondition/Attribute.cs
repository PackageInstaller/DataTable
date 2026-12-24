namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色属性数值", 0)]
	public sealed class Attribute : CultivationConditionBase
	{
		[fsSerializeAs("CharacterCount")]
		[LubanName("CharacterCount")]
		private int __CharacterCount;

		[fsSerializeAs("AttrType")]
		[LubanName("AttrType")]
		private int __AttrType;

		[fsSerializeAs("AttrValue")]
		[LubanName("AttrValue")]
		private int __AttrValue;

		public const int __ID__ = 1124093278;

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

		public int AttrValue
		{
			get
			{
				return __AttrValue;
			}
			set
			{
				__AttrValue = value;
			}
		}

		public Attribute(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.Attribute)(this)).CharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.Attribute)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.Attribute)(this)).AttrValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.Attribute)(this)).CharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.Attribute)(this)).AttrType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.Attribute)(this)).AttrValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static Attribute DeserializeAttribute(ByteBuf _buf)
		{
			return new Attribute(_buf);
		}

		public override int GetTypeId()
		{
			return 1124093278;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterCount:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.Attribute)(this)).CharacterCount.ToString();
			array[2] = ",AttrType:";
			array[3] = ((cfg.CommonCondition.Attribute)(this)).AttrType.ToString();
			array[4] = ",AttrValue:";
			array[5] = ((cfg.CommonCondition.Attribute)(this)).AttrValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
