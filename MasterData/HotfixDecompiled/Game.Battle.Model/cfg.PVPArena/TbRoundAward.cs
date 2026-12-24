namespace cfg.PVPArena
{
	public class TbRoundAward : TableBase<CRoundAward>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRoundAward, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRoundAward x)
			{
				return new ValueDropdownItem(((cfg.PVPArena.CRoundAward)(x)).WinRound + " " + ((cfg.PVPArena.CRoundAward)(x)).DisplayName(), ((cfg.PVPArena.CRoundAward)(x)).WinRound);
			}
		}

		private readonly Dictionary<int, CRoundAward> _dataMap;

		private readonly List<CRoundAward> _dataList;

		public override string NameSpace => "PVPArena";

		public Dictionary<int, CRoundAward> DataMap => _dataMap;

		public List<CRoundAward> DataList => _dataList;

		public CRoundAward this[int key] => _dataMap[key];

		public TbRoundAward(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1561_default;
			__obf_state_1561_default:
				base..ctor();
				_dataMap = new Dictionary<int, CRoundAward>();
				_dataList = new List<CRoundAward>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1561_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1561_2;
				}
				return;
			__obf_state_1561_2:
				{
					CRoundAward cRoundAward = cfg.PVPArena.CRoundAward.DeserializeCRoundAward((ByteBuf)(_buf));
					_dataList.Add(cRoundAward);
					_dataMap.Add(((cfg.PVPArena.CRoundAward)(cRoundAward)).WinRound, cRoundAward);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1561_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CRoundAward cRoundAward = default;
						goto __obf_state_1562_default;
			__obf_state_1562_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1562_0:
				num2 -= 1;
				goto IL_0038;
			__obf_state_1562_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cRoundAward = cfg.PVPArena.CRoundAward.DeserializeCRoundAward((ByteBuf)(_buf));
				if (!((TableBase<cfg.PVPArena.CRoundAward>)(this)).AddItem((cfg.PVPArena.CRoundAward)(cRoundAward)))
				{
					goto __obf_state_1562_3;
				}
				goto IL_0022;
			__obf_state_1562_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.PVPArena.CRoundAward)(_dataMap[((cfg.PVPArena.CRoundAward)(cRoundAward)).WinRound])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1562_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1562_4;
					}
					return;
				}
			IL_0038:
				goto __obf_state_1562_2;
			IL_0022:
				goto __obf_state_1562_0;


		}

		public override bool AddItem(CRoundAward item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.PVPArena.CRoundAward)(item)).WinRound, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CRoundAward item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((cfg.PVPArena.CRoundAward)(item)).WinRound);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CRoundAward> list = default;
			Func<CRoundAward, ValueDropdownItem> func = default;
			while (true)
			{
				List<CRoundAward> list2;
				Func<CRoundAward, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CRoundAward x) => new ValueDropdownItem(((cfg.PVPArena.CRoundAward)(x)).WinRound + " " + ((cfg.PVPArena.CRoundAward)(x)).DisplayName(), ((cfg.PVPArena.CRoundAward)(x)).WinRound));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<cfg.PVPArena.CRoundAward>)(list)).Select((Func<cfg.PVPArena.CRoundAward, ValueDropdownItem>)(func));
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

		public CRoundAward GetOrDefault(int key)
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

		public CRoundAward Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRoundAward>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CRoundAward)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRoundAward>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PVPArena.CRoundAward)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
