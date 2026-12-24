namespace cfg.CommonEffect
{
	[Serializable]
	[Name("增加心得卡商店卡组", 0)]
	public sealed class ShopCardGroup : CultivationEffectBase
	{
		[fsSerializeAs("group_id")]
		[LubanName("group_id")]
		private int __group_id;

		public const int __ID__ = -937781273;

		public int GroupId
		{
			get
			{
				return __group_id;
			}
			set
			{
				__group_id = value;
			}
		}

		public ShopCardGroup(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ShopCardGroup)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ShopCardGroup)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ShopCardGroup DeserializeShopCardGroup(ByteBuf _buf)
		{
			return new ShopCardGroup(_buf);
		}

		public override int GetTypeId()
		{
			return -937781273;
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
			return "{ GroupId:" + ((cfg.CommonEffect.ShopCardGroup)(this)).GroupId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
