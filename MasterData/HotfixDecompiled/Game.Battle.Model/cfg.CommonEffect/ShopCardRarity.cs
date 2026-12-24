namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改商店心得卡稀有度概率", 0)]
	public sealed class ShopCardRarity : CultivationEffectBase
	{
		[fsSerializeAs("rarity")]
		[LubanName("rarity")]
		private cfg.Board.ERarityType __rarity;

		public const int __ID__ = 1292850499;

		public cfg.Board.ERarityType Rarity
		{
			get
			{
				return __rarity;
			}
			set
			{
				__rarity = value;
			}
		}

		public ShopCardRarity(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ShopCardRarity)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ShopCardRarity)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ShopCardRarity DeserializeShopCardRarity(ByteBuf _buf)
		{
			return new ShopCardRarity(_buf);
		}

		public override int GetTypeId()
		{
			return 1292850499;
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
			return "{ Rarity:" + ((cfg.CommonEffect.ShopCardRarity)(this)).Rarity.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
