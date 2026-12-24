namespace cfg.Profile
{
	public class TbPCCpuHedtRules : TableBase<PCCpuHedtRules>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PCCpuHedtRules, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PCCpuHedtRules x)
			{
				return new ValueDropdownItem(((PCCpuHedtRules)(x)).Id + " " + ((PCCpuHedtRules)(x)).DisplayName(), ((PCCpuHedtRules)(x)).Id);
			}
		}

		private readonly Dictionary<int, PCCpuHedtRules> _dataMap;

		private readonly List<PCCpuHedtRules> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, PCCpuHedtRules> DataMap => _dataMap;

		public List<PCCpuHedtRules> DataList => _dataList;

		public PCCpuHedtRules this[int key] => _dataMap[key];

		public TbPCCpuHedtRules(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, PCCpuHedtRules>();
					_dataList = new List<PCCpuHedtRules>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					PCCpuHedtRules pCCpuHedtRules = PCCpuHedtRules.DeserializePCCpuHedtRules((ByteBuf)(_buf));
					_dataList.Add(pCCpuHedtRules);
					_dataMap.Add(((PCCpuHedtRules)(pCCpuHedtRules)).Id, pCCpuHedtRules);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			PCCpuHedtRules pCCpuHedtRules = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((PCCpuHedtRules)(_dataMap[((PCCpuHedtRules)(pCCpuHedtRules)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0059;
				case 3:
					if (num3 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						pCCpuHedtRules = PCCpuHedtRules.DeserializePCCpuHedtRules((ByteBuf)(_buf));
						if (!((TableBase<PCCpuHedtRules>)(this)).AddItem((PCCpuHedtRules)(pCCpuHedtRules)))
						{
							num = 1;
							continue;
						}
						goto IL_0059;
					}
					IL_0059:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(PCCpuHedtRules item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((PCCpuHedtRules)(item)).Id, item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PCCpuHedtRules item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((PCCpuHedtRules)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<PCCpuHedtRules> list = default;
			Func<PCCpuHedtRules, ValueDropdownItem> func = default;
			while (true)
			{
				List<PCCpuHedtRules> list2;
				Func<PCCpuHedtRules, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (PCCpuHedtRules x) => new ValueDropdownItem(((PCCpuHedtRules)(x)).Id + " " + ((PCCpuHedtRules)(x)).DisplayName(), ((PCCpuHedtRules)(x)).Id));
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
						return ((IEnumerable<PCCpuHedtRules>)(list)).Select((Func<PCCpuHedtRules, ValueDropdownItem>)(func));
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

		public PCCpuHedtRules GetOrDefault(int key)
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

		public PCCpuHedtRules Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PCCpuHedtRules>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuHedtRules)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PCCpuHedtRules>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuHedtRules)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
