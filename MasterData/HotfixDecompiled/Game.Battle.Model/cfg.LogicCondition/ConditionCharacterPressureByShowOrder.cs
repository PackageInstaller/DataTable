namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色压力值按站位", 0)]
	public sealed class ConditionCharacterPressureByShowOrder : ConditionBase
	{
		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("MinValue")]
		[LubanName("MinValue")]
		private int __MinValue;

		[fsSerializeAs("MaxValue")]
		[LubanName("MaxValue")]
		private int __MaxValue;

		public const int __ID__ = 379591478;

		public int ShowOrder
		{
			get
			{
				return __ShowOrder;
			}
			set
			{
				__ShowOrder = value;
			}
		}

		public int MinValue
		{
			get
			{
				return __MinValue;
			}
			set
			{
				__MinValue = value;
			}
		}

		public int MaxValue
		{
			get
			{
				return __MaxValue;
			}
			set
			{
				__MaxValue = value;
			}
		}

		public ConditionCharacterPressureByShowOrder(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MinValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterPressureByShowOrder DeserializeConditionCharacterPressureByShowOrder(ByteBuf _buf)
		{
			return new ConditionCharacterPressureByShowOrder(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1390729801), (-1011138323));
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ShowOrder:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).ShowOrder.ToString();
			array[2] = ",MinValue:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MinValue.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",MaxValue:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterPressureByShowOrder)(this)).MaxValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
