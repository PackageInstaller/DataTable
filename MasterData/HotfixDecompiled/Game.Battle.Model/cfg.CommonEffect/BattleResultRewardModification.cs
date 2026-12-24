namespace cfg.CommonEffect
{
	[Serializable]
	[Name("战斗结果收益修改", 0)]
	public sealed class BattleResultRewardModification : CultivationEffectBase
	{
		[fsSerializeAs("ResultType")]
		[LubanName("ResultType")]
		private cfg.DungeonConf.EBattleResultType __ResultType;

		[fsSerializeAs("RewardType")]
		[LubanName("RewardType")]
		private cfg.Cultivation.ERewardType __RewardType;

		public const int __ID__ = 1081039634;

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

		public cfg.Cultivation.ERewardType RewardType
		{
			get
			{
				return __RewardType;
			}
			set
			{
				__RewardType = value;
			}
		}

		public BattleResultRewardModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.BattleResultRewardModification)(this)).ResultType = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultRewardModification)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.BattleResultRewardModification)(this)).ResultType = (cfg.DungeonConf.EBattleResultType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleResultRewardModification)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleResultRewardModification DeserializeBattleResultRewardModification(ByteBuf _buf)
		{
			return new BattleResultRewardModification(_buf);
		}

		public override int GetTypeId()
		{
			return 1081039634;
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
			string[] array = new string[5];
			array[0] = "{ ResultType:";
			array[1] = ((cfg.CommonEffect.BattleResultRewardModification)(this)).ResultType.ToString();
			array[2] = ",RewardType:";
			array[3] = ((cfg.CommonEffect.BattleResultRewardModification)(this)).RewardType.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
