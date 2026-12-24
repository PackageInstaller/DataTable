namespace cfg.VtuberChallenge
{
	public class TbEntryAndBuff : TableBase<CEntryAndBuff>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEntryAndBuff, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEntryAndBuff x)
			{
				return new ValueDropdownItem(((cfg.VtuberChallenge.CEntryAndBuff)(x)).ID + " " + ((cfg.VtuberChallenge.CEntryAndBuff)(x)).DisplayName(), ((cfg.VtuberChallenge.CEntryAndBuff)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEntryAndBuff> _dataMap;

		private readonly List<CEntryAndBuff> _dataList;

		public override string NameSpace => "VtuberChallenge";

		public Dictionary<int, CEntryAndBuff> DataMap => _dataMap;

		public List<CEntryAndBuff> DataList => _dataList;

		public CEntryAndBuff this[int key] => _dataMap[key];

		public TbEntryAndBuff(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1485_default;
			__obf_state_1485_2:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1485_0;
				}
				return;
			__obf_state_1485_0:
				{
					CEntryAndBuff cEntryAndBuff = cfg.VtuberChallenge.CEntryAndBuff.DeserializeCEntryAndBuff((ByteBuf)(_buf));
					_dataList.Add(cEntryAndBuff);
					_dataMap.Add(((cfg.VtuberChallenge.CEntryAndBuff)(cEntryAndBuff)).ID, cEntryAndBuff);
					num2 -= 1;
					goto IL_002a;
				}
			__obf_state_1485_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CEntryAndBuff>();
					_dataList = new List<CEntryAndBuff>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1485_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CEntryAndBuff cEntryAndBuff = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEntryAndBuff = cfg.VtuberChallenge.CEntryAndBuff.DeserializeCEntryAndBuff((ByteBuf)(_buf));
					if (!((TableBase<cfg.VtuberChallenge.CEntryAndBuff>)(this)).AddItem((cfg.VtuberChallenge.CEntryAndBuff)(cEntryAndBuff)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.VtuberChallenge.CEntryAndBuff)(_dataMap[((cfg.VtuberChallenge.CEntryAndBuff)(cEntryAndBuff)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0050;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0050;
				case 2:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0050:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CEntryAndBuff item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.VtuberChallenge.CEntryAndBuff)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEntryAndBuff item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.VtuberChallenge.CEntryAndBuff)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEntryAndBuff> list = default;
			Func<CEntryAndBuff, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEntryAndBuff> list2;
				Func<CEntryAndBuff, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEntryAndBuff x) => new ValueDropdownItem(((cfg.VtuberChallenge.CEntryAndBuff)(x)).ID + " " + ((cfg.VtuberChallenge.CEntryAndBuff)(x)).DisplayName(), ((cfg.VtuberChallenge.CEntryAndBuff)(x)).ID));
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
						return ((IEnumerable<cfg.VtuberChallenge.CEntryAndBuff>)(list)).Select((Func<cfg.VtuberChallenge.CEntryAndBuff, ValueDropdownItem>)(func));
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

		public CEntryAndBuff GetOrDefault(int key)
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

		public CEntryAndBuff Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEntryAndBuff>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.VtuberChallenge.CEntryAndBuff)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEntryAndBuff>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.VtuberChallenge.CEntryAndBuff)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
