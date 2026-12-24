namespace cfg.MainInterface
{
	public class TbPerformance : TableBase<CPerformance>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPerformance, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPerformance x)
			{
				return new ValueDropdownItem(((CPerformance)(x)).PerformId + " " + ((CPerformance)(x)).DisplayName(), ((CPerformance)(x)).PerformId);
			}
		}

		private readonly Dictionary<int, CPerformance> _dataMap;

		private readonly List<CPerformance> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<int, CPerformance> DataMap => _dataMap;

		public List<CPerformance> DataList => _dataList;

		public CPerformance this[int key] => _dataMap[key];

		public TbPerformance(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1816_default;
			__obf_state_1816_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPerformance>();
				_dataList = new List<CPerformance>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1816_2:
				{
					CPerformance cPerformance = CPerformance.DeserializeCPerformance((ByteBuf)(_buf));
					_dataList.Add(cPerformance);
					_dataMap.Add(((CPerformance)(cPerformance)).PerformId, cPerformance);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1816_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1816_2;
				}
			IL_001a:
				goto __obf_state_1816_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CPerformance cPerformance = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CPerformance)(_dataMap[((CPerformance)(cPerformance)).PerformId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_007f;
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					num3 -= 1;
					break;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cPerformance = CPerformance.DeserializeCPerformance((ByteBuf)(_buf));
						if (!((TableBase<CPerformance>)(this)).AddItem((CPerformance)(cPerformance)))
						{
							num = 3;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CPerformance item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CPerformance)(item)).PerformId, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPerformance item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				case 3:
					_dataMap.Remove(((CPerformance)(item)).PerformId);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CPerformance, ValueDropdownItem> func = default;
			List<CPerformance> list = default;
			while (true)
			{
				List<CPerformance> list2;
				Func<CPerformance, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPerformance x) => new ValueDropdownItem(((CPerformance)(x)).PerformId + " " + ((CPerformance)(x)).DisplayName(), ((CPerformance)(x)).PerformId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CPerformance>)(list)).Select((Func<CPerformance, ValueDropdownItem>)(func));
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

		public CPerformance GetOrDefault(int key)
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

		public CPerformance Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformance)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformance)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
