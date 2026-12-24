namespace cfg.ErrorInfo
{
	public class TbErrorInfo : TableBase<CErrorInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CErrorInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CErrorInfo x)
			{
				return new ValueDropdownItem(((cfg.ErrorInfo.CErrorInfo)(x)).ID + " " + ((cfg.ErrorInfo.CErrorInfo)(x)).DisplayName(), ((cfg.ErrorInfo.CErrorInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CErrorInfo> _dataMap;

		private readonly List<CErrorInfo> _dataList;

		public override string NameSpace => "ErrorInfo";

		public Dictionary<int, CErrorInfo> DataMap => _dataMap;

		public List<CErrorInfo> DataList => _dataList;

		public CErrorInfo this[int key] => _dataMap[key];

		public TbErrorInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1634_default;
			__obf_state_1634_default:
				base..ctor();
				_dataMap = new Dictionary<int, CErrorInfo>();
				_dataList = new List<CErrorInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1634_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1634_1;
			__obf_state_1634_1:
				{
					CErrorInfo cErrorInfo = cfg.ErrorInfo.CErrorInfo.DeserializeCErrorInfo((ByteBuf)(_buf));
					_dataList.Add(cErrorInfo);
					_dataMap.Add(((cfg.ErrorInfo.CErrorInfo)(cErrorInfo)).ID, cErrorInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1634_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CErrorInfo cErrorInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cErrorInfo = cfg.ErrorInfo.CErrorInfo.DeserializeCErrorInfo((ByteBuf)(_buf));
					if (!((TableBase<cfg.ErrorInfo.CErrorInfo>)(this)).AddItem((cfg.ErrorInfo.CErrorInfo)(cErrorInfo)))
					{
						num = 2;
						continue;
					}
					goto IL_006d;
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 4:
					num2 -= 1;
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ErrorInfo.CErrorInfo)(_dataMap[((cfg.ErrorInfo.CErrorInfo)(cErrorInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_006d;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_006d:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CErrorInfo item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((cfg.ErrorInfo.CErrorInfo)(item)).ID, item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CErrorInfo item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((cfg.ErrorInfo.CErrorInfo)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CErrorInfo, ValueDropdownItem> func = default;
			List<CErrorInfo> list = default;
			while (true)
			{
				List<CErrorInfo> list2;
				Func<CErrorInfo, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CErrorInfo x) => new ValueDropdownItem(((cfg.ErrorInfo.CErrorInfo)(x)).ID + " " + ((cfg.ErrorInfo.CErrorInfo)(x)).DisplayName(), ((cfg.ErrorInfo.CErrorInfo)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.ErrorInfo.CErrorInfo>)(list)).Select((Func<cfg.ErrorInfo.CErrorInfo, ValueDropdownItem>)(func));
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

		public CErrorInfo GetOrDefault(int key)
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

		public CErrorInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CErrorInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ErrorInfo.CErrorInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CErrorInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ErrorInfo.CErrorInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
