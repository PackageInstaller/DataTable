namespace cfg.CommonEffect
{
	[Serializable]
	[Name("战斗结果额外心得卡", 0)]
	public sealed class BattleResultExtraChessCard : CultivationEffectBase
	{
		[fsSerializeAs("ResultType")]
		[LubanName("ResultType")]
		private cfg.DungeonConf.EBattleResultType __ResultType;

		[fsSerializeAs("RewardId")]
		[LubanName("RewardId")]
		private int __RewardId;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		public const int __ID__ = -516025305;

		public cfg.DungeonConf.EBattleResultType ResultType
		{
			get
			{
				return __ResultType;
			}
			set
			{
				__ResultType = value;
			}
		}

		public int RewardId
		{
			get
			{
				return __RewardId;
			}
			set
			{
				__RewardId = value;
			}
		}

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public BattleResultExtraChessCard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).ResultType = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).RewardId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).ResultType = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).RewardId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultExtraChessCard)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleResultExtraChessCard DeserializeBattleResultExtraChessCard(ByteBuf _buf)
		{
			return new BattleResultExtraChessCard(_buf);
		}

		public override int GetTypeId()
		{
			return -294901920 ^ 0xF523347;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ResultType:";
			array[1] = ((cfg.CommonEffect.BattleResultExtraChessCard)(this)).ResultType.ToString();
			array[2] = ",RewardId:";
			array[3] = ((cfg.CommonEffect.BattleResultExtraChessCard)(this)).RewardId.ToString();
			array[4] = ",Count:";
			array[5] = ((cfg.CommonEffect.BattleResultExtraChessCard)(this)).Count.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
