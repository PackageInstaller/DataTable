namespace cfg.ServerConfig
{
	public class TbPubServerInfo : TableBase<CPubServerInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPubServerInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPubServerInfo x)
			{
				return new ValueDropdownItem(((CPubServerInfo)(x)).ID + " " + ((CPubServerInfo)(x)).DisplayName(), ((CPubServerInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CPubServerInfo> _dataMap;

		private readonly List<CPubServerInfo> _dataList;

		public override string NameSpace => "ServerConfig";

		public Dictionary<int, CPubServerInfo> DataMap => _dataMap;

		public List<CPubServerInfo> DataList => _dataList;

		public CPubServerInfo this[int key] => _dataMap[key];

		public TbPubServerInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1552_default;
			__obf_state_1552_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPubServerInfo>();
				_dataList = new List<CPubServerInfo>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a5;
			__obf_state_1552_0:
				{
					CPubServerInfo cPubServerInfo = CPubServerInfo.DeserializeCPubServerInfo((ByteBuf)(_buf));
					_dataList.Add(cPubServerInfo);
					_dataMap.Add(((CPubServerInfo)(cPubServerInfo)).ID, cPubServerInfo);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a5;
				}
			__obf_state_1552_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1552_0;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_1552_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CPubServerInfo cPubServerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 -= 1;
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cPubServerInfo = CPubServerInfo.DeserializeCPubServerInfo((ByteBuf)(_buf));
					if (!((TableBase<CPubServerInfo>)(this)).AddItem((CPubServerInfo)(cPubServerInfo)))
					{
						num = 1;
						continue;
					}
					goto IL_00c0;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CPubServerInfo)(_dataMap[((CPubServerInfo)(cPubServerInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c0;
				case 4:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00c0:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CPubServerInfo item)
		{
			int num = ((item != null) ? 3 : 0);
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
					num = ((!_dataMap.TryAdd(((CPubServerInfo)(item)).ID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPubServerInfo item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CPubServerInfo)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CPubServerInfo> list = default;
			Func<CPubServerInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPubServerInfo> list2;
				Func<CPubServerInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CPubServerInfo x) => new ValueDropdownItem(((CPubServerInfo)(x)).ID + " " + ((CPubServerInfo)(x)).DisplayName(), ((CPubServerInfo)(x)).ID));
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
						return ((IEnumerable<CPubServerInfo>)(list)).Select((Func<CPubServerInfo, ValueDropdownItem>)(func));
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

		public CPubServerInfo GetOrDefault(int key)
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

		public CPubServerInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPubServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPubServerInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPubServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPubServerInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
