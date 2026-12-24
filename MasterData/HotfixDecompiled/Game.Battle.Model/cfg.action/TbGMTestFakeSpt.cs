namespace cfg.action
{
	public class TbGMTestFakeSpt : TableBase<CGMTestFakeSpt>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CGMTestFakeSpt, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CGMTestFakeSpt x)
			{
				return new ValueDropdownItem(((CGMTestFakeSpt)(x)).Id + " " + ((CGMTestFakeSpt)(x)).DisplayName(), ((CGMTestFakeSpt)(x)).Id);
			}
		}

		private readonly Dictionary<int, CGMTestFakeSpt> _dataMap;

		private readonly List<CGMTestFakeSpt> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CGMTestFakeSpt> DataMap => _dataMap;

		public List<CGMTestFakeSpt> DataList => _dataList;

		public CGMTestFakeSpt this[int key] => _dataMap[key];

		public TbGMTestFakeSpt(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1901_default;
			__obf_state_1901_default:
				base..ctor();
				_dataMap = new Dictionary<int, CGMTestFakeSpt>();
				_dataList = new List<CGMTestFakeSpt>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1901_1:
				{
					CGMTestFakeSpt cGMTestFakeSpt = CGMTestFakeSpt.DeserializeCGMTestFakeSpt((ByteBuf)(_buf));
					_dataList.Add(cGMTestFakeSpt);
					_dataMap.Add(((CGMTestFakeSpt)(cGMTestFakeSpt)).Id, cGMTestFakeSpt);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1901_2:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1901_1;
				}
			IL_001a:
				goto __obf_state_1901_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CGMTestFakeSpt cGMTestFakeSpt = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cGMTestFakeSpt = CGMTestFakeSpt.DeserializeCGMTestFakeSpt((ByteBuf)(_buf));
					if (!((TableBase<CGMTestFakeSpt>)(this)).AddItem((CGMTestFakeSpt)(cGMTestFakeSpt)))
					{
						num = 1;
						continue;
					}
					goto IL_0083;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CGMTestFakeSpt)(_dataMap[((CGMTestFakeSpt)(cGMTestFakeSpt)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0083;
				case 2:
					{
						num2 -= 1;
						break;
					}
					IL_0083:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CGMTestFakeSpt item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CGMTestFakeSpt)(item)).Id, item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CGMTestFakeSpt item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CGMTestFakeSpt)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CGMTestFakeSpt, ValueDropdownItem> func = default;
			List<CGMTestFakeSpt> list = default;
			while (true)
			{
				List<CGMTestFakeSpt> list2;
				Func<CGMTestFakeSpt, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CGMTestFakeSpt x) => new ValueDropdownItem(((CGMTestFakeSpt)(x)).Id + " " + ((CGMTestFakeSpt)(x)).DisplayName(), ((CGMTestFakeSpt)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CGMTestFakeSpt>)(list)).Select((Func<CGMTestFakeSpt, ValueDropdownItem>)(func));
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

		public CGMTestFakeSpt GetOrDefault(int key)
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

		public CGMTestFakeSpt Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CGMTestFakeSpt>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CGMTestFakeSpt)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CGMTestFakeSpt>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CGMTestFakeSpt)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
