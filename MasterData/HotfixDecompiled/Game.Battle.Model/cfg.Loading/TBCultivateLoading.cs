namespace cfg.Loading
{
	public class TBCultivateLoading : TableBase<CCultivateLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivateLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivateLoading x)
			{
				return new ValueDropdownItem(((CCultivateLoading)(x)).LoadingID + " " + ((CCultivateLoading)(x)).DisplayName(), ((CCultivateLoading)(x)).LoadingID);
			}
		}

		private readonly Dictionary<int, CCultivateLoading> _dataMap;

		private readonly List<CCultivateLoading> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<int, CCultivateLoading> DataMap => _dataMap;

		public List<CCultivateLoading> DataList => _dataList;

		public CCultivateLoading this[int key] => _dataMap[key];

		public TBCultivateLoading(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1620_default;
			__obf_state_1620_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivateLoading>();
				_dataList = new List<CCultivateLoading>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1620_0:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1620_2;
				}
				return;
			__obf_state_1620_2:
				{
					CCultivateLoading cCultivateLoading = CCultivateLoading.DeserializeCCultivateLoading((ByteBuf)(_buf));
					_dataList.Add(cCultivateLoading);
					_dataMap.Add(((CCultivateLoading)(cCultivateLoading)).LoadingID, cCultivateLoading);
					num2 -= 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1620_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCultivateLoading cCultivateLoading = default;
						goto __obf_state_1621_default;
			__obf_state_1621_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1621_1;
			__obf_state_1621_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivateLoading = CCultivateLoading.DeserializeCCultivateLoading((ByteBuf)(_buf));
				if (!((TableBase<CCultivateLoading>)(this)).AddItem((CCultivateLoading)(cCultivateLoading)))
				{
					goto __obf_state_1621_2;
				}
				goto IL_00be;
			__obf_state_1621_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCultivateLoading)(_dataMap[((CCultivateLoading)(cCultivateLoading)).LoadingID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00be;
			__obf_state_1621_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0079;
			__obf_state_1621_3:
				{
					num2 -= 1;
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_1621_0;
			IL_00be:
				goto __obf_state_1621_3;


		}

		public override bool AddItem(CCultivateLoading item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CCultivateLoading)(item)).LoadingID, item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivateLoading item)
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
					_dataMap.Remove(((CCultivateLoading)(item)).LoadingID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCultivateLoading, ValueDropdownItem> func = default;
			List<CCultivateLoading> list = default;
			while (true)
			{
				List<CCultivateLoading> list2;
				Func<CCultivateLoading, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivateLoading x) => new ValueDropdownItem(((CCultivateLoading)(x)).LoadingID + " " + ((CCultivateLoading)(x)).DisplayName(), ((CCultivateLoading)(x)).LoadingID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCultivateLoading>)(list)).Select((Func<CCultivateLoading, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCultivateLoading GetOrDefault(int key)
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

		public CCultivateLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivateLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivateLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivateLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivateLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
