namespace cfg.CommonEffect
{
	[Serializable]
	[Name("商店批量购买折扣", 0)]
	public sealed class ChessCardBatchBuyDiscount : CultivationEffectBase
	{
		[fsSerializeAs("BuyCountThreshold")]
		[LubanName("BuyCountThreshold")]
		private int __BuyCountThreshold;

		public const int __ID__ = -323680117;

		public int BuyCountThreshold
		{
			get
			{
				return __BuyCountThreshold;
			}
			set
			{
				__BuyCountThreshold = value;
			}
		}

		public ChessCardBatchBuyDiscount(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ChessCardBatchBuyDiscount)(this)).BuyCountThreshold = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessCardBatchBuyDiscount)(this)).BuyCountThreshold = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardBatchBuyDiscount DeserializeChessCardBatchBuyDiscount(ByteBuf _buf)
		{
			return new ChessCardBatchBuyDiscount(_buf);
		}

		public override int GetTypeId()
		{
			return -323680117;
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
			return "{ BuyCountThreshold:" + ((cfg.CommonEffect.ChessCardBatchBuyDiscount)(this)).BuyCountThreshold + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
