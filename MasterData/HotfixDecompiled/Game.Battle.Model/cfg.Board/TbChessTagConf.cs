namespace cfg.Board
{
	public class TbChessTagConf : TableBase<CChessTagConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessTagConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChessTagConf x)
			{
				return new ValueDropdownItem(((cfg.Board.CChessTagConf)(x)).Tag.ToString() + " " + ((cfg.Board.CChessTagConf)(x)).DisplayName(), ((cfg.Board.CChessTagConf)(x)).Tag);
			}
		}

		private readonly Dictionary<EChessTag, CChessTagConf> _dataMap;

		private readonly List<CChessTagConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<EChessTag, CChessTagConf> DataMap => _dataMap;

		public List<CChessTagConf> DataList => _dataList;

		public CChessTagConf this[EChessTag key] => _dataMap[key];

		public TbChessTagConf(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CChessTagConf cChessTagConf = cfg.Board.CChessTagConf.DeserializeCChessTagConf((ByteBuf)(_buf));
					_dataList.Add(cChessTagConf);
					_dataMap.Add(((cfg.Board.CChessTagConf)(cChessTagConf)).Tag, cChessTagConf);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<EChessTag, CChessTagConf>();
					_dataList = new List<CChessTagConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CChessTagConf cChessTagConf = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Board.CChessTagConf)(_dataMap[((cfg.Board.CChessTagConf)(cChessTagConf)).Tag])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num2 -= 1;
					goto IL_0040;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cChessTagConf = cfg.Board.CChessTagConf.DeserializeCChessTagConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CChessTagConf>)(this)).AddItem((cfg.Board.CChessTagConf)(cChessTagConf)))
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0040;
					}
					IL_0040:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CChessTagConf item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.Board.CChessTagConf)(item)).Tag, item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessTagConf item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.Board.CChessTagConf)(item)).Tag);
					return (byte)(1) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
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
			int num = 1;
			Func<CChessTagConf, ValueDropdownItem> func = default;
			List<CChessTagConf> list = default;
			while (true)
			{
				List<CChessTagConf> list2;
				Func<CChessTagConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CChessTagConf x) => new ValueDropdownItem(((cfg.Board.CChessTagConf)(x)).Tag.ToString() + " " + ((cfg.Board.CChessTagConf)(x)).DisplayName(), ((cfg.Board.CChessTagConf)(x)).Tag));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Board.CChessTagConf>)(list)).Select((Func<cfg.Board.CChessTagConf, ValueDropdownItem>)(func));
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

		public CChessTagConf GetOrDefault(EChessTag key)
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

		public CChessTagConf Get(EChessTag key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessTagConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChessTagConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessTagConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CChessTagConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
