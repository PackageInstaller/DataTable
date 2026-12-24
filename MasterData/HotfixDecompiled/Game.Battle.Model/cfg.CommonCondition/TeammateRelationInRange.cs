namespace cfg.CommonCondition
{
	[Serializable]
	[Name("队友关系值在区间内", 0)]
	public sealed class TeammateRelationInRange : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		[fsSerializeAs("RelationType")]
		[LubanName("RelationType")]
		private int __RelationType;

		public const int __ID__ = 2076606844;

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

		public int RelationType
		{
			get
			{
				return __RelationType;
			}
			set
			{
				__RelationType = value;
			}
		}

		public TeammateRelationInRange(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.TeammateRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeammateRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeammateRelationInRange)(this)).RelationType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.TeammateRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeammateRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.TeammateRelationInRange)(this)).RelationType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeammateRelationInRange DeserializeTeammateRelationInRange(ByteBuf _buf)
		{
			return new TeammateRelationInRange(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((393832863), (83313924));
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
			array[0] = "{ Min:";
			array[1] = ((cfg.CommonCondition.TeammateRelationInRange)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.TeammateRelationInRange)(this)).Max.ToString();
			array[4] = ",RelationType:";
			array[5] = ((cfg.CommonCondition.TeammateRelationInRange)(this)).RelationType.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
