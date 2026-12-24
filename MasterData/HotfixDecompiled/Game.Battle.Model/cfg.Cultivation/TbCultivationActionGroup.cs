namespace cfg.Cultivation
{
	public class TbCultivationActionGroup : TableBase<CCultivationActionGroup>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationActionGroup, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationActionGroup x)
			{
				return new ValueDropdownItem(((CCultivationActionGroup)(x)).ID + " " + ((CCultivationActionGroup)(x)).DisplayName(), ((CCultivationActionGroup)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationActionGroup> _dataMap;

		private readonly List<CCultivationActionGroup> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationActionGroup> DataMap => _dataMap;

		public List<CCultivationActionGroup> DataList => _dataList;

		public CCultivationActionGroup this[int key] => _dataMap[key];

		public TbCultivationActionGroup(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1852_default;
			__obf_state_1852_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationActionGroup>();
				_dataList = new List<CCultivationActionGroup>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1852_0:
				{
					CCultivationActionGroup cCultivationActionGroup = CCultivationActionGroup.DeserializeCCultivationActionGroup((ByteBuf)(_buf));
					_dataList.Add(cCultivationActionGroup);
					_dataMap.Add(((CCultivationActionGroup)(cCultivationActionGroup)).ID, cCultivationActionGroup);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1852_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1852_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1852_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CCultivationActionGroup cCultivationActionGroup = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationActionGroup = CCultivationActionGroup.DeserializeCCultivationActionGroup((ByteBuf)(_buf));
					if (!((TableBase<CCultivationActionGroup>)(this)).AddItem((CCultivationActionGroup)(cCultivationActionGroup)))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00b6;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCultivationActionGroup)(_dataMap[((CCultivationActionGroup)(cCultivationActionGroup)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_00b6;
					}
					IL_00b6:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CCultivationActionGroup item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CCultivationActionGroup)(item)).ID, item)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationActionGroup item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((CCultivationActionGroup)(item)).ID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCultivationActionGroup> list = default;
			Func<CCultivationActionGroup, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationActionGroup> list2;
				Func<CCultivationActionGroup, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationActionGroup x) => new ValueDropdownItem(((CCultivationActionGroup)(x)).ID + " " + ((CCultivationActionGroup)(x)).DisplayName(), ((CCultivationActionGroup)(x)).ID));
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
						return ((IEnumerable<CCultivationActionGroup>)(list)).Select((Func<CCultivationActionGroup, ValueDropdownItem>)(func));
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

		public CCultivationActionGroup GetOrDefault(int key)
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

		public CCultivationActionGroup Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationActionGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationActionGroup)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationActionGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationActionGroup)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
