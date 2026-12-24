namespace cfg.action
{
	public class TbComboSelector : TableBase<CComboSelector>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CComboSelector, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CComboSelector x)
			{
				return new ValueDropdownItem(((CComboSelector)(x)).ID + " " + ((CComboSelector)(x)).DisplayName(), ((CComboSelector)(x)).ID);
			}
		}

		private readonly Dictionary<int, CComboSelector> _dataMap;

		private readonly List<CComboSelector> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CComboSelector> DataMap => _dataMap;

		public List<CComboSelector> DataList => _dataList;

		public CComboSelector this[int key] => _dataMap[key];

		public TbComboSelector(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1897_default;
			__obf_state_1897_2:
				if (num2 > 0)
				{
					goto __obf_state_1897_0;
				}
				return;
			__obf_state_1897_0:
				{
					CComboSelector cComboSelector = CComboSelector.DeserializeCComboSelector((ByteBuf)(_buf));
					_dataList.Add(cComboSelector);
					_dataMap.Add(((CComboSelector)(cComboSelector)).ID, cComboSelector);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1897_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CComboSelector>();
					_dataList = new List<CComboSelector>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1897_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CComboSelector cComboSelector = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0096;
				case 3:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0096;
				case 1:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CComboSelector)(_dataMap[((CComboSelector)(cComboSelector)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cComboSelector = CComboSelector.DeserializeCComboSelector((ByteBuf)(_buf));
						if (!((TableBase<CComboSelector>)(this)).AddItem((CComboSelector)(cComboSelector)))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0096:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CComboSelector item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CComboSelector)(item)).ID, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CComboSelector item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((CComboSelector)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CComboSelector> list = default;
			Func<CComboSelector, ValueDropdownItem> func = default;
			while (true)
			{
				List<CComboSelector> list2;
				Func<CComboSelector, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CComboSelector x) => new ValueDropdownItem(((CComboSelector)(x)).ID + " " + ((CComboSelector)(x)).DisplayName(), ((CComboSelector)(x)).ID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CComboSelector>)(list)).Select((Func<CComboSelector, ValueDropdownItem>)(func));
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

		public CComboSelector GetOrDefault(int key)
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

		public CComboSelector Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CComboSelector>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((CComboSelector)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CComboSelector>.Enumerator enumerator = _dataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((CComboSelector)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
