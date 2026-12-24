namespace cfg.item
{
	public class TbItemConf : TableBase<CItemConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CItemConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CItemConf x)
			{
				return new ValueDropdownItem(((cfg.item.CItemConf)(x)).Id + " " + ((cfg.item.CItemConf)(x)).DisplayName(), ((cfg.item.CItemConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CItemConf> _dataMap;

		private readonly List<CItemConf> _dataList;

		public override string NameSpace => "item";

		public Dictionary<int, CItemConf> DataMap => _dataMap;

		public List<CItemConf> DataList => _dataList;

		public CItemConf this[int key] => _dataMap[key];

		public TbItemConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1827_default;
			__obf_state_1827_2:
				{
					CItemConf cItemConf = cfg.item.CItemConf.DeserializeCItemConf((ByteBuf)(_buf));
					_dataList.Add(cItemConf);
					_dataMap.Add(((cfg.item.CItemConf)(cItemConf)).Id, cItemConf);
					num2 -= 1;
					goto IL_0083;
				}
			__obf_state_1827_default:
				base..ctor();
				_dataMap = new Dictionary<int, CItemConf>();
				_dataList = new List<CItemConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0083;
			__obf_state_1827_1:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1827_2;
				}
			IL_0083:
				goto __obf_state_1827_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CItemConf cItemConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_008b;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.item.CItemConf)(_dataMap[((cfg.item.CItemConf)(cItemConf)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cItemConf = cfg.item.CItemConf.DeserializeCItemConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.item.CItemConf>)(this)).AddItem((cfg.item.CItemConf)(cItemConf)))
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 -= 1;
						goto IL_008b;
					}
					IL_008b:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CItemConf item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.item.CItemConf)(item)).Id, item) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CItemConf item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.item.CItemConf)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CItemConf> list = default;
			Func<CItemConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CItemConf> list2;
				Func<CItemConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CItemConf x) => new ValueDropdownItem(((cfg.item.CItemConf)(x)).Id + " " + ((cfg.item.CItemConf)(x)).DisplayName(), ((cfg.item.CItemConf)(x)).Id));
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
				case 0:
					{
						return ((IEnumerable<cfg.item.CItemConf>)(list)).Select((Func<cfg.item.CItemConf, ValueDropdownItem>)(func));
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

		public CItemConf GetOrDefault(int key)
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

		public CItemConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CItemConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.item.CItemConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CItemConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.item.CItemConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
