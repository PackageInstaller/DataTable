namespace cfg.WwiseLogReport
{
	public class TbBankWhiteList : TableBase<CWwiseBank>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CWwiseBank, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CWwiseBank x)
			{
				return new ValueDropdownItem(((CWwiseBank)(x)).Bank + " " + ((CWwiseBank)(x)).DisplayName(), ((CWwiseBank)(x)).Bank);
			}
		}

		private readonly Dictionary<string, CWwiseBank> _dataMap;

		private readonly List<CWwiseBank> _dataList;

		public override string NameSpace => "WwiseLogReport";

		public Dictionary<string, CWwiseBank> DataMap => _dataMap;

		public List<CWwiseBank> DataList => _dataList;

		public CWwiseBank this[string key] => _dataMap[key];

		public TbBankWhiteList(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1481_default;
			__obf_state_1481_2:
				{
					CWwiseBank cWwiseBank = CWwiseBank.DeserializeCWwiseBank((ByteBuf)(_buf));
					_dataList.Add(cWwiseBank);
					_dataMap.Add(((CWwiseBank)(cWwiseBank)).Bank, cWwiseBank);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				}
			__obf_state_1481_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1481_2;
			__obf_state_1481_default:
				{
					base..ctor();
					_dataMap = new Dictionary<string, CWwiseBank>();
					_dataList = new List<CWwiseBank>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1481_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CWwiseBank cWwiseBank = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CWwiseBank)(_dataMap[((CWwiseBank)(cWwiseBank)).Bank])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 -= 1;
					goto IL_003d;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_003d;
				case 2:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cWwiseBank = CWwiseBank.DeserializeCWwiseBank((ByteBuf)(_buf));
						if (!((TableBase<CWwiseBank>)(this)).AddItem((CWwiseBank)(cWwiseBank)))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_003d:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CWwiseBank item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CWwiseBank)(item)).Bank, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CWwiseBank item)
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
					_dataMap.Remove(((CWwiseBank)(item)).Bank);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CWwiseBank, ValueDropdownItem> func = default;
			List<CWwiseBank> list = default;
			while (true)
			{
				List<CWwiseBank> list2;
				Func<CWwiseBank, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CWwiseBank x) => new ValueDropdownItem(((CWwiseBank)(x)).Bank + " " + ((CWwiseBank)(x)).DisplayName(), ((CWwiseBank)(x)).Bank));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CWwiseBank>)(list)).Select((Func<CWwiseBank, ValueDropdownItem>)(func));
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

		public CWwiseBank GetOrDefault(string key)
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

		public CWwiseBank Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CWwiseBank>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CWwiseBank)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CWwiseBank>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CWwiseBank)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
