namespace cfg.Board
{
	public class TbChessTagColorConf : TableBase<CChessTagColorConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessTagColorConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChessTagColorConf x)
			{
				return new ValueDropdownItem(((CChessTagColorConf)(x)).Type.ToString() + " " + ((CChessTagColorConf)(x)).DisplayName(), ((CChessTagColorConf)(x)).Type);
			}
		}

		private readonly Dictionary<EChessTagColor, CChessTagColorConf> _dataMap;

		private readonly List<CChessTagColorConf> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<EChessTagColor, CChessTagColorConf> DataMap => _dataMap;

		public List<CChessTagColorConf> DataList => _dataList;

		public CChessTagColorConf this[EChessTagColor key] => _dataMap[key];

		public TbChessTagColorConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1964_default;
			__obf_state_1964_0:
				{
					CChessTagColorConf cChessTagColorConf = CChessTagColorConf.DeserializeCChessTagColorConf((ByteBuf)(_buf));
					_dataList.Add(cChessTagColorConf);
					_dataMap.Add(((CChessTagColorConf)(cChessTagColorConf)).Type, cChessTagColorConf);
					num2 -= 1;
					goto IL_0069;
				}
			__obf_state_1964_default:
				base..ctor();
				_dataMap = new Dictionary<EChessTagColor, CChessTagColorConf>();
				_dataList = new List<CChessTagColorConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0069;
			__obf_state_1964_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1964_0;
					}
					return;
				}
			IL_0069:
				goto __obf_state_1964_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CChessTagColorConf cChessTagColorConf = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cChessTagColorConf = CChessTagColorConf.DeserializeCChessTagColorConf((ByteBuf)(_buf));
					if (!((TableBase<CChessTagColorConf>)(this)).AddItem((CChessTagColorConf)(cChessTagColorConf)))
					{
						num = 2;
						continue;
					}
					goto IL_005a;
				case 1:
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					return;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CChessTagColorConf)(_dataMap[((CChessTagColorConf)(cChessTagColorConf)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_005a;
				case 4:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						break;
					}
					IL_005a:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CChessTagColorConf item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CChessTagColorConf)(item)).Type, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessTagColorConf item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CChessTagColorConf)(item)).Type);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CChessTagColorConf> list = default;
			Func<CChessTagColorConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChessTagColorConf> list2;
				Func<CChessTagColorConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CChessTagColorConf x) => new ValueDropdownItem(((CChessTagColorConf)(x)).Type.ToString() + " " + ((CChessTagColorConf)(x)).DisplayName(), ((CChessTagColorConf)(x)).Type));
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
						return ((IEnumerable<CChessTagColorConf>)(list)).Select((Func<CChessTagColorConf, ValueDropdownItem>)(func));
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

		public CChessTagColorConf GetOrDefault(EChessTagColor key)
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

		public CChessTagColorConf Get(EChessTagColor key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChessTagColorConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChessTagColorConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessTagColorConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChessTagColorConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
