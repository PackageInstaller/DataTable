namespace cfg.Cultivation
{
	public class TbFestival : TableBase<CFestival>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFestival, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFestival x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CFestival)(x)).ID + " " + ((cfg.Cultivation.CFestival)(x)).DisplayName(), ((cfg.Cultivation.CFestival)(x)).ID);
			}
		}

		private readonly Dictionary<int, CFestival> _dataMap;

		private readonly List<CFestival> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CFestival> DataMap => _dataMap;

		public List<CFestival> DataList => _dataList;

		public CFestival this[int key] => _dataMap[key];

		public TbFestival(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CFestival cFestival = cfg.Cultivation.CFestival.DeserializeCFestival((ByteBuf)(_buf));
					_dataList.Add(cFestival);
					_dataMap.Add(((cfg.Cultivation.CFestival)(cFestival)).ID, cFestival);
					num2 -= 1;
					break;
				}
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CFestival>();
					_dataList = new List<CFestival>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CFestival cFestival = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cFestival = cfg.Cultivation.CFestival.DeserializeCFestival((ByteBuf)(_buf));
					if (!((TableBase<cfg.Cultivation.CFestival>)(this)).AddItem((cfg.Cultivation.CFestival)(cFestival)))
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Cultivation.CFestival)(_dataMap[((cfg.Cultivation.CFestival)(cFestival)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0068;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0068:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CFestival item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CFestival)(item)).ID, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CFestival item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((cfg.Cultivation.CFestival)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CFestival, ValueDropdownItem> func = default;
			List<CFestival> list = default;
			while (true)
			{
				List<CFestival> list2;
				Func<CFestival, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CFestival x) => new ValueDropdownItem(((cfg.Cultivation.CFestival)(x)).ID + " " + ((cfg.Cultivation.CFestival)(x)).DisplayName(), ((cfg.Cultivation.CFestival)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CFestival>)(list)).Select((Func<cfg.Cultivation.CFestival, ValueDropdownItem>)(func));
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

		public CFestival GetOrDefault(int key)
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

		public CFestival Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFestival>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CFestival)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFestival>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CFestival)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
