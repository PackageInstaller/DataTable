namespace cfg.StoryConst
{
	public class TbTransitionCloseUI : TableBase<CTransitionCloseUI>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTransitionCloseUI, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTransitionCloseUI x)
			{
				return new ValueDropdownItem(((CTransitionCloseUI)(x)).UIName + " " + ((CTransitionCloseUI)(x)).DisplayName(), ((CTransitionCloseUI)(x)).UIName);
			}
		}

		private readonly Dictionary<string, CTransitionCloseUI> _dataMap;

		private readonly List<CTransitionCloseUI> _dataList;

		public override string NameSpace => "StoryConst";

		public Dictionary<string, CTransitionCloseUI> DataMap => _dataMap;

		public List<CTransitionCloseUI> DataList => _dataList;

		public CTransitionCloseUI this[string key] => _dataMap[key];

		public TbTransitionCloseUI(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1529_default;
			__obf_state_1529_0:
				if (num2 > 0)
				{
					goto __obf_state_1529_2;
				}
				return;
			__obf_state_1529_default:
				base..ctor();
				_dataMap = new Dictionary<string, CTransitionCloseUI>();
				_dataList = new List<CTransitionCloseUI>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1529_2:
				{
					CTransitionCloseUI cTransitionCloseUI = CTransitionCloseUI.DeserializeCTransitionCloseUI((ByteBuf)(_buf));
					_dataList.Add(cTransitionCloseUI);
					_dataMap.Add(((CTransitionCloseUI)(cTransitionCloseUI)).UIName, cTransitionCloseUI);
					num2 -= 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1529_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CTransitionCloseUI cTransitionCloseUI = default;
						goto __obf_state_1530_default;
			__obf_state_1530_1:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_002a;
			__obf_state_1530_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1530_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cTransitionCloseUI = CTransitionCloseUI.DeserializeCTransitionCloseUI((ByteBuf)(_buf));
				if (!((TableBase<CTransitionCloseUI>)(this)).AddItem((CTransitionCloseUI)(cTransitionCloseUI)))
				{
					goto __obf_state_1530_2;
				}
				goto IL_0032;
			__obf_state_1530_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CTransitionCloseUI)(_dataMap[((CTransitionCloseUI)(cTransitionCloseUI)).UIName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0032;
			__obf_state_1530_4:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1530_3;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1530_4;
			IL_0032:
				goto __obf_state_1530_1;


		}

		public override bool AddItem(CTransitionCloseUI item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CTransitionCloseUI)(item)).UIName, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTransitionCloseUI item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CTransitionCloseUI)(item)).UIName);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CTransitionCloseUI, ValueDropdownItem> func = default;
			List<CTransitionCloseUI> list = default;
			while (true)
			{
				List<CTransitionCloseUI> list2;
				Func<CTransitionCloseUI, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CTransitionCloseUI x) => new ValueDropdownItem(((CTransitionCloseUI)(x)).UIName + " " + ((CTransitionCloseUI)(x)).DisplayName(), ((CTransitionCloseUI)(x)).UIName));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CTransitionCloseUI>)(list)).Select((Func<CTransitionCloseUI, ValueDropdownItem>)(func));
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

		public CTransitionCloseUI GetOrDefault(string key)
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

		public CTransitionCloseUI Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTransitionCloseUI>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTransitionCloseUI)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTransitionCloseUI>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTransitionCloseUI)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
