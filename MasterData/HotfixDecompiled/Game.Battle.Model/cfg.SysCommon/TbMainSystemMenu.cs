namespace cfg.SysCommon
{
	public class TbMainSystemMenu : TableBase<CMainSystemMenu>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMainSystemMenu, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMainSystemMenu x)
			{
				return new ValueDropdownItem(((CMainSystemMenu)(x)).Type.ToString() + " " + ((CMainSystemMenu)(x)).DisplayName(), ((CMainSystemMenu)(x)).Type);
			}
		}

		private readonly Dictionary<ESystemType, CMainSystemMenu> _dataMap;

		private readonly List<CMainSystemMenu> _dataList;

		public override string NameSpace => "SysCommon";

		public Dictionary<ESystemType, CMainSystemMenu> DataMap => _dataMap;

		public List<CMainSystemMenu> DataList => _dataList;

		public CMainSystemMenu this[ESystemType key] => _dataMap[key];

		public TbMainSystemMenu(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1513_default;
			__obf_state_1513_0:
				{
					CMainSystemMenu cMainSystemMenu = CMainSystemMenu.DeserializeCMainSystemMenu((ByteBuf)(_buf));
					_dataList.Add(cMainSystemMenu);
					_dataMap.Add(((CMainSystemMenu)(cMainSystemMenu)).Type, cMainSystemMenu);
					num2 -= 1;
					goto IL_0093;
				}
			__obf_state_1513_default:
				base..ctor();
				_dataMap = new Dictionary<ESystemType, CMainSystemMenu>();
				_dataList = new List<CMainSystemMenu>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0093;
			__obf_state_1513_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1513_0;
					}
					return;
				}
			IL_0093:
				goto __obf_state_1513_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CMainSystemMenu cMainSystemMenu = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					break;
				case 0:
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CMainSystemMenu)(_dataMap[((CMainSystemMenu)(cMainSystemMenu)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00ce;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cMainSystemMenu = CMainSystemMenu.DeserializeCMainSystemMenu((ByteBuf)(_buf));
					if (!((TableBase<CMainSystemMenu>)(this)).AddItem((CMainSystemMenu)(cMainSystemMenu)))
					{
						num = 4;
						continue;
					}
					goto IL_00ce;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00ce:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CMainSystemMenu item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CMainSystemMenu)(item)).Type, item) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CMainSystemMenu item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CMainSystemMenu)(item)).Type);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CMainSystemMenu> list = default;
			Func<CMainSystemMenu, ValueDropdownItem> func = default;
			while (true)
			{
				List<CMainSystemMenu> list2;
				Func<CMainSystemMenu, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CMainSystemMenu x) => new ValueDropdownItem(((CMainSystemMenu)(x)).Type.ToString() + " " + ((CMainSystemMenu)(x)).DisplayName(), ((CMainSystemMenu)(x)).Type));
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
						return ((IEnumerable<CMainSystemMenu>)(list)).Select((Func<CMainSystemMenu, ValueDropdownItem>)(func));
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

		public CMainSystemMenu GetOrDefault(ESystemType key)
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

		public CMainSystemMenu Get(ESystemType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMainSystemMenu>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMainSystemMenu)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMainSystemMenu>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CMainSystemMenu)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
