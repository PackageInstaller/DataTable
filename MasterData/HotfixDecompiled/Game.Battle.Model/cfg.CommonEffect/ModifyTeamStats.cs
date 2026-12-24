namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改队伍数值（新）", 0)]
	public sealed class ModifyTeamStats : CultivationEffectBase
	{
		[fsSerializeAs("RewardType")]
		[LubanName("RewardType")]
		private cfg.Cultivation.ERewardType __RewardType;

		public const int __ID__ = 1737835030;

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

		public ModifyTeamStats(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ModifyTeamStats)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ModifyTeamStats)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ModifyTeamStats DeserializeModifyTeamStats(ByteBuf _buf)
		{
			return new ModifyTeamStats(_buf);
		}

		public override int GetTypeId()
		{
			return 1737835030;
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
			return "{ RewardType:" + ((cfg.CommonEffect.ModifyTeamStats)(this)).RewardType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
