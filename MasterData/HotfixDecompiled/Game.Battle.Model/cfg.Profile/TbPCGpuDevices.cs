namespace cfg.Profile
{
	public class TbPCGpuDevices : TableBase<PCGpuDevices>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PCGpuDevices, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PCGpuDevices x)
			{
				return new ValueDropdownItem(((PCGpuDevices)(x)).Id + " " + ((PCGpuDevices)(x)).DisplayName(), ((PCGpuDevices)(x)).Id);
			}
		}

		private readonly Dictionary<int, PCGpuDevices> _dataMap;

		private readonly List<PCGpuDevices> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, PCGpuDevices> DataMap => _dataMap;

		public List<PCGpuDevices> DataList => _dataList;

		public PCGpuDevices this[int key] => _dataMap[key];

		public TbPCGpuDevices(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1573_default;
			__obf_state_1573_default:
				base..ctor();
				_dataMap = new Dictionary<int, PCGpuDevices>();
				_dataList = new List<PCGpuDevices>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1573_0:
				{
					PCGpuDevices pCGpuDevices = PCGpuDevices.DeserializePCGpuDevices((ByteBuf)(_buf));
					_dataList.Add(pCGpuDevices);
					_dataMap.Add(((PCGpuDevices)(pCGpuDevices)).Id, pCGpuDevices);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_004c;
				}
			__obf_state_1573_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1573_0;
					}
					return;
				}
			IL_004c:
				goto __obf_state_1573_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			PCGpuDevices pCGpuDevices = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0053;
				case 3:
					num3 -= 1;
					goto IL_0053;
				case 1:
					if (num3 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					pCGpuDevices = PCGpuDevices.DeserializePCGpuDevices((ByteBuf)(_buf));
					if (!((TableBase<PCGpuDevices>)(this)).AddItem((PCGpuDevices)(pCGpuDevices)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((PCGpuDevices)(_dataMap[((PCGpuDevices)(pCGpuDevices)).Id])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0053:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(PCGpuDevices item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((PCGpuDevices)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PCGpuDevices item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((PCGpuDevices)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<PCGpuDevices, ValueDropdownItem> func = default;
			List<PCGpuDevices> list = default;
			while (true)
			{
				List<PCGpuDevices> list2;
				Func<PCGpuDevices, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (PCGpuDevices x) => new ValueDropdownItem(((PCGpuDevices)(x)).Id + " " + ((PCGpuDevices)(x)).DisplayName(), ((PCGpuDevices)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<PCGpuDevices>)(list)).Select((Func<PCGpuDevices, ValueDropdownItem>)(func));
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

		public PCGpuDevices GetOrDefault(int key)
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

		public PCGpuDevices Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PCGpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCGpuDevices)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PCGpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCGpuDevices)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
