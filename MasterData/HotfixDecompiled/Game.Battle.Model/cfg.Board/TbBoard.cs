namespace cfg.Board
{
	public class TbBoard : TableBase<CBoard>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBoard, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBoard x)
			{
				return new ValueDropdownItem(((cfg.Board.CBoard)(x)).Id + " " + ((cfg.Board.CBoard)(x)).DisplayName(), ((cfg.Board.CBoard)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBoard> _dataMap;

		private readonly List<CBoard> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CBoard> DataMap => _dataMap;

		public List<CBoard> DataList => _dataList;

		public CBoard this[int key] => _dataMap[key];

		public TbBoard(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1954_default;
			__obf_state_1954_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBoard>();
				_dataList = new List<CBoard>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1954_1:
				{
					CBoard cBoard = cfg.Board.CBoard.DeserializeCBoard((ByteBuf)(_buf));
					_dataList.Add(cBoard);
					_dataMap.Add(((cfg.Board.CBoard)(cBoard)).Id, cBoard);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			__obf_state_1954_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1954_1;
				}
			IL_001a:
				goto __obf_state_1954_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CBoard cBoard = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					num3 -= 1;
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Board.CBoard)(_dataMap[((cfg.Board.CBoard)(cBoard)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0063;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cBoard = cfg.Board.CBoard.DeserializeCBoard((ByteBuf)(_buf));
						if (!((TableBase<cfg.Board.CBoard>)(this)).AddItem((cfg.Board.CBoard)(cBoard)))
						{
							num = 2;
							continue;
						}
						goto IL_0063;
					}
					IL_0063:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CBoard item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Board.CBoard)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBoard item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((cfg.Board.CBoard)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CBoard> list = default;
			Func<CBoard, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBoard> list2;
				Func<CBoard, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBoard x) => new ValueDropdownItem(((cfg.Board.CBoard)(x)).Id + " " + ((cfg.Board.CBoard)(x)).DisplayName(), ((cfg.Board.CBoard)(x)).Id));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<cfg.Board.CBoard>)(list)).Select((Func<cfg.Board.CBoard, ValueDropdownItem>)(func));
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

		public CBoard GetOrDefault(int key)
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

		public CBoard Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBoard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBoard)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBoard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBoard)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
