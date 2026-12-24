namespace cfg.Board
{
	public class TbChess : TableBase<CChess>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChess, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChess x)
			{
				return new ValueDropdownItem(((cfg.Board.CChess)(x)).Id + " " + ((cfg.Board.CChess)(x)).DisplayName(), ((cfg.Board.CChess)(x)).Id);
			}
		}

		private readonly Dictionary<int, CChess> _dataMap;

		private readonly List<CChess> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CChess> DataMap => _dataMap;

		public List<CChess> DataList => _dataList;

		public CChess this[int key] => _dataMap[key];

		public TbChess(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CChess cChess = cfg.Board.CChess.DeserializeCChess((ByteBuf)(_buf));
					_dataList.Add(cChess);
					_dataMap.Add(((cfg.Board.CChess)(cChess)).Id, cChess);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CChess>();
					_dataList = new List<CChess>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CChess cChess = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cChess = cfg.Board.CChess.DeserializeCChess((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CChess>)(this)).AddItem((cfg.Board.CChess)(cChess)))
					{
						num = 2;
						continue;
					}
					goto IL_009a;
				case 1:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Board.CChess)(_dataMap[((cfg.Board.CChess)(cChess)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_009a;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_009a:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CChess item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.Board.CChess)(item)).Id, item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChess item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((cfg.Board.CChess)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CChess, ValueDropdownItem> func = default;
			List<CChess> list = default;
			while (true)
			{
				List<CChess> list2;
				Func<CChess, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CChess x) => new ValueDropdownItem(((cfg.Board.CChess)(x)).Id + " " + ((cfg.Board.CChess)(x)).DisplayName(), ((cfg.Board.CChess)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Board.CChess>)(list)).Select((Func<cfg.Board.CChess, ValueDropdownItem>)(func));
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

		public CChess GetOrDefault(int key)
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

		public CChess Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChess>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChess)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChess>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChess)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
