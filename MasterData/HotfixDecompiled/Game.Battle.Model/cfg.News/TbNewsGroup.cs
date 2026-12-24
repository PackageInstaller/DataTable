namespace cfg.News
{
	public class TbNewsGroup : TableBase<CNewsGroup>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CNewsGroup, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CNewsGroup x)
			{
				return new ValueDropdownItem(((CNewsGroup)(x)).ID + " " + ((CNewsGroup)(x)).DisplayName(), ((CNewsGroup)(x)).ID);
			}
		}

		private readonly Dictionary<int, CNewsGroup> _dataMap;

		private readonly List<CNewsGroup> _dataList;

		public override string NameSpace => "News";

		public Dictionary<int, CNewsGroup> DataMap => _dataMap;

		public List<CNewsGroup> DataList => _dataList;

		public CNewsGroup this[int key] => _dataMap[key];

		public TbNewsGroup(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1596_default;
			__obf_state_1596_0:
				{
					CNewsGroup cNewsGroup = CNewsGroup.DeserializeCNewsGroup((ByteBuf)(_buf));
					_dataList.Add(cNewsGroup);
					_dataMap.Add(((CNewsGroup)(cNewsGroup)).ID, cNewsGroup);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1596_default:
				base..ctor();
				_dataMap = new Dictionary<int, CNewsGroup>();
				_dataList = new List<CNewsGroup>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1596_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1596_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1596_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CNewsGroup cNewsGroup = default;
			int num2 = default;
						goto __obf_state_1597_default;
			__obf_state_1597_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cNewsGroup = CNewsGroup.DeserializeCNewsGroup((ByteBuf)(_buf));
				if (!((TableBase<CNewsGroup>)(this)).AddItem((CNewsGroup)(cNewsGroup)))
				{
					goto __obf_state_1597_0;
				}
				goto IL_00a7;
			__obf_state_1597_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1597_3;
			__obf_state_1597_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0070;
			__obf_state_1597_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CNewsGroup)(_dataMap[((CNewsGroup)(cNewsGroup)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a7;
			__obf_state_1597_4:
				{
					num2 -= 1;
					goto IL_0070;
				}
			IL_0070:
				goto __obf_state_1597_1;
			IL_00a7:
				goto __obf_state_1597_4;


		}

		public override bool AddItem(CNewsGroup item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((CNewsGroup)(item)).ID, item)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CNewsGroup item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CNewsGroup)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CNewsGroup> list = default;
			Func<CNewsGroup, ValueDropdownItem> func = default;
			while (true)
			{
				List<CNewsGroup> list2;
				Func<CNewsGroup, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CNewsGroup x) => new ValueDropdownItem(((CNewsGroup)(x)).ID + " " + ((CNewsGroup)(x)).DisplayName(), ((CNewsGroup)(x)).ID));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CNewsGroup>)(list)).Select((Func<CNewsGroup, ValueDropdownItem>)(func));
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

		public CNewsGroup GetOrDefault(int key)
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

		public CNewsGroup Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CNewsGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CNewsGroup)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CNewsGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CNewsGroup)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
