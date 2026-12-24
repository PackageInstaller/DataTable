namespace cfg.Loading
{
	public class TBStoryLoading : TableBase<CStoryLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStoryLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStoryLoading x)
			{
				return new ValueDropdownItem(((CStoryLoading)(x)).LoadingID + " " + ((CStoryLoading)(x)).DisplayName(), ((CStoryLoading)(x)).LoadingID);
			}
		}

		private readonly Dictionary<int, CStoryLoading> _dataMap;

		private readonly List<CStoryLoading> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<int, CStoryLoading> DataMap => _dataMap;

		public List<CStoryLoading> DataList => _dataList;

		public CStoryLoading this[int key] => _dataMap[key];

		public TBStoryLoading(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1627_default;
			__obf_state_1627_1:
				if (num2 > 0)
				{
					goto __obf_state_1627_0;
				}
				return;
			__obf_state_1627_0:
				{
					CStoryLoading cStoryLoading = CStoryLoading.DeserializeCStoryLoading((ByteBuf)(_buf));
					_dataList.Add(cStoryLoading);
					_dataMap.Add(((CStoryLoading)(cStoryLoading)).LoadingID, cStoryLoading);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1627_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CStoryLoading>();
					_dataList = new List<CStoryLoading>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1627_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			CStoryLoading cStoryLoading = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					num3 -= 1;
					goto IL_006c;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006c;
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cStoryLoading = CStoryLoading.DeserializeCStoryLoading((ByteBuf)(_buf));
					if (!((TableBase<CStoryLoading>)(this)).AddItem((CStoryLoading)(cStoryLoading)))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CStoryLoading)(_dataMap[((CStoryLoading)(cStoryLoading)).LoadingID])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_006c:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CStoryLoading item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CStoryLoading)(item)).LoadingID, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CStoryLoading item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CStoryLoading)(item)).LoadingID);
					return (byte)(1) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CStoryLoading> list = default;
			Func<CStoryLoading, ValueDropdownItem> func = default;
			while (true)
			{
				List<CStoryLoading> list2;
				Func<CStoryLoading, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStoryLoading x) => new ValueDropdownItem(((CStoryLoading)(x)).LoadingID + " " + ((CStoryLoading)(x)).DisplayName(), ((CStoryLoading)(x)).LoadingID));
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
						return ((IEnumerable<CStoryLoading>)(list)).Select((Func<CStoryLoading, ValueDropdownItem>)(func));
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

		public CStoryLoading GetOrDefault(int key)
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

		public CStoryLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStoryLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStoryLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStoryLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
