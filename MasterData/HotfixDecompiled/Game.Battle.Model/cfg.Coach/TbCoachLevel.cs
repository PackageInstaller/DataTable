namespace cfg.Coach
{
	public class TbCoachLevel : TableBase<CCoachLevel>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCoachLevel, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCoachLevel x)
			{
				return new ValueDropdownItem(((cfg.Coach.CCoachLevel)(x)).Level + " " + ((cfg.Coach.CCoachLevel)(x)).DisplayName(), ((cfg.Coach.CCoachLevel)(x)).Level);
			}
		}

		private readonly Dictionary<int, CCoachLevel> _dataMap;

		private readonly List<CCoachLevel> _dataList;

		public override string NameSpace => "Coach";

		public Dictionary<int, CCoachLevel> DataMap => _dataMap;

		public List<CCoachLevel> DataList => _dataList;

		public CCoachLevel this[int key] => _dataMap[key];

		public TbCoachLevel(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1672_default;
			__obf_state_1672_2:
				{
					CCoachLevel cCoachLevel = cfg.Coach.CCoachLevel.DeserializeCCoachLevel((ByteBuf)(_buf));
					_dataList.Add(cCoachLevel);
					_dataMap.Add(((cfg.Coach.CCoachLevel)(cCoachLevel)).Level, cCoachLevel);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0094;
				}
			__obf_state_1672_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCoachLevel>();
				_dataList = new List<CCoachLevel>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0094;
			__obf_state_1672_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1672_2;
					}
					return;
				}
			IL_0094:
				goto __obf_state_1672_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			CCoachLevel cCoachLevel = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Coach.CCoachLevel)(_dataMap[((cfg.Coach.CCoachLevel)(cCoachLevel)).Level])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCoachLevel = cfg.Coach.CCoachLevel.DeserializeCCoachLevel((ByteBuf)(_buf));
					if (!((TableBase<cfg.Coach.CCoachLevel>)(this)).AddItem((cfg.Coach.CCoachLevel)(cCoachLevel)))
					{
						num = 4;
						continue;
					}
					goto IL_0022;
				case 2:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_0022:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCoachLevel item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Coach.CCoachLevel)(item)).Level, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCoachLevel item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((cfg.Coach.CCoachLevel)(item)).Level);
					return (byte)(1) != 0;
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
			int num = 1;
			Func<CCoachLevel, ValueDropdownItem> func = default;
			List<CCoachLevel> list = default;
			while (true)
			{
				List<CCoachLevel> list2;
				Func<CCoachLevel, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCoachLevel x) => new ValueDropdownItem(((cfg.Coach.CCoachLevel)(x)).Level + " " + ((cfg.Coach.CCoachLevel)(x)).DisplayName(), ((cfg.Coach.CCoachLevel)(x)).Level));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Coach.CCoachLevel>)(list)).Select((Func<cfg.Coach.CCoachLevel, ValueDropdownItem>)(func));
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

		public CCoachLevel GetOrDefault(int key)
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

		public CCoachLevel Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCoachLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Coach.CCoachLevel)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCoachLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Coach.CCoachLevel)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
