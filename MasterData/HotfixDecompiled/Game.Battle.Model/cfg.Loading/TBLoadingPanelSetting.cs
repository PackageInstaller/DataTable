namespace cfg.Loading
{
	public class TBLoadingPanelSetting : TableBase<CLoadingPanelSetting>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CLoadingPanelSetting, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CLoadingPanelSetting x)
			{
				return new ValueDropdownItem(((CLoadingPanelSetting)(x)).LoadingPanelName + " " + ((CLoadingPanelSetting)(x)).DisplayName(), ((CLoadingPanelSetting)(x)).LoadingPanelName);
			}
		}

		private readonly Dictionary<string, CLoadingPanelSetting> _dataMap;

		private readonly List<CLoadingPanelSetting> _dataList;

		public override string NameSpace => "Loading";

		public Dictionary<string, CLoadingPanelSetting> DataMap => _dataMap;

		public List<CLoadingPanelSetting> DataList => _dataList;

		public CLoadingPanelSetting this[string key] => _dataMap[key];

		public TBLoadingPanelSetting(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CLoadingPanelSetting cLoadingPanelSetting = CLoadingPanelSetting.DeserializeCLoadingPanelSetting((ByteBuf)(_buf));
					_dataList.Add(cLoadingPanelSetting);
					_dataMap.Add(((CLoadingPanelSetting)(cLoadingPanelSetting)).LoadingPanelName, cLoadingPanelSetting);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<string, CLoadingPanelSetting>();
					_dataList = new List<CLoadingPanelSetting>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CLoadingPanelSetting cLoadingPanelSetting = default;
			int num2 = default;
						goto __obf_state_1622_default;
			__obf_state_1622_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CLoadingPanelSetting)(_dataMap[((CLoadingPanelSetting)(cLoadingPanelSetting)).LoadingPanelName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0090;
			__obf_state_1622_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0035;
			__obf_state_1622_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cLoadingPanelSetting = CLoadingPanelSetting.DeserializeCLoadingPanelSetting((ByteBuf)(_buf));
				if (!((TableBase<CLoadingPanelSetting>)(this)).AddItem((CLoadingPanelSetting)(cLoadingPanelSetting)))
				{
					goto __obf_state_1622_4;
				}
				goto IL_0090;
			__obf_state_1622_3:
				if (num2 > 0)
				{
					goto __obf_state_1622_0;
				}
				return;
			__obf_state_1622_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0035;
				}
			IL_0090:
				goto __obf_state_1622_2;
			IL_0035:
				goto __obf_state_1622_3;


		}

		public override bool AddItem(CLoadingPanelSetting item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((CLoadingPanelSetting)(item)).LoadingPanelName, item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CLoadingPanelSetting item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CLoadingPanelSetting)(item)).LoadingPanelName);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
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
			Func<CLoadingPanelSetting, ValueDropdownItem> func = default;
			List<CLoadingPanelSetting> list = default;
			while (true)
			{
				List<CLoadingPanelSetting> list2;
				Func<CLoadingPanelSetting, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CLoadingPanelSetting x) => new ValueDropdownItem(((CLoadingPanelSetting)(x)).LoadingPanelName + " " + ((CLoadingPanelSetting)(x)).DisplayName(), ((CLoadingPanelSetting)(x)).LoadingPanelName));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CLoadingPanelSetting>)(list)).Select((Func<CLoadingPanelSetting, ValueDropdownItem>)(func));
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

		public CLoadingPanelSetting GetOrDefault(string key)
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

		public CLoadingPanelSetting Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CLoadingPanelSetting>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CLoadingPanelSetting)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CLoadingPanelSetting>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CLoadingPanelSetting)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
