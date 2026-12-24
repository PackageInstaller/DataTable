namespace cfg.Cultivation
{
	public class TbWeather : TableBase<CWeather>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CWeather, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CWeather x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CWeather)(x)).ID + " " + ((cfg.Cultivation.CWeather)(x)).DisplayName(), ((cfg.Cultivation.CWeather)(x)).ID);
			}
		}

		private readonly Dictionary<int, CWeather> _dataMap;

		private readonly List<CWeather> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CWeather> DataMap => _dataMap;

		public List<CWeather> DataList => _dataList;

		public CWeather this[int key] => _dataMap[key];

		public TbWeather(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CWeather cWeather = cfg.Cultivation.CWeather.DeserializeCWeather((ByteBuf)(_buf));
					_dataList.Add(cWeather);
					_dataMap.Add(((cfg.Cultivation.CWeather)(cWeather)).ID, cWeather);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CWeather>();
					_dataList = new List<CWeather>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CWeather cWeather = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cWeather = cfg.Cultivation.CWeather.DeserializeCWeather((ByteBuf)(_buf));
					if (!((TableBase<cfg.Cultivation.CWeather>)(this)).AddItem((cfg.Cultivation.CWeather)(cWeather)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Cultivation.CWeather)(_dataMap[((cfg.Cultivation.CWeather)(cWeather)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num2 -= 1;
					goto IL_008f;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_008f;
					}
					IL_008f:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CWeather item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CWeather)(item)).ID, item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CWeather item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataMap.Remove(((cfg.Cultivation.CWeather)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CWeather, ValueDropdownItem> func = default;
			List<CWeather> list = default;
			while (true)
			{
				List<CWeather> list2;
				Func<CWeather, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CWeather x) => new ValueDropdownItem(((cfg.Cultivation.CWeather)(x)).ID + " " + ((cfg.Cultivation.CWeather)(x)).DisplayName(), ((cfg.Cultivation.CWeather)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CWeather>)(list)).Select((Func<cfg.Cultivation.CWeather, ValueDropdownItem>)(func));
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

		public CWeather GetOrDefault(int key)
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

		public CWeather Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CWeather>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CWeather)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CWeather>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CWeather)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
