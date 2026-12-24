namespace cfg.Board
{
	public class TbCellBuff : TableBase<CCellBuff>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCellBuff, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCellBuff x)
			{
				return new ValueDropdownItem(((cfg.Board.CCellBuff)(x)).CellBuffType.ToString() + " " + ((cfg.Board.CCellBuff)(x)).DisplayName(), ((cfg.Board.CCellBuff)(x)).CellBuffType);
			}
		}

		private readonly Dictionary<ECellBuff, CCellBuff> _dataMap;

		private readonly List<CCellBuff> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<ECellBuff, CCellBuff> DataMap => _dataMap;

		public List<CCellBuff> DataList => _dataList;

		public CCellBuff this[ECellBuff key] => _dataMap[key];

		public TbCellBuff(ByteBuf _buf)
		{
			int num = 1;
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
					num = 0;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<ECellBuff, CCellBuff>();
					_dataList = new List<CCellBuff>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CCellBuff cCellBuff = cfg.Board.CCellBuff.DeserializeCCellBuff((ByteBuf)(_buf));
					_dataList.Add(cCellBuff);
					_dataMap.Add(((cfg.Board.CCellBuff)(cCellBuff)).CellBuffType, cCellBuff);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CCellBuff cCellBuff = default;
			int num3 = default;
						goto __obf_state_1959_default;
			__obf_state_1959_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCellBuff = cfg.Board.CCellBuff.DeserializeCCellBuff((ByteBuf)(_buf));
				if (!((TableBase<cfg.Board.CCellBuff>)(this)).AddItem((cfg.Board.CCellBuff)(cCellBuff)))
				{
					goto __obf_state_1959_0;
				}
				goto IL_0091;
			__obf_state_1959_1:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0073;
			__obf_state_1959_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1959_4;
			__obf_state_1959_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0073;
			__obf_state_1959_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Board.CCellBuff)(_dataMap[((cfg.Board.CCellBuff)(cCellBuff)).CellBuffType])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0091;
				}
			IL_0091:
				goto __obf_state_1959_1;
			IL_0073:
				goto __obf_state_1959_3;


		}

		public override bool AddItem(CCellBuff item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.Board.CCellBuff)(item)).CellBuffType, item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCellBuff item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.Board.CCellBuff)(item)).CellBuffType);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCellBuff, ValueDropdownItem> func = default;
			List<CCellBuff> list = default;
			while (true)
			{
				List<CCellBuff> list2;
				Func<CCellBuff, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCellBuff x) => new ValueDropdownItem(((cfg.Board.CCellBuff)(x)).CellBuffType.ToString() + " " + ((cfg.Board.CCellBuff)(x)).DisplayName(), ((cfg.Board.CCellBuff)(x)).CellBuffType));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Board.CCellBuff>)(list)).Select((Func<cfg.Board.CCellBuff, ValueDropdownItem>)(func));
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

		public CCellBuff GetOrDefault(ECellBuff key)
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

		public CCellBuff Get(ECellBuff key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCellBuff>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CCellBuff)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCellBuff>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CCellBuff)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
