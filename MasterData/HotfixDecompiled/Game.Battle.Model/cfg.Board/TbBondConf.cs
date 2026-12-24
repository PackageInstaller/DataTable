namespace cfg.Board
{
	public class TbBondConf : TableBase<CBondConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBondConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBondConf x)
			{
				return new ValueDropdownItem(((cfg.Board.CBondConf)(x)).Id + " " + ((cfg.Board.CBondConf)(x)).DisplayName(), ((cfg.Board.CBondConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBondConf> _dataMap;

		private readonly List<CBondConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CBondConf> DataMap => _dataMap;

		public List<CBondConf> DataList => _dataList;

		public CBondConf this[int key] => _dataMap[key];

		public TbBondConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1958_default;
			__obf_state_1958_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBondConf>();
				_dataList = new List<CBondConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1958_0:
				{
					CBondConf cBondConf = cfg.Board.CBondConf.DeserializeCBondConf((ByteBuf)(_buf));
					_dataList.Add(cBondConf);
					_dataMap.Add(((cfg.Board.CBondConf)(cBondConf)).Id, cBondConf);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0022;
				}
			__obf_state_1958_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1958_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1958_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CBondConf cBondConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					num2 -= 1;
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cBondConf = cfg.Board.CBondConf.DeserializeCBondConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CBondConf>)(this)).AddItem((cfg.Board.CBondConf)(cBondConf)))
					{
						num = 1;
						continue;
					}
					goto IL_004e;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Board.CBondConf)(_dataMap[((cfg.Board.CBondConf)(cBondConf)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004e;
				case 0:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_004e:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CBondConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.Board.CBondConf)(item)).Id, item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBondConf item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((cfg.Board.CBondConf)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CBondConf> list = default;
			Func<CBondConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBondConf> list2;
				Func<CBondConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBondConf x) => new ValueDropdownItem(((cfg.Board.CBondConf)(x)).Id + " " + ((cfg.Board.CBondConf)(x)).DisplayName(), ((cfg.Board.CBondConf)(x)).Id));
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
				case 1:
					{
						return ((IEnumerable<cfg.Board.CBondConf>)(list)).Select((Func<cfg.Board.CBondConf, ValueDropdownItem>)(func));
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

		public CBondConf GetOrDefault(int key)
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

		public CBondConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBondConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBondConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBondConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CBondConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
