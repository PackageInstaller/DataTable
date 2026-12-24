namespace cfg.setting
{
	public class TbClientSetting : TableBase<CClientSetting>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CClientSetting, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CClientSetting x)
			{
				return new ValueDropdownItem(((CClientSetting)(x)).SettingParam + " " + ((CClientSetting)(x)).DisplayName(), ((CClientSetting)(x)).SettingParam);
			}
		}

		private readonly Dictionary<string, CClientSetting> _dataMap;

		private readonly List<CClientSetting> _dataList;

		public override string NameSpace => "setting";

		public Dictionary<string, CClientSetting> DataMap => _dataMap;

		public List<CClientSetting> DataList => _dataList;

		public CClientSetting this[string key] => _dataMap[key];

		public TbClientSetting(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1549_default;
			__obf_state_1549_default:
				base..ctor();
				_dataMap = new Dictionary<string, CClientSetting>();
				_dataList = new List<CClientSetting>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009c;
			__obf_state_1549_0:
				{
					CClientSetting cClientSetting = CClientSetting.DeserializeCClientSetting((ByteBuf)(_buf));
					_dataList.Add(cClientSetting);
					_dataMap.Add(((CClientSetting)(cClientSetting)).SettingParam, cClientSetting);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				}
			__obf_state_1549_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1549_0;
					}
					return;
				}
			IL_009c:
				goto __obf_state_1549_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			CClientSetting cClientSetting = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					num3 -= 1;
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CClientSetting)(_dataMap[((CClientSetting)(cClientSetting)).SettingParam])).ReDeserialize((ByteBuf)(_buf));
					goto IL_008d;
				case 3:
					if (num3 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cClientSetting = CClientSetting.DeserializeCClientSetting((ByteBuf)(_buf));
						if (!((TableBase<CClientSetting>)(this)).AddItem((CClientSetting)(cClientSetting)))
						{
							num = 0;
							continue;
						}
						goto IL_008d;
					}
					IL_008d:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CClientSetting item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CClientSetting)(item)).SettingParam, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CClientSetting item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CClientSetting)(item)).SettingParam);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CClientSetting, ValueDropdownItem> func = default;
			List<CClientSetting> list = default;
			while (true)
			{
				List<CClientSetting> list2;
				Func<CClientSetting, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CClientSetting x) => new ValueDropdownItem(((CClientSetting)(x)).SettingParam + " " + ((CClientSetting)(x)).DisplayName(), ((CClientSetting)(x)).SettingParam));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CClientSetting>)(list)).Select((Func<CClientSetting, ValueDropdownItem>)(func));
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

		public CClientSetting GetOrDefault(string key)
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

		public CClientSetting Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CClientSetting>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CClientSetting)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CClientSetting>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CClientSetting)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
