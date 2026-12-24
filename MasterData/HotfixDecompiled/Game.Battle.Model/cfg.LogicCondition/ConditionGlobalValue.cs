namespace cfg.LogicCondition
{
	[Serializable]
	[Name("剧情变量", 0)]
	public sealed class ConditionGlobalValue : ConditionBase
	{
		[fsSerializeAs("FieldName")]
		[LubanName("FieldName")]
		private cfg.dialogue.GlobalStoryFieldType __FieldName;

		[fsSerializeAs("Compare")]
		[LubanName("Compare")]
		private int __Compare;

		[fsSerializeAs("ValueLimit")]
		[LubanName("ValueLimit")]
		private int __ValueLimit;

		public const int __ID__ = 1636136292;

		public cfg.dialogue.GlobalStoryFieldType FieldName
		{
			get
			{
				return __FieldName;
			}
			set
			{
				__FieldName = value;
			}
		}

		public int Compare
		{
			get
			{
				return __Compare;
			}
			set
			{
				__Compare = value;
			}
		}

		public int ValueLimit
		{
			get
			{
				return __ValueLimit;
			}
			set
			{
				__ValueLimit = value;
			}
		}

		public ConditionGlobalValue(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionGlobalValue)(this)).FieldName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionGlobalValue)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionGlobalValue)(this)).ValueLimit = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionGlobalValue)(this)).FieldName = (cfg.dialogue.GlobalStoryFieldType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionGlobalValue)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionGlobalValue)(this)).ValueLimit = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionGlobalValue DeserializeConditionGlobalValue(ByteBuf _buf)
		{
			return new ConditionGlobalValue(_buf);
		}

		public override int GetTypeId()
		{
			return 1636136292;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ FieldName:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.LogicCondition.ConditionGlobalValue)(this)).FieldName.ToString();
			array[2] = ",Compare:";
			array[3] = ((cfg.LogicCondition.ConditionGlobalValue)(this)).Compare.ToString();
			array[4] = ",ValueLimit:";
			array[5] = ((cfg.LogicCondition.ConditionGlobalValue)(this)).ValueLimit.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.LogicCondition.ConditionGlobalValue)(this)).FieldName.ToString();
		}
	}
}
