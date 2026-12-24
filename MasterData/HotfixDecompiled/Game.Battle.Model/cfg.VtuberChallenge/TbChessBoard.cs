namespace cfg.VtuberChallenge
{
	public class TbChessBoard : TableBase<CChessBoard>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessBoard, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChessBoard x)
			{
				return new ValueDropdownItem(((cfg.VtuberChallenge.CChessBoard)(x)).ID + " " + ((cfg.VtuberChallenge.CChessBoard)(x)).DisplayName(), ((cfg.VtuberChallenge.CChessBoard)(x)).ID);
			}
		}

		private readonly Dictionary<int, CChessBoard> _dataMap;

		private readonly List<CChessBoard> _dataList;

		public override string NameSpace => "VtuberChallenge";

		public Dictionary<int, CChessBoard> DataMap => _dataMap;

		public List<CChessBoard> DataList => _dataList;

		public CChessBoard this[int key] => _dataMap[key];

		public TbChessBoard(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1483_default;
			__obf_state_1483_0:
				{
					CChessBoard cChessBoard = cfg.VtuberChallenge.CChessBoard.DeserializeCChessBoard((ByteBuf)(_buf));
					_dataList.Add(cChessBoard);
					_dataMap.Add(((cfg.VtuberChallenge.CChessBoard)(cChessBoard)).ID, cChessBoard);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1483_default:
				base..ctor();
				_dataMap = new Dictionary<int, CChessBoard>();
				_dataList = new List<CChessBoard>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1483_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1483_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1483_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CChessBoard cChessBoard = default;
						goto __obf_state_1484_default;
			__obf_state_1484_2:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1484_3;
			__obf_state_1484_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_0057;
			__obf_state_1484_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0057;
			__obf_state_1484_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cChessBoard = cfg.VtuberChallenge.CChessBoard.DeserializeCChessBoard((ByteBuf)(_buf));
				if (!((TableBase<cfg.VtuberChallenge.CChessBoard>)(this)).AddItem((cfg.VtuberChallenge.CChessBoard)(cChessBoard)))
				{
					goto __obf_state_1484_0;
				}
				goto IL_0075;
			__obf_state_1484_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.VtuberChallenge.CChessBoard)(_dataMap[((cfg.VtuberChallenge.CChessBoard)(cChessBoard)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0075;
				}
			IL_0075:
				goto __obf_state_1484_1;
			IL_0057:
				goto __obf_state_1484_2;


		}

		public override bool AddItem(CChessBoard item)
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
					num = ((!_dataMap.TryAdd(((cfg.VtuberChallenge.CChessBoard)(item)).ID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessBoard item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((cfg.VtuberChallenge.CChessBoard)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CChessBoard> list = default;
			Func<CChessBoard, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChessBoard> list2;
				Func<CChessBoard, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CChessBoard x) => new ValueDropdownItem(((cfg.VtuberChallenge.CChessBoard)(x)).ID + " " + ((cfg.VtuberChallenge.CChessBoard)(x)).DisplayName(), ((cfg.VtuberChallenge.CChessBoard)(x)).ID));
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
				case 2:
					{
						return ((IEnumerable<cfg.VtuberChallenge.CChessBoard>)(list)).Select((Func<cfg.VtuberChallenge.CChessBoard, ValueDropdownItem>)(func));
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

		public CChessBoard GetOrDefault(int key)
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

		public CChessBoard Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessBoard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.VtuberChallenge.CChessBoard)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessBoard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.VtuberChallenge.CChessBoard)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
