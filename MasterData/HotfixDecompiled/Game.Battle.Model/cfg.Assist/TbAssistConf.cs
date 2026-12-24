namespace cfg.Assist
{
	public class TbAssistConf : TableBase<CAssistConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAssistConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CAssistConf x)
			{
				return new ValueDropdownItem(((cfg.Assist.CAssistConf)(x)).CardId + " " + ((cfg.Assist.CAssistConf)(x)).DisplayName(), ((cfg.Assist.CAssistConf)(x)).CardId);
			}
		}

		private readonly Dictionary<int, CAssistConf> _dataMap;

		private readonly List<CAssistConf> _dataList;

		public override string NameSpace => "Assist";

		public Dictionary<int, CAssistConf> DataMap => _dataMap;

		public List<CAssistConf> DataList => _dataList;

		public CAssistConf this[int key] => _dataMap[key];

		public TbAssistConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1742_default;
			__obf_state_1742_1:
				{
					CAssistConf cAssistConf = cfg.Assist.CAssistConf.DeserializeCAssistConf((ByteBuf)(_buf));
					_dataList.Add(cAssistConf);
					_dataMap.Add(((cfg.Assist.CAssistConf)(cAssistConf)).CardId, cAssistConf);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				}
			__obf_state_1742_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1742_1;
			__obf_state_1742_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CAssistConf>();
					_dataList = new List<CAssistConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009c;
				}
			IL_009c:
				goto __obf_state_1742_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			CAssistConf cAssistConf = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Assist.CAssistConf)(_dataMap[((cfg.Assist.CAssistConf)(cAssistConf)).CardId])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0051;
				case 0:
					num3 -= 1;
					goto IL_0051;
				case 4:
					if (num3 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cAssistConf = cfg.Assist.CAssistConf.DeserializeCAssistConf((ByteBuf)(_buf));
						if (!((TableBase<cfg.Assist.CAssistConf>)(this)).AddItem((cfg.Assist.CAssistConf)(cAssistConf)))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0051:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CAssistConf item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Assist.CAssistConf)(item)).CardId, item)) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CAssistConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((cfg.Assist.CAssistConf)(item)).CardId);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CAssistConf, ValueDropdownItem> func = default;
			List<CAssistConf> list = default;
			while (true)
			{
				List<CAssistConf> list2;
				Func<CAssistConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CAssistConf x) => new ValueDropdownItem(((cfg.Assist.CAssistConf)(x)).CardId + " " + ((cfg.Assist.CAssistConf)(x)).DisplayName(), ((cfg.Assist.CAssistConf)(x)).CardId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.Assist.CAssistConf>)(list)).Select((Func<cfg.Assist.CAssistConf, ValueDropdownItem>)(func));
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

		public CAssistConf GetOrDefault(int key)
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

		public CAssistConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAssistConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAssistConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Assist.CAssistConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
