namespace cfg.CommonEffect
{
	[Serializable]
	[Name("商店初始等级", 0)]
	public sealed class ShopInitLevel : CultivationEffectBase
	{
		public const int __ID__ = -946171156;

		public ShopInitLevel(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ShopInitLevel DeserializeShopInitLevel(ByteBuf _buf)
		{
			return new ShopInitLevel(_buf);
		}

		public override int GetTypeId()
		{
			return -946171156;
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
