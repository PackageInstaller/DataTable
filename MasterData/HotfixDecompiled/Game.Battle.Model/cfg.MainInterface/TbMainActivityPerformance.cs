namespace cfg.MainInterface
{
	public class TbMainActivityPerformance : TableBase<CMainActivityPerformance>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMainActivityPerformance, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMainActivityPerformance x)
			{
				return new ValueDropdownItem(((cfg.MainInterface.CMainActivityPerformance)(x)).ID + " " + ((cfg.MainInterface.CMainActivityPerformance)(x)).DisplayName(), ((cfg.MainInterface.CMainActivityPerformance)(x)).ID);
			}
		}

		private readonly Dictionary<int, CMainActivityPerformance> _dataMap;

		private readonly List<CMainActivityPerformance> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<int, CMainActivityPerformance> DataMap => _dataMap;

		public List<CMainActivityPerformance> DataList => _dataList;

		public CMainActivityPerformance this[int key] => _dataMap[key];

		public TbMainActivityPerformance(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CMainActivityPerformance>();
					_dataList = new List<CMainActivityPerformance>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CMainActivityPerformance cMainActivityPerformance = cfg.MainInterface.CMainActivityPerformance.DeserializeCMainActivityPerformance((ByteBuf)(_buf));
					_dataList.Add(cMainActivityPerformance);
					_dataMap.Add(((cfg.MainInterface.CMainActivityPerformance)(cMainActivityPerformance)).ID, cMainActivityPerformance);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			CMainActivityPerformance cMainActivityPerformance = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cMainActivityPerformance = cfg.MainInterface.CMainActivityPerformance.DeserializeCMainActivityPerformance((ByteBuf)(_buf));
					if (!((TableBase<cfg.MainInterface.CMainActivityPerformance>)(this)).AddItem((cfg.MainInterface.CMainActivityPerformance)(cMainActivityPerformance)))
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0052;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.MainInterface.CMainActivityPerformance)(_dataMap[((cfg.MainInterface.CMainActivityPerformance)(cMainActivityPerformance)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_0052;
					}
					IL_0052:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CMainActivityPerformance item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (_dataMap.TryAdd(((cfg.MainInterface.CMainActivityPerformance)(item)).ID, item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CMainActivityPerformance item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.MainInterface.CMainActivityPerformance)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CMainActivityPerformance, ValueDropdownItem> func = default;
			List<CMainActivityPerformance> list = default;
			while (true)
			{
				List<CMainActivityPerformance> list2;
				Func<CMainActivityPerformance, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CMainActivityPerformance x) => new ValueDropdownItem(((cfg.MainInterface.CMainActivityPerformance)(x)).ID + " " + ((cfg.MainInterface.CMainActivityPerformance)(x)).DisplayName(), ((cfg.MainInterface.CMainActivityPerformance)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.MainInterface.CMainActivityPerformance>)(list)).Select((Func<cfg.MainInterface.CMainActivityPerformance, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMainActivityPerformance GetOrDefault(int key)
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

		public CMainActivityPerformance Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMainActivityPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MainInterface.CMainActivityPerformance)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMainActivityPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MainInterface.CMainActivityPerformance)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
