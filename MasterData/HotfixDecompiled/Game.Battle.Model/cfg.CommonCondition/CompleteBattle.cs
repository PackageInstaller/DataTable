namespace cfg.CommonCondition
{
	[Serializable]
	[Name("完成战斗", 0)]
	public sealed class CompleteBattle : CultivationConditionBase
	{
		[fsSerializeAs("BattleID")]
		[LubanName("BattleID")]
		private int __BattleID;

		[fsSerializeAs("BattleResult")]
		[LubanName("BattleResult")]
		private int __BattleResult;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = 1077257679;

		public int BattleID
		{
			get
			{
				return __BattleID;
			}
			set
			{
				__BattleID = value;
			}
		}

		public int BattleResult
		{
			get
			{
				return __BattleResult;
			}
			set
			{
				__BattleResult = value;
			}
		}

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public CompleteBattle(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteBattle)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteBattle)(this)).BattleResult = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteBattle)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteBattle)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteBattle)(this)).BattleResult = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CompleteBattle)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteBattle DeserializeCompleteBattle(ByteBuf _buf)
		{
			return new CompleteBattle(_buf);
		}

		public override int GetTypeId()
		{
			return 1077257679;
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
			array[0] = "{ BattleID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.CompleteBattle)(this)).BattleID.ToString();
			array[2] = ",BattleResult:";
			array[3] = ((cfg.CommonCondition.CompleteBattle)(this)).BattleResult.ToString();
			array[4] = ",FinishNum:";
			array[5] = ((cfg.CommonCondition.CompleteBattle)(this)).FinishNum.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
