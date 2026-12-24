namespace cfg.Cultivation
{
	public class TbCultivationPressureGrade : TableBase<CCultivationPressureGrade>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationPressureGrade, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationPressureGrade x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationPressureGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationPressureGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationPressureGrade)(x)).ID);
			}
		}

		private readonly Dictionary<EPressureGradeType, CCultivationPressureGrade> _dataMap;

		private readonly List<CCultivationPressureGrade> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<EPressureGradeType, CCultivationPressureGrade> DataMap => _dataMap;

		public List<CCultivationPressureGrade> DataList => _dataList;

		public CCultivationPressureGrade this[EPressureGradeType key] => _dataMap[key];

		public TbCultivationPressureGrade(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1856_default;
			__obf_state_1856_2:
				{
					CCultivationPressureGrade cCultivationPressureGrade = cfg.Cultivation.CCultivationPressureGrade.DeserializeCCultivationPressureGrade((ByteBuf)(_buf));
					_dataList.Add(cCultivationPressureGrade);
					_dataMap.Add(((cfg.Cultivation.CCultivationPressureGrade)(cCultivationPressureGrade)).ID, cCultivationPressureGrade);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1856_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1856_2;
				}
				return;
			__obf_state_1856_default:
				{
					base..ctor();
					_dataMap = new Dictionary<EPressureGradeType, CCultivationPressureGrade>();
					_dataList = new List<CCultivationPressureGrade>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_1856_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			CCultivationPressureGrade cCultivationPressureGrade = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				case 0:
					num3 -= 1;
					goto IL_002a;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationPressureGrade = cfg.Cultivation.CCultivationPressureGrade.DeserializeCCultivationPressureGrade((ByteBuf)(_buf));
					if (!((TableBase<cfg.Cultivation.CCultivationPressureGrade>)(this)).AddItem((cfg.Cultivation.CCultivationPressureGrade)(cCultivationPressureGrade)))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.Cultivation.CCultivationPressureGrade)(_dataMap[((cfg.Cultivation.CCultivationPressureGrade)(cCultivationPressureGrade)).ID])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_002a:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CCultivationPressureGrade item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationPressureGrade)(item)).ID, item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationPressureGrade item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.Cultivation.CCultivationPressureGrade)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationPressureGrade> list = default;
			Func<CCultivationPressureGrade, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationPressureGrade> list2;
				Func<CCultivationPressureGrade, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationPressureGrade x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationPressureGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationPressureGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationPressureGrade)(x)).ID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationPressureGrade>)(list)).Select((Func<cfg.Cultivation.CCultivationPressureGrade, ValueDropdownItem>)(func));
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

		public CCultivationPressureGrade GetOrDefault(EPressureGradeType key)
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

		public CCultivationPressureGrade Get(EPressureGradeType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationPressureGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationPressureGrade)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationPressureGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationPressureGrade)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
