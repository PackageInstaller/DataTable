namespace cfg.Profile
{
	public class TbPCCpuDevices : TableBase<PCCpuDevices>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PCCpuDevices, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PCCpuDevices x)
			{
				return new ValueDropdownItem(((PCCpuDevices)(x)).Id + " " + ((PCCpuDevices)(x)).DisplayName(), ((PCCpuDevices)(x)).Id);
			}
		}

		private readonly Dictionary<int, PCCpuDevices> _dataMap;

		private readonly List<PCCpuDevices> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, PCCpuDevices> DataMap => _dataMap;

		public List<PCCpuDevices> DataList => _dataList;

		public PCCpuDevices this[int key] => _dataMap[key];

		public TbPCCpuDevices(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1570_default;
			__obf_state_1570_default:
				base..ctor();
				_dataMap = new Dictionary<int, PCCpuDevices>();
				_dataList = new List<PCCpuDevices>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1570_0:
				{
					PCCpuDevices pCCpuDevices = PCCpuDevices.DeserializePCCpuDevices((ByteBuf)(_buf));
					_dataList.Add(pCCpuDevices);
					_dataMap.Add(((PCCpuDevices)(pCCpuDevices)).Id, pCCpuDevices);
					num2 -= 1;
					goto IL_004c;
				}
			__obf_state_1570_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1570_0;
					}
					return;
				}
			IL_004c:
				goto __obf_state_1570_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			PCCpuDevices pCCpuDevices = default;
						goto __obf_state_1571_default;
			__obf_state_1571_3:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00d1;
			__obf_state_1571_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((PCCpuDevices)(_dataMap[((PCCpuDevices)(pCCpuDevices)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a8;
			__obf_state_1571_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				pCCpuDevices = PCCpuDevices.DeserializePCCpuDevices((ByteBuf)(_buf));
				if (!((TableBase<PCCpuDevices>)(this)).AddItem((PCCpuDevices)(pCCpuDevices)))
				{
					goto __obf_state_1571_2;
				}
				goto IL_00a8;
			__obf_state_1571_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00d1;
			__obf_state_1571_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1571_1;
				}
			IL_00d1:
				goto __obf_state_1571_0;
			IL_00a8:
				goto __obf_state_1571_3;


		}

		public override bool AddItem(PCCpuDevices item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((PCCpuDevices)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PCCpuDevices item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((PCCpuDevices)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<PCCpuDevices> list = default;
			Func<PCCpuDevices, ValueDropdownItem> func = default;
			while (true)
			{
				List<PCCpuDevices> list2;
				Func<PCCpuDevices, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (PCCpuDevices x) => new ValueDropdownItem(((PCCpuDevices)(x)).Id + " " + ((PCCpuDevices)(x)).DisplayName(), ((PCCpuDevices)(x)).Id));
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
				case 0:
					{
						return ((IEnumerable<PCCpuDevices>)(list)).Select((Func<PCCpuDevices, ValueDropdownItem>)(func));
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

		public PCCpuDevices GetOrDefault(int key)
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

		public PCCpuDevices Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PCCpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuDevices)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PCCpuDevices>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuDevices)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
