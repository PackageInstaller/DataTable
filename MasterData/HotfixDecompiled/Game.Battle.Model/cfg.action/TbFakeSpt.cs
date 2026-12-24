namespace cfg.action
{
	public class TbFakeSpt : TableBase<CFakeSpt>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFakeSpt, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFakeSpt x)
			{
				return new ValueDropdownItem(((CFakeSpt)(x)).Id + " " + ((CFakeSpt)(x)).DisplayName(), ((CFakeSpt)(x)).Id);
			}
		}

		private readonly Dictionary<int, CFakeSpt> _dataMap;

		private readonly List<CFakeSpt> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CFakeSpt> DataMap => _dataMap;

		public List<CFakeSpt> DataList => _dataList;

		public CFakeSpt this[int key] => _dataMap[key];

		public TbFakeSpt(ByteBuf _buf)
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
				case 1:
				{
					CFakeSpt cFakeSpt = CFakeSpt.DeserializeCFakeSpt((ByteBuf)(_buf));
					_dataList.Add(cFakeSpt);
					_dataMap.Add(((CFakeSpt)(cFakeSpt)).Id, cFakeSpt);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CFakeSpt>();
					_dataList = new List<CFakeSpt>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CFakeSpt cFakeSpt = default;
			int num2 = default;
						goto __obf_state_1899_default;
			__obf_state_1899_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cFakeSpt = CFakeSpt.DeserializeCFakeSpt((ByteBuf)(_buf));
				if (!((TableBase<CFakeSpt>)(this)).AddItem((CFakeSpt)(cFakeSpt)))
				{
					goto __obf_state_1899_4;
				}
				goto IL_0098;
			__obf_state_1899_1:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ae;
			__obf_state_1899_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CFakeSpt)(_dataMap[((CFakeSpt)(cFakeSpt)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0098;
			__obf_state_1899_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00ae;
			__obf_state_1899_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1899_0;
					}
					return;
				}
			IL_0098:
				goto __obf_state_1899_1;
			IL_00ae:
				goto __obf_state_1899_2;


		}

		public override bool AddItem(CFakeSpt item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CFakeSpt)(item)).Id, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CFakeSpt item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CFakeSpt)(item)).Id);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CFakeSpt, ValueDropdownItem> func = default;
			List<CFakeSpt> list = default;
			while (true)
			{
				List<CFakeSpt> list2;
				Func<CFakeSpt, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CFakeSpt x) => new ValueDropdownItem(((CFakeSpt)(x)).Id + " " + ((CFakeSpt)(x)).DisplayName(), ((CFakeSpt)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CFakeSpt>)(list)).Select((Func<CFakeSpt, ValueDropdownItem>)(func));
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

		public CFakeSpt GetOrDefault(int key)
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

		public CFakeSpt Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFakeSpt>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFakeSpt)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFakeSpt>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFakeSpt)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
