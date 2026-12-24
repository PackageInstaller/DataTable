namespace cfg.SysCommon
{
	public class TbSystemOpenConf : TableBase<CSystemOpenConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSystemOpenConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSystemOpenConf x)
			{
				return new ValueDropdownItem(((cfg.SysCommon.CSystemOpenConf)(x)).Type.ToString() + " " + ((cfg.SysCommon.CSystemOpenConf)(x)).DisplayName(), ((cfg.SysCommon.CSystemOpenConf)(x)).Type);
			}
		}

		private readonly Dictionary<ESystemType, CSystemOpenConf> _dataMap;

		private readonly List<CSystemOpenConf> _dataList;

		public override string NameSpace => "SysCommon";

		public Dictionary<ESystemType, CSystemOpenConf> DataMap => _dataMap;

		public List<CSystemOpenConf> DataList => _dataList;

		public CSystemOpenConf this[ESystemType key] => _dataMap[key];

		public TbSystemOpenConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1516_default;
			__obf_state_1516_0:
				{
					CSystemOpenConf cSystemOpenConf = cfg.SysCommon.CSystemOpenConf.DeserializeCSystemOpenConf((ByteBuf)(_buf));
					_dataList.Add(cSystemOpenConf);
					_dataMap.Add(((cfg.SysCommon.CSystemOpenConf)(cSystemOpenConf)).Type, cSystemOpenConf);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0072;
				}
			__obf_state_1516_1:
				if (num2 > 0)
				{
					goto __obf_state_1516_0;
				}
				return;
			__obf_state_1516_default:
				{
					base..ctor();
					_dataMap = new Dictionary<ESystemType, CSystemOpenConf>();
					_dataList = new List<CSystemOpenConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_1516_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CSystemOpenConf cSystemOpenConf = default;
						goto __obf_state_1517_default;
			__obf_state_1517_0:
				if (num3 > 0)
				{
					goto __obf_state_1517_3;
				}
				return;
			__obf_state_1517_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_007b;
			__obf_state_1517_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cSystemOpenConf = cfg.SysCommon.CSystemOpenConf.DeserializeCSystemOpenConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.SysCommon.CSystemOpenConf>)(this)).AddItem((cfg.SysCommon.CSystemOpenConf)(cSystemOpenConf)))
				{
					goto __obf_state_1517_1;
				}
				goto IL_003d;
			__obf_state_1517_2:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_007b;
			__obf_state_1517_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.SysCommon.CSystemOpenConf)(_dataMap[((cfg.SysCommon.CSystemOpenConf)(cSystemOpenConf)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_1517_2;
			IL_007b:
				goto __obf_state_1517_0;


		}

		public override bool AddItem(CSystemOpenConf item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.SysCommon.CSystemOpenConf)(item)).Type, item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSystemOpenConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.SysCommon.CSystemOpenConf)(item)).Type);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CSystemOpenConf, ValueDropdownItem> func = default;
			List<CSystemOpenConf> list = default;
			while (true)
			{
				List<CSystemOpenConf> list2;
				Func<CSystemOpenConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSystemOpenConf x) => new ValueDropdownItem(((cfg.SysCommon.CSystemOpenConf)(x)).Type.ToString() + " " + ((cfg.SysCommon.CSystemOpenConf)(x)).DisplayName(), ((cfg.SysCommon.CSystemOpenConf)(x)).Type));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.SysCommon.CSystemOpenConf>)(list)).Select((Func<cfg.SysCommon.CSystemOpenConf, ValueDropdownItem>)(func));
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

		public CSystemOpenConf GetOrDefault(ESystemType key)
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

		public CSystemOpenConf Get(ESystemType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSystemOpenConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SysCommon.CSystemOpenConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSystemOpenConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SysCommon.CSystemOpenConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
