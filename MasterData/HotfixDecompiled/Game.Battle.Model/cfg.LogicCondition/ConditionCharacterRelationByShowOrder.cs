namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色关系值按站位", 0)]
	public sealed class ConditionCharacterRelationByShowOrder : ConditionBase
	{
		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("TargetShowOrder")]
		[LubanName("TargetShowOrder")]
		private int __TargetShowOrder;

		[fsSerializeAs("MinRelation")]
		[LubanName("MinRelation")]
		private int __MinRelation;

		[fsSerializeAs("MaxRelation")]
		[LubanName("MaxRelation")]
		private int __MaxRelation;

		public const int __ID__ = 1276874527;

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

		public int TargetShowOrder
		{
			get
			{
				return __TargetShowOrder;
			}
			set
			{
				__TargetShowOrder = value;
			}
		}

		public int MinRelation
		{
			get
			{
				return __MinRelation;
			}
			set
			{
				__MinRelation = value;
			}
		}

		public int MaxRelation
		{
			get
			{
				return __MaxRelation;
			}
			set
			{
				__MaxRelation = value;
			}
		}

		public ConditionCharacterRelationByShowOrder(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterRelationByShowOrder DeserializeConditionCharacterRelationByShowOrder(ByteBuf _buf)
		{
			return new ConditionCharacterRelationByShowOrder(_buf);
		}

		public override int GetTypeId()
		{
			return 1276874527;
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ShowOrder:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).ShowOrder.ToString();
			array[2] = ",TargetShowOrder:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).TargetShowOrder.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",MinRelation:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MinRelation.ToString();
			array[6] = ",MaxRelation:";
			array[7] = ((cfg.LogicCondition.ConditionCharacterRelationByShowOrder)(this)).MaxRelation.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
