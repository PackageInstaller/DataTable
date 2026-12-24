namespace cfg.Profile
{
	public class TbPCCpuGenerationRules : TableBase<PCCpuGenerationRules>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PCCpuGenerationRules, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PCCpuGenerationRules x)
			{
				return new ValueDropdownItem(((PCCpuGenerationRules)(x)).Id + " " + ((PCCpuGenerationRules)(x)).DisplayName(), ((PCCpuGenerationRules)(x)).Id);
			}
		}

		private readonly Dictionary<int, PCCpuGenerationRules> _dataMap;

		private readonly List<PCCpuGenerationRules> _dataList;

		public override string NameSpace => "Profile";

		public Dictionary<int, PCCpuGenerationRules> DataMap => _dataMap;

		public List<PCCpuGenerationRules> DataList => _dataList;

		public PCCpuGenerationRules this[int key] => _dataMap[key];

		public TbPCCpuGenerationRules(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1572_default;
			__obf_state_1572_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1572_0;
			__obf_state_1572_default:
				base..ctor();
				_dataMap = new Dictionary<int, PCCpuGenerationRules>();
				_dataList = new List<PCCpuGenerationRules>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1572_0:
				{
					PCCpuGenerationRules pCCpuGenerationRules = PCCpuGenerationRules.DeserializePCCpuGenerationRules((ByteBuf)(_buf));
					_dataList.Add(pCCpuGenerationRules);
					_dataMap.Add(((PCCpuGenerationRules)(pCCpuGenerationRules)).Id, pCCpuGenerationRules);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1572_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			PCCpuGenerationRules pCCpuGenerationRules = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((PCCpuGenerationRules)(_dataMap[((PCCpuGenerationRules)(pCCpuGenerationRules)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0064;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					pCCpuGenerationRules = PCCpuGenerationRules.DeserializePCCpuGenerationRules((ByteBuf)(_buf));
					if (!((TableBase<PCCpuGenerationRules>)(this)).AddItem((PCCpuGenerationRules)(pCCpuGenerationRules)))
					{
						num = 0;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0064;
				case 4:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_0064:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(PCCpuGenerationRules item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((PCCpuGenerationRules)(item)).Id, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(PCCpuGenerationRules item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((PCCpuGenerationRules)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<PCCpuGenerationRules, ValueDropdownItem> func = default;
			List<PCCpuGenerationRules> list = default;
			while (true)
			{
				List<PCCpuGenerationRules> list2;
				Func<PCCpuGenerationRules, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (PCCpuGenerationRules x) => new ValueDropdownItem(((PCCpuGenerationRules)(x)).Id + " " + ((PCCpuGenerationRules)(x)).DisplayName(), ((PCCpuGenerationRules)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<PCCpuGenerationRules>)(list)).Select((Func<PCCpuGenerationRules, ValueDropdownItem>)(func));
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

		public PCCpuGenerationRules GetOrDefault(int key)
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

		public PCCpuGenerationRules Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PCCpuGenerationRules>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuGenerationRules)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PCCpuGenerationRules>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PCCpuGenerationRules)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
