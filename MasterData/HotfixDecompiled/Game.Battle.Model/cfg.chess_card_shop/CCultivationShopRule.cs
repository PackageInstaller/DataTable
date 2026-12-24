namespace cfg.chess_card_shop
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationShopRule : BeanBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ShopLevelList")]
		[LubanName("ShopLevelList")]
		private List<CShopLevel> __ShopLevelList;

		public const int __ID__ = -1789389883;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public List<CShopLevel> ShopLevelList
		{
			get
			{
				return __ShopLevelList;
			}
			set
			{
				__ShopLevelList = value;
			}
		}

		public CCultivationShopRule(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1675_default;
			__obf_state_1675_1:
				if (num3 < num2)
				{
					goto __obf_state_1675_0;
				}
				return;
			__obf_state_1675_0:
				{
					CShopLevel item = cfg.chess_card_shop.CShopLevel.DeserializeCShopLevel((ByteBuf)(_buf));
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1675_default:
				{
					base..ctor();
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList = (List<cfg.chess_card_shop.CShopLevel>)(new List<CShopLevel>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1675_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CShopLevel item = cfg.chess_card_shop.CShopLevel.DeserializeCShopLevel((ByteBuf)(_buf));
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList.Add(item);
					num3 += 1;
					break;
				}
				default:
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList = (List<cfg.chess_card_shop.CShopLevel>)(new List<CShopLevel>(num2));
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public static CCultivationShopRule DeserializeCCultivationShopRule(ByteBuf _buf)
		{
			return new CCultivationShopRule(_buf);
		}

		public override int GetTypeId()
		{
			return -1789389883;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CShopLevel>.Enumerator enumerator = ((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList.GetEnumerator();
				try
				{
					CShopLevel cShopLevel = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 3:
								break;
							case 0:
								((cfg.chess_card_shop.CShopLevel)(cShopLevel)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CShopLevel current = enumerator.Current;
								if (current == null)
								{
									cShopLevel = current;
									num = 3;
								}
								else
								{
									cShopLevel = current;
									num = 0;
								}
								continue;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CShopLevel>.Enumerator enumerator = ((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList.GetEnumerator();
				try
				{
					CShopLevel cShopLevel = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 0:
								((cfg.chess_card_shop.CShopLevel)(cShopLevel)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							default:
							{
								CShopLevel current = enumerator.Current;
								if (current == null)
								{
									cShopLevel = current;
									num = 3;
								}
								else
								{
									cShopLevel = current;
									num = 0;
								}
								continue;
							}
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScriptID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.chess_card_shop.CCultivationShopRule)(this)).ScriptID.ToString();
			array[2] = ",ShopLevelList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.chess_card_shop.CShopLevel>)(((cfg.chess_card_shop.CCultivationShopRule)(this)).ShopLevelList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
