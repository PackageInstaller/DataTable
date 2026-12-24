namespace cfg.item
{
	public class TbItemTypeName : TableBase<CItemTypeName>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CItemTypeName, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CItemTypeName x)
			{
				return new ValueDropdownItem(((CItemTypeName)(x)).ShowType.ToString() + " " + ((CItemTypeName)(x)).DisplayName(), ((CItemTypeName)(x)).ShowType);
			}
		}

		private readonly Dictionary<EItemShowType, CItemTypeName> _dataMap;

		private readonly List<CItemTypeName> _dataList;

		public override string NameSpace => "item";

		public Dictionary<EItemShowType, CItemTypeName> DataMap => _dataMap;

		public List<CItemTypeName> DataList => _dataList;

		public CItemTypeName this[EItemShowType key] => _dataMap[key];

		public TbItemTypeName(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1829_default;
			__obf_state_1829_2:
				if (num2 > 0)
				{
					goto __obf_state_1829_0;
				}
				return;
			__obf_state_1829_0:
				{
					CItemTypeName cItemTypeName = CItemTypeName.DeserializeCItemTypeName((ByteBuf)(_buf));
					_dataList.Add(cItemTypeName);
					_dataMap.Add(((CItemTypeName)(cItemTypeName)).ShowType, cItemTypeName);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_002a;
				}
			__obf_state_1829_default:
				{
					base..ctor();
					_dataMap = new Dictionary<EItemShowType, CItemTypeName>();
					_dataList = new List<CItemTypeName>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1829_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CItemTypeName cItemTypeName = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 1:
					num3 -= 1;
					goto IL_00ce;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00ce;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CItemTypeName)(_dataMap[((CItemTypeName)(cItemTypeName)).ShowType])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cItemTypeName = CItemTypeName.DeserializeCItemTypeName((ByteBuf)(_buf));
						if (!((TableBase<CItemTypeName>)(this)).AddItem((CItemTypeName)(cItemTypeName)))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00ce:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CItemTypeName item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CItemTypeName)(item)).ShowType, item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CItemTypeName item)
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
					_dataMap.Remove(((CItemTypeName)(item)).ShowType);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CItemTypeName> list = default;
			Func<CItemTypeName, ValueDropdownItem> func = default;
			while (true)
			{
				List<CItemTypeName> list2;
				Func<CItemTypeName, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CItemTypeName x) => new ValueDropdownItem(((CItemTypeName)(x)).ShowType.ToString() + " " + ((CItemTypeName)(x)).DisplayName(), ((CItemTypeName)(x)).ShowType));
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
						return ((IEnumerable<CItemTypeName>)(list)).Select((Func<CItemTypeName, ValueDropdownItem>)(func));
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

		public CItemTypeName GetOrDefault(EItemShowType key)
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

		public CItemTypeName Get(EItemShowType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CItemTypeName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CItemTypeName)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CItemTypeName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CItemTypeName)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
