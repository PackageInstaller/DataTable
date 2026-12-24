namespace cfg.CommonCondition
{
	[Serializable]
	[Name("指定队友关系值在区间内通过站位", 0)]
	public sealed class CharacterRelationInRangeByShowPos : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		public const int __ID__ = -1861167953;

		public int Min
		{
			get
			{
				return __Min;
			}
			set
			{
				__Min = value;
			}
		}

		public int Max
		{
			get
			{
				return __Max;
			}
			set
			{
				__Max = value;
			}
		}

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

		public CharacterRelationInRangeByShowPos(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterRelationInRangeByShowPos DeserializeCharacterRelationInRangeByShowPos(ByteBuf _buf)
		{
			return new CharacterRelationInRangeByShowPos(_buf);
		}

		public override int GetTypeId()
		{
			return -1861167953;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Min:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).Max.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ShowOrder:";
			array[5] = ((cfg.CommonCondition.CharacterRelationInRangeByShowPos)(this)).ShowOrder.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
