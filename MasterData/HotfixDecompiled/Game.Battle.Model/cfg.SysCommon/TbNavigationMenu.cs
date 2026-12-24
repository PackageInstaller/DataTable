namespace cfg.SysCommon
{
	public class TbNavigationMenu : TableBase<CNavigationMenu>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CNavigationMenu, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CNavigationMenu x)
			{
				return new ValueDropdownItem(((cfg.SysCommon.CNavigationMenu)(x)).Type.ToString() + " " + ((cfg.SysCommon.CNavigationMenu)(x)).DisplayName(), ((cfg.SysCommon.CNavigationMenu)(x)).Type);
			}
		}

		private readonly Dictionary<ESystemType, CNavigationMenu> _dataMap;

		private readonly List<CNavigationMenu> _dataList;

		public override string NameSpace => "SysCommon";

		public Dictionary<ESystemType, CNavigationMenu> DataMap => _dataMap;

		public List<CNavigationMenu> DataList => _dataList;

		public CNavigationMenu this[ESystemType key] => _dataMap[key];

		public TbNavigationMenu(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1514_default;
			__obf_state_1514_2:
				{
					CNavigationMenu cNavigationMenu = cfg.SysCommon.CNavigationMenu.DeserializeCNavigationMenu((ByteBuf)(_buf));
					_dataList.Add(cNavigationMenu);
					_dataMap.Add(((cfg.SysCommon.CNavigationMenu)(cNavigationMenu)).Type, cNavigationMenu);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1514_0:
				if (num2 > 0)
				{
					goto __obf_state_1514_2;
				}
				return;
			__obf_state_1514_default:
				{
					base..ctor();
					_dataMap = new Dictionary<ESystemType, CNavigationMenu>();
					_dataList = new List<CNavigationMenu>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1514_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CNavigationMenu cNavigationMenu = default;
						goto __obf_state_1515_default;
			__obf_state_1515_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00da;
			__obf_state_1515_3:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1515_4;
			__obf_state_1515_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.SysCommon.CNavigationMenu)(_dataMap[((cfg.SysCommon.CNavigationMenu)(cNavigationMenu)).Type])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b6;
			__obf_state_1515_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cNavigationMenu = cfg.SysCommon.CNavigationMenu.DeserializeCNavigationMenu((ByteBuf)(_buf));
				if (!((TableBase<cfg.SysCommon.CNavigationMenu>)(this)).AddItem((cfg.SysCommon.CNavigationMenu)(cNavigationMenu)))
				{
					goto __obf_state_1515_0;
				}
				goto IL_00b6;
			__obf_state_1515_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00da;
				}
			IL_00b6:
				goto __obf_state_1515_1;
			IL_00da:
				goto __obf_state_1515_3;


		}

		public override bool AddItem(CNavigationMenu item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.SysCommon.CNavigationMenu)(item)).Type, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CNavigationMenu item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.SysCommon.CNavigationMenu)(item)).Type);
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
			int num = 2;
			List<CNavigationMenu> list = default;
			Func<CNavigationMenu, ValueDropdownItem> func = default;
			while (true)
			{
				List<CNavigationMenu> list2;
				Func<CNavigationMenu, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CNavigationMenu x) => new ValueDropdownItem(((cfg.SysCommon.CNavigationMenu)(x)).Type.ToString() + " " + ((cfg.SysCommon.CNavigationMenu)(x)).DisplayName(), ((cfg.SysCommon.CNavigationMenu)(x)).Type));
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
						return ((IEnumerable<cfg.SysCommon.CNavigationMenu>)(list)).Select((Func<cfg.SysCommon.CNavigationMenu, ValueDropdownItem>)(func));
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

		public CNavigationMenu GetOrDefault(ESystemType key)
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

		public CNavigationMenu Get(ESystemType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CNavigationMenu>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SysCommon.CNavigationMenu)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CNavigationMenu>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SysCommon.CNavigationMenu)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
