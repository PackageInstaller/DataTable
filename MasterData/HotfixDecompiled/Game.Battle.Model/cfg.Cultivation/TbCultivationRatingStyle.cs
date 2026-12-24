namespace cfg.Cultivation
{
	public class TbCultivationRatingStyle : TableBase<CCultivationRatingStyle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationRatingStyle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationRatingStyle x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationRatingStyle)(x)).RatingGradeType.ToString() + " " + ((cfg.Cultivation.CCultivationRatingStyle)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRatingStyle)(x)).RatingGradeType);
			}
		}

		private readonly Dictionary<EMemoryCardGradeType, CCultivationRatingStyle> _dataMap;

		private readonly List<CCultivationRatingStyle> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<EMemoryCardGradeType, CCultivationRatingStyle> DataMap => _dataMap;

		public List<CCultivationRatingStyle> DataList => _dataList;

		public CCultivationRatingStyle this[EMemoryCardGradeType key] => _dataMap[key];

		public TbCultivationRatingStyle(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<EMemoryCardGradeType, CCultivationRatingStyle>();
					_dataList = new List<CCultivationRatingStyle>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CCultivationRatingStyle cCultivationRatingStyle = cfg.Cultivation.CCultivationRatingStyle.DeserializeCCultivationRatingStyle((ByteBuf)(_buf));
					_dataList.Add(cCultivationRatingStyle);
					_dataMap.Add(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).RatingGradeType, cCultivationRatingStyle);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 2:
					if (num2 > 0)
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
			int num = 1;
			int num3 = default;
			int num2 = default;
			CCultivationRatingStyle cCultivationRatingStyle = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num3 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 0:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0022;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationRatingStyle)(_dataMap[((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).RatingGradeType])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCultivationRatingStyle = cfg.Cultivation.CCultivationRatingStyle.DeserializeCCultivationRatingStyle((ByteBuf)(_buf));
						if (!((TableBase<cfg.Cultivation.CCultivationRatingStyle>)(this)).AddItem((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CCultivationRatingStyle item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.Cultivation.CCultivationRatingStyle)(item)).RatingGradeType, item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationRatingStyle item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationRatingStyle)(item)).RatingGradeType);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationRatingStyle> list = default;
			Func<CCultivationRatingStyle, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationRatingStyle> list2;
				Func<CCultivationRatingStyle, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationRatingStyle x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationRatingStyle)(x)).RatingGradeType.ToString() + " " + ((cfg.Cultivation.CCultivationRatingStyle)(x)).DisplayName(), ((cfg.Cultivation.CCultivationRatingStyle)(x)).RatingGradeType));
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
						return ((IEnumerable<cfg.Cultivation.CCultivationRatingStyle>)(list)).Select((Func<cfg.Cultivation.CCultivationRatingStyle, ValueDropdownItem>)(func));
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

		public CCultivationRatingStyle GetOrDefault(EMemoryCardGradeType key)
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

		public CCultivationRatingStyle Get(EMemoryCardGradeType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationRatingStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRatingStyle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationRatingStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationRatingStyle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
