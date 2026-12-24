namespace cfg.Board
{
	public class TbBoardUnlock : TableBase<CBoardUnlock>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBoardUnlock, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBoardUnlock x)
			{
				return new ValueDropdownItem(((cfg.Board.CBoardUnlock)(x)).Id + " " + ((cfg.Board.CBoardUnlock)(x)).DisplayName(), ((cfg.Board.CBoardUnlock)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBoardUnlock> _dataMap;

		private readonly List<CBoardUnlock> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CBoardUnlock> DataMap => _dataMap;

		public List<CBoardUnlock> DataList => _dataList;

		public CBoardUnlock this[int key] => _dataMap[key];

		public TbBoardUnlock(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1957_default;
			__obf_state_1957_2:
				{
					CBoardUnlock cBoardUnlock = cfg.Board.CBoardUnlock.DeserializeCBoardUnlock((ByteBuf)(_buf));
					_dataList.Add(cBoardUnlock);
					_dataMap.Add(((cfg.Board.CBoardUnlock)(cBoardUnlock)).Id, cBoardUnlock);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1957_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBoardUnlock>();
				_dataList = new List<CBoardUnlock>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1957_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1957_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1957_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			CBoardUnlock cBoardUnlock = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cBoardUnlock = cfg.Board.CBoardUnlock.DeserializeCBoardUnlock((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CBoardUnlock>)(this)).AddItem((cfg.Board.CBoardUnlock)(cBoardUnlock)))
					{
						num = 4;
						continue;
					}
					goto IL_0077;
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 1:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.Board.CBoardUnlock)(_dataMap[((cfg.Board.CBoardUnlock)(cBoardUnlock)).Id])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0077;
					}
					IL_0077:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CBoardUnlock item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.Board.CBoardUnlock)(item)).Id, item) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBoardUnlock item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((cfg.Board.CBoardUnlock)(item)).Id);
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
			int num = 2;
			List<CBoardUnlock> list = default;
			Func<CBoardUnlock, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBoardUnlock> list2;
				Func<CBoardUnlock, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBoardUnlock x) => new ValueDropdownItem(((cfg.Board.CBoardUnlock)(x)).Id + " " + ((cfg.Board.CBoardUnlock)(x)).DisplayName(), ((cfg.Board.CBoardUnlock)(x)).Id));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<cfg.Board.CBoardUnlock>)(list)).Select((Func<cfg.Board.CBoardUnlock, ValueDropdownItem>)(func));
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

		public CBoardUnlock GetOrDefault(int key)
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

		public CBoardUnlock Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBoardUnlock>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBoardUnlock)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBoardUnlock>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBoardUnlock)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
