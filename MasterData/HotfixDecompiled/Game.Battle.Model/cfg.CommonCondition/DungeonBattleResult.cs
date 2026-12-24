namespace cfg.CommonCondition
{
	[Serializable]
	[Name("战斗结果", 0)]
	public sealed class DungeonBattleResult : CultivationStatusConditionBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("BattleResult")]
		[LubanName("BattleResult")]
		private int __BattleResult;

		public const int __ID__ = 1809505041;

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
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

		public DungeonBattleResult(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.DungeonBattleResult)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DungeonBattleResult)(this)).BattleResult = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.DungeonBattleResult)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DungeonBattleResult)(this)).BattleResult = (((ByteBuf)(_buf)).ReadInt());
		}

		public static DungeonBattleResult DeserializeDungeonBattleResult(ByteBuf _buf)
		{
			return new DungeonBattleResult(_buf);
		}

		public override int GetTypeId()
		{
			return 0x4841BEFA ^ 597386731;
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
			array[0] = "{ DungeonID:";
			array[1] = ((cfg.CommonCondition.DungeonBattleResult)(this)).DungeonID.ToString();
			array[2] = ",BattleResult:";
			array[3] = ((cfg.CommonCondition.DungeonBattleResult)(this)).BattleResult.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
