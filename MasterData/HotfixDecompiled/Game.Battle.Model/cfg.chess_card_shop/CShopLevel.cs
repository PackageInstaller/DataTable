namespace cfg.chess_card_shop
{
	[Serializable]
	public sealed class CShopLevel : BeanBase
	{
		[fsSerializeAs("ShopLevel")]
		[LubanName("ShopLevel")]
		private int __ShopLevel;

		[fsSerializeAs("RefreshTimes")]
		[LubanName("RefreshTimes")]
		private int __RefreshTimes;

		[fsSerializeAs("UpgradeTimes")]
		[LubanName("UpgradeTimes")]
		private int __UpgradeTimes;

		[fsSerializeAs("CardGroupID")]
		[LubanName("CardGroupID")]
		private int __CardGroupID;

		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		[fsSerializeAs("CardLevelMax")]
		[LubanName("CardLevelMax")]
		private int __CardLevelMax;

		public const int __ID__ = 427567059;

		public int ShopLevel
		{
			get
			{
				return __ShopLevel;
			}
			set
			{
				__ShopLevel = value;
			}
		}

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

		public int UpgradeTimes
		{
			get
			{
				return __UpgradeTimes;
			}
			set
			{
				__UpgradeTimes = value;
			}
		}

		public int CardGroupID
		{
			get
			{
				return __CardGroupID;
			}
			set
			{
				__CardGroupID = value;
			}
		}

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public int CardLevelMax
		{
			get
			{
				return __CardLevelMax;
			}
			set
			{
				__CardLevelMax = value;
			}
		}

		public CShopLevel(ByteBuf _buf)
		{
			((cfg.chess_card_shop.CShopLevel)(this)).ShopLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).RefreshTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).UpgradeTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).CardGroupID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).CardLevelMax = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.chess_card_shop.CShopLevel)(this)).ShopLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).RefreshTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).UpgradeTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).CardGroupID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.chess_card_shop.CShopLevel)(this)).CardLevelMax = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CShopLevel DeserializeCShopLevel(ByteBuf _buf)
		{
			return new CShopLevel(_buf);
		}

		public override int GetTypeId()
		{
			return 427567059;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ ShopLevel:";
			array[1] = ((cfg.chess_card_shop.CShopLevel)(this)).ShopLevel.ToString();
			array[2] = ",RefreshTimes:";
			array[3] = ((cfg.chess_card_shop.CShopLevel)(this)).RefreshTimes.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",UpgradeTimes:";
			array[5] = ((cfg.chess_card_shop.CShopLevel)(this)).UpgradeTimes.ToString();
			array[6] = ",CardGroupID:";
			array[7] = ((cfg.chess_card_shop.CShopLevel)(this)).CardGroupID.ToString();
			array[8] = ",Num:";
			array[9] = ((cfg.chess_card_shop.CShopLevel)(this)).Num.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",CardLevelMax:";
			array[11] = ((cfg.chess_card_shop.CShopLevel)(this)).CardLevelMax.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
