namespace cfg.StoryConst
{
	public class TbTransitionUI : TableBase<CTransitionUI>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTransitionUI, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTransitionUI x)
			{
				return new ValueDropdownItem(((CTransitionUI)(x)).UIName + " " + ((CTransitionUI)(x)).DisplayName(), ((CTransitionUI)(x)).UIName);
			}
		}

		private readonly Dictionary<string, CTransitionUI> _dataMap;

		private readonly List<CTransitionUI> _dataList;

		public override string NameSpace => "StoryConst";

		public Dictionary<string, CTransitionUI> DataMap => _dataMap;

		public List<CTransitionUI> DataList => _dataList;

		public CTransitionUI this[string key] => _dataMap[key];

		public TbTransitionUI(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1531_default;
			__obf_state_1531_default:
				base..ctor();
				_dataMap = new Dictionary<string, CTransitionUI>();
				_dataList = new List<CTransitionUI>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1531_2:
				if (num2 > 0)
				{
					goto __obf_state_1531_0;
				}
				return;
			__obf_state_1531_0:
				{
					CTransitionUI cTransitionUI = CTransitionUI.DeserializeCTransitionUI((ByteBuf)(_buf));
					_dataList.Add(cTransitionUI);
					_dataMap.Add(((CTransitionUI)(cTransitionUI)).UIName, cTransitionUI);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1531_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CTransitionUI cTransitionUI = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= 1;
					goto IL_0032;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0032;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CTransitionUI)(_dataMap[((CTransitionUI)(cTransitionUI)).UIName])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTransitionUI = CTransitionUI.DeserializeCTransitionUI((ByteBuf)(_buf));
					if (!((TableBase<CTransitionUI>)(this)).AddItem((CTransitionUI)(cTransitionUI)))
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0032:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CTransitionUI item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CTransitionUI)(item)).UIName, item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CTransitionUI item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CTransitionUI)(item)).UIName);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CTransitionUI> list = default;
			Func<CTransitionUI, ValueDropdownItem> func = default;
			while (true)
			{
				List<CTransitionUI> list2;
				Func<CTransitionUI, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CTransitionUI x) => new ValueDropdownItem(((CTransitionUI)(x)).UIName + " " + ((CTransitionUI)(x)).DisplayName(), ((CTransitionUI)(x)).UIName));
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
				case 2:
					{
						return ((IEnumerable<CTransitionUI>)(list)).Select((Func<CTransitionUI, ValueDropdownItem>)(func));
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

		public CTransitionUI GetOrDefault(string key)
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

		public CTransitionUI Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTransitionUI>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTransitionUI)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTransitionUI>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTransitionUI)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
