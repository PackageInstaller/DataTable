namespace cfg.item
{
	public class TbItemFuncConf : TableBase<CItemFuncConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CItemFuncConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CItemFuncConf x)
			{
				return new ValueDropdownItem(((cfg.item.CItemFuncConf)(x)).Id + " " + ((cfg.item.CItemFuncConf)(x)).DisplayName(), ((cfg.item.CItemFuncConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CItemFuncConf> _dataMap;

		private readonly List<CItemFuncConf> _dataList;

		public override string NameSpace => "item";

		public Dictionary<int, CItemFuncConf> DataMap => _dataMap;

		public List<CItemFuncConf> DataList => _dataList;

		public CItemFuncConf this[int key] => _dataMap[key];

		public TbItemFuncConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CItemFuncConf>();
					_dataList = new List<CItemFuncConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CItemFuncConf cItemFuncConf = cfg.item.CItemFuncConf.DeserializeCItemFuncConf((ByteBuf)(_buf));
					_dataList.Add(cItemFuncConf);
					_dataMap.Add(((cfg.item.CItemFuncConf)(cItemFuncConf)).Id, cItemFuncConf);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CItemFuncConf cItemFuncConf = default;
			int num2 = default;
						goto __obf_state_1828_default;
			__obf_state_1828_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cItemFuncConf = cfg.item.CItemFuncConf.DeserializeCItemFuncConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.item.CItemFuncConf>)(this)).AddItem((cfg.item.CItemFuncConf)(cItemFuncConf)))
				{
					goto __obf_state_1828_1;
				}
				goto IL_004a;
			__obf_state_1828_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0060;
			__obf_state_1828_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.item.CItemFuncConf)(_dataMap[((cfg.item.CItemFuncConf)(cItemFuncConf)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004a;
			__obf_state_1828_2:
				num2 -= 1;
				goto IL_0060;
			__obf_state_1828_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1828_0;
					}
					return;
				}
			IL_004a:
				goto __obf_state_1828_2;
			IL_0060:
				goto __obf_state_1828_4;


		}

		public override bool AddItem(CItemFuncConf item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.item.CItemFuncConf)(item)).Id, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CItemFuncConf item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.item.CItemFuncConf)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CItemFuncConf, ValueDropdownItem> func = default;
			List<CItemFuncConf> list = default;
			while (true)
			{
				List<CItemFuncConf> list2;
				Func<CItemFuncConf, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CItemFuncConf x) => new ValueDropdownItem(((cfg.item.CItemFuncConf)(x)).Id + " " + ((cfg.item.CItemFuncConf)(x)).DisplayName(), ((cfg.item.CItemFuncConf)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.item.CItemFuncConf>)(list)).Select((Func<cfg.item.CItemFuncConf, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CItemFuncConf GetOrDefault(int key)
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

		public CItemFuncConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CItemFuncConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.item.CItemFuncConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CItemFuncConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.item.CItemFuncConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
