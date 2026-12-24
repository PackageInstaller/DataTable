namespace cfg.MainInterface
{
	public class TbSceneTimePeriod : TableBase<CSceneTimePeriod>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSceneTimePeriod, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSceneTimePeriod x)
			{
				return new ValueDropdownItem(((cfg.MainInterface.CSceneTimePeriod)(x)).Moment.ToString() + " " + ((cfg.MainInterface.CSceneTimePeriod)(x)).DisplayName(), ((cfg.MainInterface.CSceneTimePeriod)(x)).Moment);
			}
		}

		private readonly Dictionary<cfg.Cultivation.EScheduleMomentType, CSceneTimePeriod> _dataMap;

		private readonly List<CSceneTimePeriod> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<cfg.Cultivation.EScheduleMomentType, CSceneTimePeriod> DataMap => _dataMap;

		public List<CSceneTimePeriod> DataList => _dataList;

		public CSceneTimePeriod this[cfg.Cultivation.EScheduleMomentType key] => _dataMap[key];

		public TbSceneTimePeriod(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CSceneTimePeriod cSceneTimePeriod = cfg.MainInterface.CSceneTimePeriod.DeserializeCSceneTimePeriod((ByteBuf)(_buf));
					_dataList.Add(cSceneTimePeriod);
					_dataMap.Add(((cfg.MainInterface.CSceneTimePeriod)(cSceneTimePeriod)).Moment, cSceneTimePeriod);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<cfg.Cultivation.EScheduleMomentType, CSceneTimePeriod>();
					_dataList = new List<CSceneTimePeriod>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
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
			int num3 = default;
			int num2 = default;
			CSceneTimePeriod cSceneTimePeriod = default;
						goto __obf_state_1817_default;
			__obf_state_1817_4:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_008c;
			__obf_state_1817_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008c;
			__obf_state_1817_2:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cSceneTimePeriod = cfg.MainInterface.CSceneTimePeriod.DeserializeCSceneTimePeriod((ByteBuf)(_buf));
				if (!((TableBase<cfg.MainInterface.CSceneTimePeriod>)(this)).AddItem((cfg.MainInterface.CSceneTimePeriod)(cSceneTimePeriod)))
				{
					goto __obf_state_1817_0;
				}
				goto IL_0081;
			__obf_state_1817_1:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1817_2;
			__obf_state_1817_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.MainInterface.CSceneTimePeriod)(_dataMap[((cfg.MainInterface.CSceneTimePeriod)(cSceneTimePeriod)).Moment])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0081;
				}
			IL_008c:
				goto __obf_state_1817_1;
			IL_0081:
				goto __obf_state_1817_4;


		}

		public override bool AddItem(CSceneTimePeriod item)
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
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.MainInterface.CSceneTimePeriod)(item)).Moment, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSceneTimePeriod item)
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
					_dataMap.Remove(((cfg.MainInterface.CSceneTimePeriod)(item)).Moment);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSceneTimePeriod, ValueDropdownItem> func = default;
			List<CSceneTimePeriod> list = default;
			while (true)
			{
				List<CSceneTimePeriod> list2;
				Func<CSceneTimePeriod, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSceneTimePeriod x) => new ValueDropdownItem(((cfg.MainInterface.CSceneTimePeriod)(x)).Moment.ToString() + " " + ((cfg.MainInterface.CSceneTimePeriod)(x)).DisplayName(), ((cfg.MainInterface.CSceneTimePeriod)(x)).Moment));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.MainInterface.CSceneTimePeriod>)(list)).Select((Func<cfg.MainInterface.CSceneTimePeriod, ValueDropdownItem>)(func));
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

		public CSceneTimePeriod GetOrDefault(cfg.Cultivation.EScheduleMomentType key)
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

		public CSceneTimePeriod Get(cfg.Cultivation.EScheduleMomentType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSceneTimePeriod>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MainInterface.CSceneTimePeriod)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSceneTimePeriod>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MainInterface.CSceneTimePeriod)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
