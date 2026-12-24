namespace cfg.MyIdol
{
	public class TbStreamerInfo : TableBase<CStreamerInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStreamerInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStreamerInfo x)
			{
				return new ValueDropdownItem(((CStreamerInfo)(x)).ID.ToString() + " " + ((CStreamerInfo)(x)).DisplayName(), ((CStreamerInfo)(x)).ID);
			}
		}

		private readonly Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerInfo> _dataMap;

		private readonly List<CStreamerInfo> _dataList;

		public override string NameSpace => "MyIdol";

		public Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerInfo> DataMap => _dataMap;

		public List<CStreamerInfo> DataList => _dataList;

		public CStreamerInfo this[cfg.ip_character.IPCharacterEnum key] => _dataMap[key];

		public TbStreamerInfo(ByteBuf _buf)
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
				default:
					base..ctor();
					_dataMap = new Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerInfo>();
					_dataList = new List<CStreamerInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CStreamerInfo cStreamerInfo = CStreamerInfo.DeserializeCStreamerInfo((ByteBuf)(_buf));
					_dataList.Add(cStreamerInfo);
					_dataMap.Add(((CStreamerInfo)(cStreamerInfo)).ID, cStreamerInfo);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			CStreamerInfo cStreamerInfo = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cStreamerInfo = CStreamerInfo.DeserializeCStreamerInfo((ByteBuf)(_buf));
					if (!((TableBase<CStreamerInfo>)(this)).AddItem((CStreamerInfo)(cStreamerInfo)))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 -= 1;
					goto IL_00bd;
				case 3:
					if (num2 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CStreamerInfo)(_dataMap[((CStreamerInfo)(cStreamerInfo)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_00bd;
					}
					IL_00bd:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CStreamerInfo item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CStreamerInfo)(item)).ID, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStreamerInfo item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CStreamerInfo)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CStreamerInfo, ValueDropdownItem> func = default;
			List<CStreamerInfo> list = default;
			while (true)
			{
				List<CStreamerInfo> list2;
				Func<CStreamerInfo, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CStreamerInfo x) => new ValueDropdownItem(((CStreamerInfo)(x)).ID.ToString() + " " + ((CStreamerInfo)(x)).DisplayName(), ((CStreamerInfo)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CStreamerInfo>)(list)).Select((Func<CStreamerInfo, ValueDropdownItem>)(func));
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

		public CStreamerInfo GetOrDefault(cfg.ip_character.IPCharacterEnum key)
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

		public CStreamerInfo Get(cfg.ip_character.IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStreamerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStreamerInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStreamerInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CStreamerInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
