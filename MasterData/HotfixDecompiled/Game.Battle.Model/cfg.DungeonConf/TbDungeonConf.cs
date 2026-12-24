namespace cfg.DungeonConf
{
	public class TbDungeonConf : TableBase<CDungeonConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDungeonConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDungeonConf x)
			{
				return new ValueDropdownItem(((cfg.DungeonConf.CDungeonConf)(x)).DungeonID + " " + ((cfg.DungeonConf.CDungeonConf)(x)).DisplayName(), ((cfg.DungeonConf.CDungeonConf)(x)).DungeonID);
			}
		}

		private readonly Dictionary<int, CDungeonConf> _dataMap;

		private readonly List<CDungeonConf> _dataList;

		public override string NameSpace => "DungeonConf";

		public Dictionary<int, CDungeonConf> DataMap => _dataMap;

		public List<CDungeonConf> DataList => _dataList;

		public CDungeonConf this[int key] => _dataMap[key];

		public TbDungeonConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1641_default;
			__obf_state_1641_default:
				base..ctor();
				_dataMap = new Dictionary<int, CDungeonConf>();
				_dataList = new List<CDungeonConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1641_2:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1641_1;
			__obf_state_1641_1:
				{
					CDungeonConf cDungeonConf = cfg.DungeonConf.CDungeonConf.DeserializeCDungeonConf((ByteBuf)(_buf));
					_dataList.Add(cDungeonConf);
					_dataMap.Add(((cfg.DungeonConf.CDungeonConf)(cDungeonConf)).DungeonID, cDungeonConf);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1641_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CDungeonConf cDungeonConf = default;
						goto __obf_state_1642_default;
			__obf_state_1642_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1642_4:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0097;
			__obf_state_1642_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cDungeonConf = cfg.DungeonConf.CDungeonConf.DeserializeCDungeonConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.DungeonConf.CDungeonConf>)(this)).AddItem((cfg.DungeonConf.CDungeonConf)(cDungeonConf)))
				{
					goto __obf_state_1642_2;
				}
				goto IL_0022;
			__obf_state_1642_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.DungeonConf.CDungeonConf)(_dataMap[((cfg.DungeonConf.CDungeonConf)(cDungeonConf)).DungeonID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1642_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1642_0;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1642_1;
			IL_0022:
				goto __obf_state_1642_4;


		}

		public override bool AddItem(CDungeonConf item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.DungeonConf.CDungeonConf)(item)).DungeonID, item)) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDungeonConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.DungeonConf.CDungeonConf)(item)).DungeonID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CDungeonConf, ValueDropdownItem> func = default;
			List<CDungeonConf> list = default;
			while (true)
			{
				List<CDungeonConf> list2;
				Func<CDungeonConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDungeonConf x) => new ValueDropdownItem(((cfg.DungeonConf.CDungeonConf)(x)).DungeonID + " " + ((cfg.DungeonConf.CDungeonConf)(x)).DisplayName(), ((cfg.DungeonConf.CDungeonConf)(x)).DungeonID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.DungeonConf.CDungeonConf>)(list)).Select((Func<cfg.DungeonConf.CDungeonConf, ValueDropdownItem>)(func));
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

		public CDungeonConf GetOrDefault(int key)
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

		public CDungeonConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDungeonConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.DungeonConf.CDungeonConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDungeonConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.DungeonConf.CDungeonConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
