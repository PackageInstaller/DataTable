namespace cfg.CommonEffect
{
	[Serializable]
	[Name("给随机一次性心得卡", 0)]
	public sealed class GainRandomChessBeforeStart : CultivationEffectBase
	{
		[fsSerializeAs("RewardID")]
		[LubanName("RewardID")]
		private int __RewardID;

		public const int __ID__ = 997644311;

		public int RewardID
		{
			get
			{
				return __RewardID;
			}
			set
			{
				__RewardID = value;
			}
		}

		public GainRandomChessBeforeStart(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.GainRandomChessBeforeStart)(this)).RewardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.GainRandomChessBeforeStart)(this)).RewardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainRandomChessBeforeStart DeserializeGainRandomChessBeforeStart(ByteBuf _buf)
		{
			return new GainRandomChessBeforeStart(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1208502768), (-210858457));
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
			return "{ RewardID:" + ((cfg.CommonEffect.GainRandomChessBeforeStart)(this)).RewardID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
