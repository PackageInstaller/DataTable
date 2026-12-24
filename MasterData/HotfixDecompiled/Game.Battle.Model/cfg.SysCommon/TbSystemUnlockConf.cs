namespace cfg.SysCommon
{
	public class TbSystemUnlockConf : TableBase<CSystemUnlockConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSystemUnlockConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSystemUnlockConf x)
			{
				return new ValueDropdownItem(((cfg.SysCommon.CSystemUnlockConf)(x)).Type.ToString() + " " + ((cfg.SysCommon.CSystemUnlockConf)(x)).DisplayName(), ((cfg.SysCommon.CSystemUnlockConf)(x)).Type);
			}
		}

		private readonly Dictionary<ESystemType, CSystemUnlockConf> _dataMap;

		private readonly List<CSystemUnlockConf> _dataList;

		public override string NameSpace => "SysCommon";

		public Dictionary<ESystemType, CSystemUnlockConf> DataMap => _dataMap;

		public List<CSystemUnlockConf> DataList => _dataList;

		public CSystemUnlockConf this[ESystemType key] => _dataMap[key];

		public TbSystemUnlockConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1518_default;
			__obf_state_1518_0:
				{
					CSystemUnlockConf cSystemUnlockConf = cfg.SysCommon.CSystemUnlockConf.DeserializeCSystemUnlockConf((ByteBuf)(_buf));
					_dataList.Add(cSystemUnlockConf);
					_dataMap.Add(((cfg.SysCommon.CSystemUnlockConf)(cSystemUnlockConf)).Type, cSystemUnlockConf);
					num2 -= 1;
					goto IL_0069;
				}
			__obf_state_1518_2:
				if (num2 > 0)
				{
					goto __obf_state_1518_0;
				}
				return;
			__obf_state_1518_default:
				{
					base..ctor();
					_dataMap = new Dictionary<ESystemType, CSystemUnlockConf>();
					_dataList = new List<CSystemUnlockConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_1518_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CSystemUnlockConf cSystemUnlockConf = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.SysCommon.CSystemUnlockConf)(_dataMap[((cfg.SysCommon.CSystemUnlockConf)(cSystemUnlockConf)).Type])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cSystemUnlockConf = cfg.SysCommon.CSystemUnlockConf.DeserializeCSystemUnlockConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.SysCommon.CSystemUnlockConf>)(this)).AddItem((cfg.SysCommon.CSystemUnlockConf)(cSystemUnlockConf)))
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						if (num2 > 0)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0022:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CSystemUnlockConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.SysCommon.CSystemUnlockConf)(item)).Type, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSystemUnlockConf item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((cfg.SysCommon.CSystemUnlockConf)(item)).Type);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CSystemUnlockConf> list = default;
			Func<CSystemUnlockConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSystemUnlockConf> list2;
				Func<CSystemUnlockConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSystemUnlockConf x) => new ValueDropdownItem(((cfg.SysCommon.CSystemUnlockConf)(x)).Type.ToString() + " " + ((cfg.SysCommon.CSystemUnlockConf)(x)).DisplayName(), ((cfg.SysCommon.CSystemUnlockConf)(x)).Type));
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
				case 0:
					{
						return ((IEnumerable<cfg.SysCommon.CSystemUnlockConf>)(list)).Select((Func<cfg.SysCommon.CSystemUnlockConf, ValueDropdownItem>)(func));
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

		public CSystemUnlockConf GetOrDefault(ESystemType key)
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

		public CSystemUnlockConf Get(ESystemType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSystemUnlockConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((cfg.SysCommon.CSystemUnlockConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSystemUnlockConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.SysCommon.CSystemUnlockConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
