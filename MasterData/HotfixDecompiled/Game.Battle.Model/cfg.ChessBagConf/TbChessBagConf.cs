namespace cfg.ChessBagConf
{
	public class TbChessBagConf : TableBase<CChessBagConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessBagConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChessBagConf x)
			{
				return new ValueDropdownItem(((cfg.ChessBagConf.CChessBagConf)(x)).ChessBagId + " " + ((cfg.ChessBagConf.CChessBagConf)(x)).DisplayName(), ((cfg.ChessBagConf.CChessBagConf)(x)).ChessBagId);
			}
		}

		private readonly Dictionary<int, CChessBagConf> _dataMap;

		private readonly List<CChessBagConf> _dataList;

		public override string NameSpace => "ChessBagConf";

		public Dictionary<int, CChessBagConf> DataMap => _dataMap;

		public List<CChessBagConf> DataList => _dataList;

		public CChessBagConf this[int key] => _dataMap[key];

		public TbChessBagConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CChessBagConf cChessBagConf = cfg.ChessBagConf.CChessBagConf.DeserializeCChessBagConf((ByteBuf)(_buf));
					_dataList.Add(cChessBagConf);
					_dataMap.Add(((cfg.ChessBagConf.CChessBagConf)(cChessBagConf)).ChessBagId, cChessBagConf);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CChessBagConf>();
					_dataList = new List<CChessBagConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CChessBagConf cChessBagConf = default;
			int num2 = default;
						goto __obf_state_1678_default;
			__obf_state_1678_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cChessBagConf = cfg.ChessBagConf.CChessBagConf.DeserializeCChessBagConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.ChessBagConf.CChessBagConf>)(this)).AddItem((cfg.ChessBagConf.CChessBagConf)(cChessBagConf)))
				{
					goto __obf_state_1678_1;
				}
				goto IL_005d;
			__obf_state_1678_2:
				num2 -= 1;
				goto IL_006d;
			__obf_state_1678_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.ChessBagConf.CChessBagConf)(_dataMap[((cfg.ChessBagConf.CChessBagConf)(cChessBagConf)).ChessBagId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_005d;
			__obf_state_1678_0:
				if (num2 > 0)
				{
					goto __obf_state_1678_4;
				}
				return;
			__obf_state_1678_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006d;
				}
			IL_005d:
				goto __obf_state_1678_2;
			IL_006d:
				goto __obf_state_1678_0;


		}

		public override bool AddItem(CChessBagConf item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.ChessBagConf.CChessBagConf)(item)).ChessBagId, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessBagConf item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((cfg.ChessBagConf.CChessBagConf)(item)).ChessBagId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CChessBagConf, ValueDropdownItem> func = default;
			List<CChessBagConf> list = default;
			while (true)
			{
				List<CChessBagConf> list2;
				Func<CChessBagConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CChessBagConf x) => new ValueDropdownItem(((cfg.ChessBagConf.CChessBagConf)(x)).ChessBagId + " " + ((cfg.ChessBagConf.CChessBagConf)(x)).DisplayName(), ((cfg.ChessBagConf.CChessBagConf)(x)).ChessBagId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.ChessBagConf.CChessBagConf>)(list)).Select((Func<cfg.ChessBagConf.CChessBagConf, ValueDropdownItem>)(func));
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

		public CChessBagConf GetOrDefault(int key)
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

		public CChessBagConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessBagConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ChessBagConf.CChessBagConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessBagConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ChessBagConf.CChessBagConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
