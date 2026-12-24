namespace cfg.Cultivation
{
	public class TbAttributeGradeStyle : TableBase<CAttributeGradeStyle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAttributeGradeStyle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAttributeGradeStyle x)
			{
				return new ValueDropdownItem(((CAttributeGradeStyle)(x)).GradeType.ToString() + " " + ((CAttributeGradeStyle)(x)).DisplayName(), ((CAttributeGradeStyle)(x)).GradeType);
			}
		}

		private readonly Dictionary<EAttributeGradeType, CAttributeGradeStyle> _dataMap;

		private readonly List<CAttributeGradeStyle> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<EAttributeGradeType, CAttributeGradeStyle> DataMap => _dataMap;

		public List<CAttributeGradeStyle> DataList => _dataList;

		public CAttributeGradeStyle this[EAttributeGradeType key] => _dataMap[key];

		public TbAttributeGradeStyle(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<EAttributeGradeType, CAttributeGradeStyle>();
					_dataList = new List<CAttributeGradeStyle>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CAttributeGradeStyle cAttributeGradeStyle = CAttributeGradeStyle.DeserializeCAttributeGradeStyle((ByteBuf)(_buf));
					_dataList.Add(cAttributeGradeStyle);
					_dataMap.Add(((CAttributeGradeStyle)(cAttributeGradeStyle)).GradeType, cAttributeGradeStyle);
					num2 -= 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CAttributeGradeStyle cAttributeGradeStyle = default;
						goto __obf_state_1851_default;
			__obf_state_1851_4:
				num2 -= 1;
				goto IL_0085;
			__obf_state_1851_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAttributeGradeStyle = CAttributeGradeStyle.DeserializeCAttributeGradeStyle((ByteBuf)(_buf));
				if (!((TableBase<CAttributeGradeStyle>)(this)).AddItem((CAttributeGradeStyle)(cAttributeGradeStyle)))
				{
					goto __obf_state_1851_0;
				}
				goto IL_007d;
			__obf_state_1851_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1851_2;
			__obf_state_1851_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CAttributeGradeStyle)(_dataMap[((CAttributeGradeStyle)(cAttributeGradeStyle)).GradeType])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007d;
			__obf_state_1851_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0085;
				}
			IL_0085:
				goto __obf_state_1851_1;
			IL_007d:
				goto __obf_state_1851_4;


		}

		public override bool AddItem(CAttributeGradeStyle item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CAttributeGradeStyle)(item)).GradeType, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAttributeGradeStyle item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CAttributeGradeStyle)(item)).GradeType);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAttributeGradeStyle, ValueDropdownItem> func = default;
			List<CAttributeGradeStyle> list = default;
			while (true)
			{
				List<CAttributeGradeStyle> list2;
				Func<CAttributeGradeStyle, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAttributeGradeStyle x) => new ValueDropdownItem(((CAttributeGradeStyle)(x)).GradeType.ToString() + " " + ((CAttributeGradeStyle)(x)).DisplayName(), ((CAttributeGradeStyle)(x)).GradeType));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CAttributeGradeStyle>)(list)).Select((Func<CAttributeGradeStyle, ValueDropdownItem>)(func));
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

		public CAttributeGradeStyle GetOrDefault(EAttributeGradeType key)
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

		public CAttributeGradeStyle Get(EAttributeGradeType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAttributeGradeStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAttributeGradeStyle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAttributeGradeStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAttributeGradeStyle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
