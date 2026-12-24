namespace cfg.ServerConfig
{
	public class TbServerInfo : TableBase<CServerInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CServerInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CServerInfo x)
			{
				return new ValueDropdownItem(((CServerInfo)(x)).ID + " " + ((CServerInfo)(x)).DisplayName(), ((CServerInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CServerInfo> _dataMap;

		private readonly List<CServerInfo> _dataList;

		public override string NameSpace => "ServerConfig";

		public Dictionary<int, CServerInfo> DataMap => _dataMap;

		public List<CServerInfo> DataList => _dataList;

		public CServerInfo this[int key] => _dataMap[key];

		public TbServerInfo(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CServerInfo cServerInfo = CServerInfo.DeserializeCServerInfo((ByteBuf)(_buf));
					_dataList.Add(cServerInfo);
					_dataMap.Add(((CServerInfo)(cServerInfo)).ID, cServerInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CServerInfo>();
					_dataList = new List<CServerInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CServerInfo cServerInfo = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cServerInfo = CServerInfo.DeserializeCServerInfo((ByteBuf)(_buf));
					if (!((TableBase<CServerInfo>)(this)).AddItem((CServerInfo)(cServerInfo)))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CServerInfo)(_dataMap[((CServerInfo)(cServerInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 0:
					num2 -= 1;
					goto IL_00ad;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_00ad;
					}
					IL_00ad:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CServerInfo item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CServerInfo)(item)).ID, item) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CServerInfo item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CServerInfo)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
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
			Func<CServerInfo, ValueDropdownItem> func = default;
			List<CServerInfo> list = default;
			while (true)
			{
				List<CServerInfo> list2;
				Func<CServerInfo, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CServerInfo x) => new ValueDropdownItem(((CServerInfo)(x)).ID + " " + ((CServerInfo)(x)).DisplayName(), ((CServerInfo)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CServerInfo>)(list)).Select((Func<CServerInfo, ValueDropdownItem>)(func));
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

		public CServerInfo GetOrDefault(int key)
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

		public CServerInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CServerInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CServerInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
