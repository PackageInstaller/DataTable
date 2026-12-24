namespace cfg.Cultivation
{
	public class TbCultivationScheduleTypeCategory : TableBase<CCultivationScheduleTypeCategory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationScheduleTypeCategory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationScheduleTypeCategory x)
			{
				return new ValueDropdownItem(((CCultivationScheduleTypeCategory)(x)).ScheduleTypeCategoryID + " " + ((CCultivationScheduleTypeCategory)(x)).DisplayName(), ((CCultivationScheduleTypeCategory)(x)).ScheduleTypeCategoryID);
			}
		}

		private readonly Dictionary<int, CCultivationScheduleTypeCategory> _dataMap;

		private readonly List<CCultivationScheduleTypeCategory> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationScheduleTypeCategory> DataMap => _dataMap;

		public List<CCultivationScheduleTypeCategory> DataList => _dataList;

		public CCultivationScheduleTypeCategory this[int key] => _dataMap[key];

		public TbCultivationScheduleTypeCategory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1861_default;
			__obf_state_1861_0:
				{
					CCultivationScheduleTypeCategory cCultivationScheduleTypeCategory = CCultivationScheduleTypeCategory.DeserializeCCultivationScheduleTypeCategory((ByteBuf)(_buf));
					_dataList.Add(cCultivationScheduleTypeCategory);
					_dataMap.Add(((CCultivationScheduleTypeCategory)(cCultivationScheduleTypeCategory)).ScheduleTypeCategoryID, cCultivationScheduleTypeCategory);
					num2 -= 1;
					goto IL_0093;
				}
			__obf_state_1861_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationScheduleTypeCategory>();
				_dataList = new List<CCultivationScheduleTypeCategory>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0093;
			__obf_state_1861_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1861_0;
					}
					return;
				}
			IL_0093:
				goto __obf_state_1861_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			CCultivationScheduleTypeCategory cCultivationScheduleTypeCategory = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationScheduleTypeCategory = CCultivationScheduleTypeCategory.DeserializeCCultivationScheduleTypeCategory((ByteBuf)(_buf));
					if (!((TableBase<CCultivationScheduleTypeCategory>)(this)).AddItem((CCultivationScheduleTypeCategory)(cCultivationScheduleTypeCategory)))
					{
						num = 1;
						continue;
					}
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_004d;
				case 2:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_004d;
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CCultivationScheduleTypeCategory)(_dataMap[((CCultivationScheduleTypeCategory)(cCultivationScheduleTypeCategory)).ScheduleTypeCategoryID])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_004d:
					num = 0;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CCultivationScheduleTypeCategory item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CCultivationScheduleTypeCategory)(item)).ScheduleTypeCategoryID, item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationScheduleTypeCategory item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CCultivationScheduleTypeCategory)(item)).ScheduleTypeCategoryID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationScheduleTypeCategory> list = default;
			Func<CCultivationScheduleTypeCategory, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationScheduleTypeCategory> list2;
				Func<CCultivationScheduleTypeCategory, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationScheduleTypeCategory x) => new ValueDropdownItem(((CCultivationScheduleTypeCategory)(x)).ScheduleTypeCategoryID + " " + ((CCultivationScheduleTypeCategory)(x)).DisplayName(), ((CCultivationScheduleTypeCategory)(x)).ScheduleTypeCategoryID));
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
						return ((IEnumerable<CCultivationScheduleTypeCategory>)(list)).Select((Func<CCultivationScheduleTypeCategory, ValueDropdownItem>)(func));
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

		public CCultivationScheduleTypeCategory GetOrDefault(int key)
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

		public CCultivationScheduleTypeCategory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationScheduleTypeCategory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationScheduleTypeCategory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationScheduleTypeCategory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationScheduleTypeCategory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
