namespace cfg.CommonCondition
{
	[Serializable]
	[Name("领队关系值在区间内", 0)]
	public sealed class LeaderRelationInRange : CultivationStatusConditionBase
	{
		[fsSerializeAs("Min")]
		[LubanName("Min")]
		private int __Min;

		[fsSerializeAs("Max")]
		[LubanName("Max")]
		private int __Max;

		public const int __ID__ = -501185291;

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

		public LeaderRelationInRange(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.LeaderRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.LeaderRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.LeaderRelationInRange)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.LeaderRelationInRange)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static LeaderRelationInRange DeserializeLeaderRelationInRange(ByteBuf _buf)
		{
			return new LeaderRelationInRange(_buf);
		}

		public override int GetTypeId()
		{
			return -501185291;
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
			string[] array = new string[5];
			array[0] = "{ Min:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.LeaderRelationInRange)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((cfg.CommonCondition.LeaderRelationInRange)(this)).Max.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
