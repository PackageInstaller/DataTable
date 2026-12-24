namespace cfg.Cultivation
{
	public class TbCultivationChapter : TableBase<CCultivationChapter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationChapter, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationChapter x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationChapter)(x)).ID + " " + ((cfg.Cultivation.CCultivationChapter)(x)).DisplayName(), ((cfg.Cultivation.CCultivationChapter)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationChapter> _dataMap;

		private readonly List<CCultivationChapter> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationChapter> DataMap => _dataMap;

		public List<CCultivationChapter> DataList => _dataList;

		public CCultivationChapter this[int key] => _dataMap[key];

		public TbCultivationChapter(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1854_default;
			__obf_state_1854_2:
				{
					CCultivationChapter cCultivationChapter = cfg.Cultivation.CCultivationChapter.DeserializeCCultivationChapter((ByteBuf)(_buf));
					_dataList.Add(cCultivationChapter);
					_dataMap.Add(((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).ID, cCultivationChapter);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006a;
				}
			__obf_state_1854_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationChapter>();
				_dataList = new List<CCultivationChapter>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006a;
			__obf_state_1854_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1854_2;
					}
					return;
				}
			IL_006a:
				goto __obf_state_1854_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			CCultivationChapter cCultivationChapter = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationChapter)(_dataMap[((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_009c;
				case 4:
					if (num3 > 0)
					{
						num = 3;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009c;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCultivationChapter = cfg.Cultivation.CCultivationChapter.DeserializeCCultivationChapter((ByteBuf)(_buf));
						if (!((TableBase<cfg.Cultivation.CCultivationChapter>)(this)).AddItem((cfg.Cultivation.CCultivationChapter)(cCultivationChapter)))
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_009c:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CCultivationChapter item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.Cultivation.CCultivationChapter)(item)).ID, item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationChapter item)
		{
			int num = ((item == null) ? 1 : 0);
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
					_dataMap.Remove(((cfg.Cultivation.CCultivationChapter)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCultivationChapter> list = default;
			Func<CCultivationChapter, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationChapter> list2;
				Func<CCultivationChapter, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationChapter x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationChapter)(x)).ID + " " + ((cfg.Cultivation.CCultivationChapter)(x)).DisplayName(), ((cfg.Cultivation.CCultivationChapter)(x)).ID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationChapter>)(list)).Select((Func<cfg.Cultivation.CCultivationChapter, ValueDropdownItem>)(func));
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

		public CCultivationChapter GetOrDefault(int key)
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

		public CCultivationChapter Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationChapter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationChapter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
