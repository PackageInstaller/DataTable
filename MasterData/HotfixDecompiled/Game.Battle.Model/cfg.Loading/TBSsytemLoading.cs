namespace cfg.Loading
{
	public class TBSsytemLoading : TableBase<CSystemLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSystemLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSystemLoading x)
			{
				return new ValueDropdownItem(((CSystemLoading)(x)).LoadingID + " " + ((CSystemLoading)(x)).DisplayName(), ((CSystemLoading)(x)).LoadingID);
			}
		}

		private readonly Dictionary<int, CSystemLoading> _dataMap;

		private readonly List<CSystemLoading> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<int, CSystemLoading> DataMap => _dataMap;

		public List<CSystemLoading> DataList => _dataList;

		public CSystemLoading this[int key] => _dataMap[key];

		public TBSsytemLoading(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1626_default;
			__obf_state_1626_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSystemLoading>();
				_dataList = new List<CSystemLoading>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1626_0:
				{
					CSystemLoading cSystemLoading = CSystemLoading.DeserializeCSystemLoading((ByteBuf)(_buf));
					_dataList.Add(cSystemLoading);
					_dataMap.Add(((CSystemLoading)(cSystemLoading)).LoadingID, cSystemLoading);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1626_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1626_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1626_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CSystemLoading cSystemLoading = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= 1;
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cSystemLoading = CSystemLoading.DeserializeCSystemLoading((ByteBuf)(_buf));
					if (!((TableBase<CSystemLoading>)(this)).AddItem((CSystemLoading)(cSystemLoading)))
					{
						num = 0;
						continue;
					}
					goto IL_009f;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CSystemLoading)(_dataMap[((CSystemLoading)(cSystemLoading)).LoadingID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_009f;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_009f:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CSystemLoading item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CSystemLoading)(item)).LoadingID, item) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSystemLoading item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((CSystemLoading)(item)).LoadingID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CSystemLoading, ValueDropdownItem> func = default;
			List<CSystemLoading> list = default;
			while (true)
			{
				List<CSystemLoading> list2;
				Func<CSystemLoading, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSystemLoading x) => new ValueDropdownItem(((CSystemLoading)(x)).LoadingID + " " + ((CSystemLoading)(x)).DisplayName(), ((CSystemLoading)(x)).LoadingID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CSystemLoading>)(list)).Select((Func<CSystemLoading, ValueDropdownItem>)(func));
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

		public CSystemLoading GetOrDefault(int key)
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

		public CSystemLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSystemLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSystemLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSystemLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSystemLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
