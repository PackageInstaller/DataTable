namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改商店心得卡整体售价", 0)]
	public sealed class ShopCardPrice : CultivationEffectBase
	{
		public const int __ID__ = -929475919;

		public ShopCardPrice(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ShopCardPrice DeserializeShopCardPrice(ByteBuf _buf)
		{
			return new ShopCardPrice(_buf);
		}

		public override int GetTypeId()
		{
			return -929475919;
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
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
