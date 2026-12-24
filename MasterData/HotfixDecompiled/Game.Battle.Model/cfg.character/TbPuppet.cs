namespace cfg.character
{
	public class TbPuppet : TableBase<CPuppet>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPuppet, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPuppet x)
			{
				return new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.character.CPuppet)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id);
			}
		}

		private readonly Dictionary<int, CPuppet> _dataMap;

		private readonly List<CPuppet> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CPuppet> DataMap => _dataMap;

		public List<CPuppet> DataList => _dataList;

		public CPuppet this[int key] => _dataMap[key];

		public TbPuppet(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1919_default;
			__obf_state_1919_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPuppet>();
				_dataList = new List<CPuppet>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1919_0:
				{
					CPuppet cPuppet = cfg.character.CPuppet.DeserializeCPuppet((ByteBuf)(_buf));
					_dataList.Add(cPuppet);
					_dataMap.Add(((cfg.unit.CUnit)(cPuppet)).Id, cPuppet);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1919_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1919_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1919_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CPuppet cPuppet = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 > 0)
					{
						num = 1;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_004b;
				case 3:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_004b;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.character.CPuppet)(_dataMap[((cfg.unit.CUnit)(cPuppet)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cPuppet = cfg.character.CPuppet.DeserializeCPuppet((ByteBuf)(_buf));
						if (!((TableBase<cfg.character.CPuppet>)(this)).AddItem((cfg.character.CPuppet)(cPuppet)))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_004b:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CPuppet item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.unit.CUnit)(item)).Id, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPuppet item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((cfg.unit.CUnit)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CPuppet, ValueDropdownItem> func = default;
			List<CPuppet> list = default;
			while (true)
			{
				List<CPuppet> list2;
				Func<CPuppet, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPuppet x) => new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.character.CPuppet)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.character.CPuppet>)(list)).Select((Func<cfg.character.CPuppet, ValueDropdownItem>)(func));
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

		public CPuppet GetOrDefault(int key)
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

		public CPuppet Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPuppet>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPuppet>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
