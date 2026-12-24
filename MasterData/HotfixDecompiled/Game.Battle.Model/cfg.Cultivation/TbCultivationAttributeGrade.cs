namespace cfg.Cultivation
{
	public class TbCultivationAttributeGrade : TableBase<CCultivationAttributeGrade>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationAttributeGrade, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationAttributeGrade x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationAttributeGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationAttributeGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationAttributeGrade)(x)).ID);
			}
		}

		private readonly Dictionary<EAttributeType, CCultivationAttributeGrade> _dataMap;

		private readonly List<CCultivationAttributeGrade> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<EAttributeType, CCultivationAttributeGrade> DataMap => _dataMap;

		public List<CCultivationAttributeGrade> DataList => _dataList;

		public CCultivationAttributeGrade this[EAttributeType key] => _dataMap[key];

		public TbCultivationAttributeGrade(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<EAttributeType, CCultivationAttributeGrade>();
					_dataList = new List<CCultivationAttributeGrade>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CCultivationAttributeGrade cCultivationAttributeGrade = cfg.Cultivation.CCultivationAttributeGrade.DeserializeCCultivationAttributeGrade((ByteBuf)(_buf));
					_dataList.Add(cCultivationAttributeGrade);
					_dataMap.Add(((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).ID, cCultivationAttributeGrade);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CCultivationAttributeGrade cCultivationAttributeGrade = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationAttributeGrade = cfg.Cultivation.CCultivationAttributeGrade.DeserializeCCultivationAttributeGrade((ByteBuf)(_buf));
					if (!((TableBase<cfg.Cultivation.CCultivationAttributeGrade>)(this)).AddItem((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)))
					{
						num = 1;
						continue;
					}
					goto IL_00e0;
				case 4:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Cultivation.CCultivationAttributeGrade)(_dataMap[((cfg.Cultivation.CCultivationAttributeGrade)(cCultivationAttributeGrade)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00e0;
				case 2:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00e0:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCultivationAttributeGrade item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationAttributeGrade)(item)).ID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationAttributeGrade item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationAttributeGrade)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationAttributeGrade> list = default;
			Func<CCultivationAttributeGrade, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationAttributeGrade> list2;
				Func<CCultivationAttributeGrade, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationAttributeGrade x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationAttributeGrade)(x)).ID.ToString() + " " + ((cfg.Cultivation.CCultivationAttributeGrade)(x)).DisplayName(), ((cfg.Cultivation.CCultivationAttributeGrade)(x)).ID));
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
						return ((IEnumerable<cfg.Cultivation.CCultivationAttributeGrade>)(list)).Select((Func<cfg.Cultivation.CCultivationAttributeGrade, ValueDropdownItem>)(func));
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

		public CCultivationAttributeGrade GetOrDefault(EAttributeType key)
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

		public CCultivationAttributeGrade Get(EAttributeType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationAttributeGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationAttributeGrade)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationAttributeGrade>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationAttributeGrade)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
