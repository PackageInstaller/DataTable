namespace cfg.CommonEffect
{
	[Serializable]
	[Name("商店可以购买额外的心得卡", 0)]
	public sealed class ShopCardExtra : CultivationEffectBase
	{
		[fsSerializeAs("group_id")]
		[LubanName("group_id")]
		private int __group_id;

		[fsSerializeAs("count")]
		[LubanName("count")]
		private int __count;

		public const int __ID__ = -939444872;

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

		public int Count
		{
			get
			{
				return __count;
			}
			set
			{
				__count = value;
			}
		}

		public ShopCardExtra(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ShopCardExtra)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ShopCardExtra)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ShopCardExtra)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ShopCardExtra)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ShopCardExtra DeserializeShopCardExtra(ByteBuf _buf)
		{
			return new ShopCardExtra(_buf);
		}

		public override int GetTypeId()
		{
			return -939444872;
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
			array[0] = "{ GroupId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.ShopCardExtra)(this)).GroupId.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.CommonEffect.ShopCardExtra)(this)).Count.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
