namespace cfg.ServerConfig
{
	public class TbAuditServerInfo : TableBase<CAuditServerInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAuditServerInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAuditServerInfo x)
			{
				return new ValueDropdownItem(((CAuditServerInfo)(x)).ID + " " + ((CAuditServerInfo)(x)).DisplayName(), ((CAuditServerInfo)(x)).ID);
			}
		}

		private readonly Dictionary<int, CAuditServerInfo> _dataMap;

		private readonly List<CAuditServerInfo> _dataList;

		public override string NameSpace => "ServerConfig";

		public Dictionary<int, CAuditServerInfo> DataMap => _dataMap;

		public List<CAuditServerInfo> DataList => _dataList;

		public CAuditServerInfo this[int key] => _dataMap[key];

		public TbAuditServerInfo(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CAuditServerInfo cAuditServerInfo = CAuditServerInfo.DeserializeCAuditServerInfo((ByteBuf)(_buf));
					_dataList.Add(cAuditServerInfo);
					_dataMap.Add(((CAuditServerInfo)(cAuditServerInfo)).ID, cAuditServerInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CAuditServerInfo>();
					_dataList = new List<CAuditServerInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CAuditServerInfo cAuditServerInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CAuditServerInfo)(_dataMap[((CAuditServerInfo)(cAuditServerInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cAuditServerInfo = CAuditServerInfo.DeserializeCAuditServerInfo((ByteBuf)(_buf));
					if (!((TableBase<CAuditServerInfo>)(this)).AddItem((CAuditServerInfo)(cAuditServerInfo)))
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00ce;
				case 3:
					num2 -= 1;
					goto IL_00ce;
				case 0:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00ce:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CAuditServerInfo item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CAuditServerInfo)(item)).ID, item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAuditServerInfo item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CAuditServerInfo)(item)).ID);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CAuditServerInfo> list = default;
			Func<CAuditServerInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAuditServerInfo> list2;
				Func<CAuditServerInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CAuditServerInfo x) => new ValueDropdownItem(((CAuditServerInfo)(x)).ID + " " + ((CAuditServerInfo)(x)).DisplayName(), ((CAuditServerInfo)(x)).ID));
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
						return ((IEnumerable<CAuditServerInfo>)(list)).Select((Func<CAuditServerInfo, ValueDropdownItem>)(func));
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

		public CAuditServerInfo GetOrDefault(int key)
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

		public CAuditServerInfo Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAuditServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAuditServerInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAuditServerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAuditServerInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
