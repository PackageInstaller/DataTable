namespace cfg.Board
{
	public class TbChessNumericConf : TableBase<CChessNumericConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessNumericConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChessNumericConf x)
			{
				return new ValueDropdownItem(((cfg.Board.CChessNumericConf)(x)).Tag.ToString() + " " + ((cfg.Board.CChessNumericConf)(x)).DisplayName(), ((cfg.Board.CChessNumericConf)(x)).Tag);
			}
		}

		private readonly Dictionary<EChessNumericType, CChessNumericConf> _dataMap;

		private readonly List<CChessNumericConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<EChessNumericType, CChessNumericConf> DataMap => _dataMap;

		public List<CChessNumericConf> DataList => _dataList;

		public CChessNumericConf this[EChessNumericType key] => _dataMap[key];

		public TbChessNumericConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1963_default;
			__obf_state_1963_0:
				{
					CChessNumericConf cChessNumericConf = cfg.Board.CChessNumericConf.DeserializeCChessNumericConf((ByteBuf)(_buf));
					_dataList.Add(cChessNumericConf);
					_dataMap.Add(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Tag, cChessNumericConf);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1963_default:
				base..ctor();
				_dataMap = new Dictionary<EChessNumericType, CChessNumericConf>();
				_dataList = new List<CChessNumericConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0059;
			__obf_state_1963_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1963_0;
					}
					return;
				}
			IL_0059:
				goto __obf_state_1963_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CChessNumericConf cChessNumericConf = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Board.CChessNumericConf)(_dataMap[((cfg.Board.CChessNumericConf)(cChessNumericConf)).Tag])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00b6;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cChessNumericConf = cfg.Board.CChessNumericConf.DeserializeCChessNumericConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CChessNumericConf>)(this)).AddItem((cfg.Board.CChessNumericConf)(cChessNumericConf)))
					{
						num = 1;
						continue;
					}
					goto IL_00b6;
				case 0:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00b6:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CChessNumericConf item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((cfg.Board.CChessNumericConf)(item)).Tag, item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessNumericConf item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.Board.CChessNumericConf)(item)).Tag);
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CChessNumericConf> list = default;
			Func<CChessNumericConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChessNumericConf> list2;
				Func<CChessNumericConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CChessNumericConf x) => new ValueDropdownItem(((cfg.Board.CChessNumericConf)(x)).Tag.ToString() + " " + ((cfg.Board.CChessNumericConf)(x)).DisplayName(), ((cfg.Board.CChessNumericConf)(x)).Tag));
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
						return ((IEnumerable<cfg.Board.CChessNumericConf>)(list)).Select((Func<cfg.Board.CChessNumericConf, ValueDropdownItem>)(func));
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

		public CChessNumericConf GetOrDefault(EChessNumericType key)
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

		public CChessNumericConf Get(EChessNumericType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessNumericConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChessNumericConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessNumericConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChessNumericConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
