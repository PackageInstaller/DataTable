namespace cfg.chess_card_shop
{
	public class TbCultivationShopRule : TableBase<CCultivationShopRule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationShopRule, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationShopRule x)
			{
				return new ValueDropdownItem(((cfg.chess_card_shop.CCultivationShopRule)(x)).ScriptID + " " + ((cfg.chess_card_shop.CCultivationShopRule)(x)).DisplayName(), ((cfg.chess_card_shop.CCultivationShopRule)(x)).ScriptID);
			}
		}

		private readonly Dictionary<int, CCultivationShopRule> _dataMap;

		private readonly List<CCultivationShopRule> _dataList;

		public override string NameSpace => "chess_card_shop";

		public Dictionary<int, CCultivationShopRule> DataMap => _dataMap;

		public List<CCultivationShopRule> DataList => _dataList;

		public CCultivationShopRule this[int key] => _dataMap[key];

		public TbCultivationShopRule(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationShopRule>();
					_dataList = new List<CCultivationShopRule>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					CCultivationShopRule cCultivationShopRule = cfg.chess_card_shop.CCultivationShopRule.DeserializeCCultivationShopRule((ByteBuf)(_buf));
					_dataList.Add(cCultivationShopRule);
					_dataMap.Add(((cfg.chess_card_shop.CCultivationShopRule)(cCultivationShopRule)).ScriptID, cCultivationShopRule);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			CCultivationShopRule cCultivationShopRule = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationShopRule = cfg.chess_card_shop.CCultivationShopRule.DeserializeCCultivationShopRule((ByteBuf)(_buf));
					if (!((TableBase<cfg.chess_card_shop.CCultivationShopRule>)(this)).AddItem((cfg.chess_card_shop.CCultivationShopRule)(cCultivationShopRule)))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.chess_card_shop.CCultivationShopRule)(_dataMap[((cfg.chess_card_shop.CCultivationShopRule)(cCultivationShopRule)).ScriptID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					num2 -= 1;
					goto IL_0055;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0055;
					}
					IL_0055:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCultivationShopRule item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.chess_card_shop.CCultivationShopRule)(item)).ScriptID, item)) ? 1 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationShopRule item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataMap.Remove(((cfg.chess_card_shop.CCultivationShopRule)(item)).ScriptID);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationShopRule> list = default;
			Func<CCultivationShopRule, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationShopRule> list2;
				Func<CCultivationShopRule, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationShopRule x) => new ValueDropdownItem(((cfg.chess_card_shop.CCultivationShopRule)(x)).ScriptID + " " + ((cfg.chess_card_shop.CCultivationShopRule)(x)).DisplayName(), ((cfg.chess_card_shop.CCultivationShopRule)(x)).ScriptID));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.chess_card_shop.CCultivationShopRule>)(list)).Select((Func<cfg.chess_card_shop.CCultivationShopRule, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCultivationShopRule GetOrDefault(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public CCultivationShopRule Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationShopRule>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((cfg.chess_card_shop.CCultivationShopRule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationShopRule>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((cfg.chess_card_shop.CCultivationShopRule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
	}
}
