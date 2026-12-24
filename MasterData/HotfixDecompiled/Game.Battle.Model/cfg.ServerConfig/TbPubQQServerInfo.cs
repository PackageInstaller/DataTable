namespace cfg.ServerConfig
{
	public class TbPubQQServerInfo : TableBase<CPubQQServerInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPubQQServerInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPubQQServerInfo x)
			{
				return new ValueDropdownItem(((CPubQQServerInfo)(x)).ID + " " + ((CPubQQServerInfo)(x)).DisplayName(), ((CPubQQServerInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CPubQQServerInfo> _dataMap;

		private readonly List<CPubQQServerInfo> _dataList;

		public override string NameSpace => "ServerConfig";

		public Dictionary<int, CPubQQServerInfo> DataMap => _dataMap;

		public List<CPubQQServerInfo> DataList => _dataList;

		public CPubQQServerInfo this[int key] => _dataMap[key];

		public TbPubQQServerInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1550_default;
			__obf_state_1550_2:
				{
					CPubQQServerInfo cPubQQServerInfo = CPubQQServerInfo.DeserializeCPubQQServerInfo((ByteBuf)(_buf));
					_dataList.Add(cPubQQServerInfo);
					_dataMap.Add(((CPubQQServerInfo)(cPubQQServerInfo)).ID, cPubQQServerInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_006a;
				}
			__obf_state_1550_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPubQQServerInfo>();
				_dataList = new List<CPubQQServerInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006a;
			__obf_state_1550_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1550_2;
					}
					return;
				}
			IL_006a:
				goto __obf_state_1550_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CPubQQServerInfo cPubQQServerInfo = default;
			int num2 = default;
						goto __obf_state_1551_default;
			__obf_state_1551_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CPubQQServerInfo)(_dataMap[((CPubQQServerInfo)(cPubQQServerInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1551_3:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1551_4;
			__obf_state_1551_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1551_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPubQQServerInfo = CPubQQServerInfo.DeserializeCPubQQServerInfo((ByteBuf)(_buf));
				if (!((TableBase<CPubQQServerInfo>)(this)).AddItem((CPubQQServerInfo)(cPubQQServerInfo)))
				{
					goto __obf_state_1551_2;
				}
				goto IL_0022;
			__obf_state_1551_1:
				{
					num2 -= 1;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_1551_3;
			IL_0022:
				goto __obf_state_1551_1;


		}

		public override bool AddItem(CPubQQServerInfo item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CPubQQServerInfo)(item)).ID, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPubQQServerInfo item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CPubQQServerInfo)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CPubQQServerInfo> list = default;
			Func<CPubQQServerInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPubQQServerInfo> list2;
				Func<CPubQQServerInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CPubQQServerInfo x) => new ValueDropdownItem(((CPubQQServerInfo)(x)).ID + " " + ((CPubQQServerInfo)(x)).DisplayName(), ((CPubQQServerInfo)(x)).ID));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<CPubQQServerInfo>)(list)).Select((Func<CPubQQServerInfo, ValueDropdownItem>)(func));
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

		public CPubQQServerInfo GetOrDefault(int key)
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

		public CPubQQServerInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPubQQServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPubQQServerInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPubQQServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPubQQServerInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
