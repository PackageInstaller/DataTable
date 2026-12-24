namespace cfg.LogicCondition
{
	[Serializable]
	[Name("战斗结果判断", 0)]
	public sealed class ConditionBattleResult : ConditionBase
	{
		[fsSerializeAs("DungeonId")]
		[LubanName("DungeonId")]
		private int __DungeonId;

		[fsSerializeAs("Compare")]
		[LubanName("Compare")]
		private int __Compare;

		public const int __ID__ = 1927662559;

		public int DungeonId
		{
			get
			{
				return __DungeonId;
			}
			set
			{
				__DungeonId = value;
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

		public ConditionBattleResult(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionBattleResult)(this)).DungeonId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleResult)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionBattleResult)(this)).DungeonId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleResult)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionBattleResult DeserializeConditionBattleResult(ByteBuf _buf)
		{
			return new ConditionBattleResult(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-2072854791), (160374679));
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
			string[] array = new string[5];
			array[0] = "{ DungeonId:";
			array[1] = ((cfg.LogicCondition.ConditionBattleResult)(this)).DungeonId.ToString();
			array[2] = ",Compare:";
			array[3] = ((cfg.LogicCondition.ConditionBattleResult)(this)).Compare.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
