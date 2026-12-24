namespace cfg.CommonEffect
{
	[Serializable]
	[Name("心得卡升级次数增加", 0)]
	public sealed class ChessCardUpgradeExtraTimes : CultivationEffectBase
	{
		[fsSerializeAs("ExtraCount")]
		[LubanName("ExtraCount")]
		private int __ExtraCount;

		public const int __ID__ = 2004625876;

		public int ExtraCount
		{
			get
			{
				return __ExtraCount;
			}
			set
			{
				__ExtraCount = value;
			}
		}

		public ChessCardUpgradeExtraTimes(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardUpgradeExtraTimes DeserializeChessCardUpgradeExtraTimes(ByteBuf _buf)
		{
			return new ChessCardUpgradeExtraTimes(_buf);
		}

		public override int GetTypeId()
		{
			return 2004625876;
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
			return "{ ExtraCount:" + ((cfg.CommonEffect.ChessCardUpgradeExtraTimes)(this)).ExtraCount + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
