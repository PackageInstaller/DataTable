namespace cfg.CommonEffect
{
	[Serializable]
	[Name("刷新商店费用减少", 0)]
	public sealed class ShopRefreshPTDecreasement : CultivationEffectBase
	{
		[fsSerializeAs("RefreshTimes")]
		[LubanName("RefreshTimes")]
		private int __RefreshTimes;

		public const int __ID__ = -1474622125;

		public int RefreshTimes
		{
			get
			{
				return __RefreshTimes;
			}
			set
			{
				__RefreshTimes = value;
			}
		}

		public ShopRefreshPTDecreasement(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ShopRefreshPTDecreasement)(this)).RefreshTimes = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ShopRefreshPTDecreasement)(this)).RefreshTimes = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ShopRefreshPTDecreasement DeserializeShopRefreshPTDecreasement(ByteBuf _buf)
		{
			return new ShopRefreshPTDecreasement(_buf);
		}

		public override int GetTypeId()
		{
			return -1474622125;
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
			return "{ RefreshTimes:" + ((cfg.CommonEffect.ShopRefreshPTDecreasement)(this)).RefreshTimes + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
