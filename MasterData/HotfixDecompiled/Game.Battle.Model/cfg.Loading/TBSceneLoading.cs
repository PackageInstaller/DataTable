namespace cfg.Loading
{
	public class TBSceneLoading : TableBase<CSceneLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSceneLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSceneLoading x)
			{
				return new ValueDropdownItem(((CSceneLoading)(x)).LoadingID + " " + ((CSceneLoading)(x)).DisplayName(), ((CSceneLoading)(x)).LoadingID);
			}
		}

		private readonly Dictionary<int, CSceneLoading> _dataMap;

		private readonly List<CSceneLoading> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<int, CSceneLoading> DataMap => _dataMap;

		public List<CSceneLoading> DataList => _dataList;

		public CSceneLoading this[int key] => _dataMap[key];

		public TBSceneLoading(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1625_default;
			__obf_state_1625_1:
				{
					CSceneLoading cSceneLoading = CSceneLoading.DeserializeCSceneLoading((ByteBuf)(_buf));
					_dataList.Add(cSceneLoading);
					_dataMap.Add(((CSceneLoading)(cSceneLoading)).LoadingID, cSceneLoading);
					num2 -= 1;
					goto IL_008b;
				}
			__obf_state_1625_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSceneLoading>();
				_dataList = new List<CSceneLoading>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008b;
			__obf_state_1625_2:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1625_1;
				}
			IL_008b:
				goto __obf_state_1625_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CSceneLoading cSceneLoading = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 = ExprUtility.Subtract((num3), (1));
					goto IL_0059;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0059;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cSceneLoading = CSceneLoading.DeserializeCSceneLoading((ByteBuf)(_buf));
					if (!((TableBase<CSceneLoading>)(this)).AddItem((CSceneLoading)(cSceneLoading)))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CSceneLoading)(_dataMap[((CSceneLoading)(cSceneLoading)).LoadingID])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0059:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CSceneLoading item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CSceneLoading)(item)).LoadingID, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CSceneLoading item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((CSceneLoading)(item)).LoadingID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CSceneLoading, ValueDropdownItem> func = default;
			List<CSceneLoading> list = default;
			while (true)
			{
				List<CSceneLoading> list2;
				Func<CSceneLoading, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSceneLoading x) => new ValueDropdownItem(((CSceneLoading)(x)).LoadingID + " " + ((CSceneLoading)(x)).DisplayName(), ((CSceneLoading)(x)).LoadingID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CSceneLoading>)(list)).Select((Func<CSceneLoading, ValueDropdownItem>)(func));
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

		public CSceneLoading GetOrDefault(int key)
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

		public CSceneLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSceneLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSceneLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSceneLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSceneLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
