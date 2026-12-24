namespace cfg.Cultivation
{
	public class TbCultivationRelationGrade : TableBase<CCultivationRelationGrade>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationRelationGrade, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationRelationGrade x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationRelationGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationRelationGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRelationGrade)(x)).ID);
			}
		}

		private readonly Dictionary<ERelationGradeType, CCultivationRelationGrade> _dataMap;

		private readonly List<CCultivationRelationGrade> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<ERelationGradeType, CCultivationRelationGrade> DataMap => _dataMap;

		public List<CCultivationRelationGrade> DataList => _dataList;

		public CCultivationRelationGrade this[ERelationGradeType key] => _dataMap[key];

		public TbCultivationRelationGrade(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<ERelationGradeType, CCultivationRelationGrade>();
					_dataList = new List<CCultivationRelationGrade>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CCultivationRelationGrade cCultivationRelationGrade = cfg.Cultivation.CCultivationRelationGrade.DeserializeCCultivationRelationGrade((ByteBuf)(_buf));
					_dataList.Add(cCultivationRelationGrade);
					_dataMap.Add(((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)).ID, cCultivationRelationGrade);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCultivationRelationGrade cCultivationRelationGrade = default;
						goto __obf_state_1857_default;
			__obf_state_1857_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_007d;
			__obf_state_1857_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1857_1;
			__obf_state_1857_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.Cultivation.CCultivationRelationGrade)(_dataMap[((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00c6;
			__obf_state_1857_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationRelationGrade = cfg.Cultivation.CCultivationRelationGrade.DeserializeCCultivationRelationGrade((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationRelationGrade>)(this)).AddItem((cfg.Cultivation.CCultivationRelationGrade)(cCultivationRelationGrade)))
				{
					goto __obf_state_1857_0;
				}
				goto IL_00c6;
			__obf_state_1857_3:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_007d;
				}
			IL_00c6:
				goto __obf_state_1857_3;
			IL_007d:
				goto __obf_state_1857_4;


		}

		public override bool AddItem(CCultivationRelationGrade item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationRelationGrade)(item)).ID, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationRelationGrade item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((cfg.Cultivation.CCultivationRelationGrade)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCultivationRelationGrade, ValueDropdownItem> func = default;
			List<CCultivationRelationGrade> list = default;
			while (true)
			{
				List<CCultivationRelationGrade> list2;
				Func<CCultivationRelationGrade, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivationRelationGrade x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationRelationGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationRelationGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRelationGrade)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationRelationGrade>)(list)).Select((Func<cfg.Cultivation.CCultivationRelationGrade, ValueDropdownItem>)(func));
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

		public CCultivationRelationGrade GetOrDefault(ERelationGradeType key)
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

		public CCultivationRelationGrade Get(ERelationGradeType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationRelationGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRelationGrade)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationRelationGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRelationGrade)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
