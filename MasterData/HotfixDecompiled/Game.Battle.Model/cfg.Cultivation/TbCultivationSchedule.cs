namespace cfg.Cultivation
{
	public class TbCultivationSchedule : TableBase<CCultivationSchedule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationSchedule, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationSchedule x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationSchedule)(x)).ID + " " + ((cfg.Cultivation.CCultivationSchedule)(x)).DisplayName(), ((cfg.Cultivation.CCultivationSchedule)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationSchedule> _dataMap;

		private readonly List<CCultivationSchedule> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationSchedule> DataMap => _dataMap;

		public List<CCultivationSchedule> DataList => _dataList;

		public CCultivationSchedule this[int key] => _dataMap[key];

		public TbCultivationSchedule(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1858_default;
			__obf_state_1858_0:
				{
					CCultivationSchedule cCultivationSchedule = cfg.Cultivation.CCultivationSchedule.DeserializeCCultivationSchedule((ByteBuf)(_buf));
					_dataList.Add(cCultivationSchedule);
					_dataMap.Add(((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ID, cCultivationSchedule);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1858_2:
				if (num2 > 0)
				{
					goto __obf_state_1858_0;
				}
				return;
			__obf_state_1858_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationSchedule>();
					_dataList = new List<CCultivationSchedule>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_1858_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCultivationSchedule cCultivationSchedule = default;
			int num2 = default;
						goto __obf_state_1859_default;
			__obf_state_1859_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationSchedule = cfg.Cultivation.CCultivationSchedule.DeserializeCCultivationSchedule((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationSchedule>)(this)).AddItem((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)))
				{
					goto __obf_state_1859_4;
				}
				goto IL_00a7;
			__obf_state_1859_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1859_3;
			__obf_state_1859_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Cultivation.CCultivationSchedule)(_dataMap[((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00a7;
			__obf_state_1859_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005a;
			__obf_state_1859_1:
				{
					num2 -= 1;
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_1859_0;
			IL_00a7:
				goto __obf_state_1859_1;


		}

		public override bool AddItem(CCultivationSchedule item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationSchedule)(item)).ID, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationSchedule item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.Cultivation.CCultivationSchedule)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCultivationSchedule, ValueDropdownItem> func = default;
			List<CCultivationSchedule> list = default;
			while (true)
			{
				List<CCultivationSchedule> list2;
				Func<CCultivationSchedule, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivationSchedule x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationSchedule)(x)).ID + " " + ((cfg.Cultivation.CCultivationSchedule)(x)).DisplayName(), ((cfg.Cultivation.CCultivationSchedule)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationSchedule>)(list)).Select((Func<cfg.Cultivation.CCultivationSchedule, ValueDropdownItem>)(func));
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

		public CCultivationSchedule GetOrDefault(int key)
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

		public CCultivationSchedule Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationSchedule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationSchedule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationSchedule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationSchedule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
