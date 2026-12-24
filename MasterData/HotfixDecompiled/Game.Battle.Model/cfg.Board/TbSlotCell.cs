namespace cfg.Board
{
	public class TbSlotCell : TableBase<CSlotCell>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSlotCell, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSlotCell x)
			{
				return new ValueDropdownItem(((CSlotCell)(x)).Type.ToString() + " " + ((CSlotCell)(x)).DisplayName(), ((CSlotCell)(x)).Type);
			}
		}

		private readonly Dictionary<ESlotType, CSlotCell> _dataMap;

		private readonly List<CSlotCell> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<ESlotType, CSlotCell> DataMap => _dataMap;

		public List<CSlotCell> DataList => _dataList;

		public CSlotCell this[ESlotType key] => _dataMap[key];

		public TbSlotCell(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CSlotCell cSlotCell = CSlotCell.DeserializeCSlotCell((ByteBuf)(_buf));
					_dataList.Add(cSlotCell);
					_dataMap.Add(((CSlotCell)(cSlotCell)).Type, cSlotCell);
					num2 -= 1;
					break;
				}
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<ESlotType, CSlotCell>();
					_dataList = new List<CSlotCell>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CSlotCell cSlotCell = default;
						goto __obf_state_1967_default;
			__obf_state_1967_0:
				if (num2 > 0)
				{
					goto __obf_state_1967_4;
				}
				return;
			__obf_state_1967_2:
				num2 -= 1;
				goto IL_0040;
			__obf_state_1967_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CSlotCell)(_dataMap[((CSlotCell)(cSlotCell)).Type])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0048;
			__obf_state_1967_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSlotCell = CSlotCell.DeserializeCSlotCell((ByteBuf)(_buf));
				if (!((TableBase<CSlotCell>)(this)).AddItem((CSlotCell)(cSlotCell)))
				{
					goto __obf_state_1967_1;
				}
				goto IL_0048;
			__obf_state_1967_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0040;
				}
			IL_0048:
				goto __obf_state_1967_2;
			IL_0040:
				goto __obf_state_1967_0;


		}

		public override bool AddItem(CSlotCell item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMap.TryAdd(((CSlotCell)(item)).Type, item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CSlotCell item)
		{
			int num = ((item == null) ? 3 : 0);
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
					_dataMap.Remove(((CSlotCell)(item)).Type);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSlotCell, ValueDropdownItem> func = default;
			List<CSlotCell> list = default;
			while (true)
			{
				List<CSlotCell> list2;
				Func<CSlotCell, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSlotCell x) => new ValueDropdownItem(((CSlotCell)(x)).Type.ToString() + " " + ((CSlotCell)(x)).DisplayName(), ((CSlotCell)(x)).Type));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CSlotCell>)(list)).Select((Func<CSlotCell, ValueDropdownItem>)(func));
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

		public CSlotCell GetOrDefault(ESlotType key)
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

		public CSlotCell Get(ESlotType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSlotCell>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSlotCell)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSlotCell>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSlotCell)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
