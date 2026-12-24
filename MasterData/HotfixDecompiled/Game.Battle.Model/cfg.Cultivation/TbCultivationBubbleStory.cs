namespace cfg.Cultivation
{
	public class TbCultivationBubbleStory : TableBase<CCultivationBubbleStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationBubbleStory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationBubbleStory x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationBubbleStory)(x)).ID + " " + ((cfg.Cultivation.CCultivationBubbleStory)(x)).DisplayName(), ((cfg.Cultivation.CCultivationBubbleStory)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationBubbleStory> _dataMap;

		private readonly List<CCultivationBubbleStory> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationBubbleStory> DataMap => _dataMap;

		public List<CCultivationBubbleStory> DataList => _dataList;

		public CCultivationBubbleStory this[int key] => _dataMap[key];

		public TbCultivationBubbleStory(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationBubbleStory>();
					_dataList = new List<CCultivationBubbleStory>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CCultivationBubbleStory cCultivationBubbleStory = cfg.Cultivation.CCultivationBubbleStory.DeserializeCCultivationBubbleStory((ByteBuf)(_buf));
					_dataList.Add(cCultivationBubbleStory);
					_dataMap.Add(((cfg.Cultivation.CCultivationBubbleStory)(cCultivationBubbleStory)).ID, cCultivationBubbleStory);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CCultivationBubbleStory cCultivationBubbleStory = default;
			int num3 = default;
						goto __obf_state_1853_default;
			__obf_state_1853_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationBubbleStory = cfg.Cultivation.CCultivationBubbleStory.DeserializeCCultivationBubbleStory((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationBubbleStory>)(this)).AddItem((cfg.Cultivation.CCultivationBubbleStory)(cCultivationBubbleStory)))
				{
					goto __obf_state_1853_1;
				}
				goto IL_004a;
			__obf_state_1853_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005a;
			__obf_state_1853_2:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005a;
			__obf_state_1853_3:
				if (num3 > 0)
				{
					goto __obf_state_1853_4;
				}
				return;
			__obf_state_1853_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationBubbleStory)(_dataMap[((cfg.Cultivation.CCultivationBubbleStory)(cCultivationBubbleStory)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_004a;
				}
			IL_004a:
				goto __obf_state_1853_2;
			IL_005a:
				goto __obf_state_1853_3;


		}

		public override bool AddItem(CCultivationBubbleStory item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((cfg.Cultivation.CCultivationBubbleStory)(item)).ID, item) ? 1 : 2);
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

		public override bool RemoveItem(CCultivationBubbleStory item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationBubbleStory)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCultivationBubbleStory, ValueDropdownItem> func = default;
			List<CCultivationBubbleStory> list = default;
			while (true)
			{
				List<CCultivationBubbleStory> list2;
				Func<CCultivationBubbleStory, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivationBubbleStory x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationBubbleStory)(x)).ID + " " + ((cfg.Cultivation.CCultivationBubbleStory)(x)).DisplayName(), ((cfg.Cultivation.CCultivationBubbleStory)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationBubbleStory>)(list)).Select((Func<cfg.Cultivation.CCultivationBubbleStory, ValueDropdownItem>)(func));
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

		public CCultivationBubbleStory GetOrDefault(int key)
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

		public CCultivationBubbleStory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationBubbleStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationBubbleStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationBubbleStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationBubbleStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
