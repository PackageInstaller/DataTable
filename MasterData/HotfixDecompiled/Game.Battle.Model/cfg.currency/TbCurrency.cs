namespace cfg.currency
{
	public class TbCurrency : TableBase<Currency>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Currency, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Currency x)
			{
				return new ValueDropdownItem(((Currency)(x)).Id + " " + ((Currency)(x)).DisplayName(), ((Currency)(x)).Id);
			}
		}

		private readonly Dictionary<int, Currency> _dataMap;

		private readonly List<Currency> _dataList;

		public override string NameSpace => "currency";

		public Dictionary<int, Currency> DataMap => _dataMap;

		public List<Currency> DataList => _dataList;

		public Currency this[int key] => _dataMap[key];

		public TbCurrency(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, Currency>();
					_dataList = new List<Currency>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					Currency currency = Currency.DeserializeCurrency((ByteBuf)(_buf));
					_dataList.Add(currency);
					_dataMap.Add(((Currency)(currency)).Id, currency);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			Currency currency = default;
			int num3 = default;
						goto __obf_state_1649_default;
			__obf_state_1649_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				currency = Currency.DeserializeCurrency((ByteBuf)(_buf));
				if (!((TableBase<Currency>)(this)).AddItem((Currency)(currency)))
				{
					goto __obf_state_1649_4;
				}
				goto IL_0078;
			__obf_state_1649_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1649_3:
				if (num3 > 0)
				{
					goto __obf_state_1649_0;
				}
				return;
			__obf_state_1649_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_0022;
			__obf_state_1649_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((Currency)(_dataMap[((Currency)(currency)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0078;
				}
			IL_0078:
				goto __obf_state_1649_1;
			IL_0022:
				goto __obf_state_1649_3;


		}

		public override bool AddItem(Currency item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((Currency)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(Currency item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((Currency)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<Currency, ValueDropdownItem> func = default;
			List<Currency> list = default;
			while (true)
			{
				List<Currency> list2;
				Func<Currency, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (Currency x) => new ValueDropdownItem(((Currency)(x)).Id + " " + ((Currency)(x)).DisplayName(), ((Currency)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<Currency>)(list)).Select((Func<Currency, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public Currency GetOrDefault(int key)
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

		public Currency Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Currency>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Currency)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Currency>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((Currency)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
