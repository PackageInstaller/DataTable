namespace cfg.sound
{
	public class TbSoundEvent : TableBase<CEventInfo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEventInfo, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEventInfo x)
			{
				return new ValueDropdownItem(((CEventInfo)(x)).Event + " " + ((CEventInfo)(x)).DisplayName(), ((CEventInfo)(x)).Event);
			}
		}

		private readonly Dictionary<string, CEventInfo> _dataMap;

		private readonly List<CEventInfo> _dataList;

		public override string NameSpace => "sound";

		public Dictionary<string, CEventInfo> DataMap => _dataMap;

		public List<CEventInfo> DataList => _dataList;

		public CEventInfo this[string key] => _dataMap[key];

		public TbSoundEvent(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CEventInfo cEventInfo = CEventInfo.DeserializeCEventInfo((ByteBuf)(_buf));
					_dataList.Add(cEventInfo);
					_dataMap.Add(((CEventInfo)(cEventInfo)).Event, cEventInfo);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<string, CEventInfo>();
					_dataList = new List<CEventInfo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CEventInfo cEventInfo = default;
			int num2 = default;
						goto __obf_state_1547_default;
			__obf_state_1547_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEventInfo)(_dataMap[((CEventInfo)(cEventInfo)).Event])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002a;
			__obf_state_1547_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1547_4:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_1547_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEventInfo = CEventInfo.DeserializeCEventInfo((ByteBuf)(_buf));
				if (!((TableBase<CEventInfo>)(this)).AddItem((CEventInfo)(cEventInfo)))
				{
					goto __obf_state_1547_3;
				}
				goto IL_002a;
			__obf_state_1547_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1547_0;
					}
					return;
				}
			IL_002a:
				goto __obf_state_1547_4;
			IL_0022:
				goto __obf_state_1547_2;


		}

		public override bool AddItem(CEventInfo item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CEventInfo)(item)).Event, item) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEventInfo item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((CEventInfo)(item)).Event);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			int num = 1;
			List<CEventInfo> list = default;
			Func<CEventInfo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEventInfo> list2;
				Func<CEventInfo, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEventInfo x) => new ValueDropdownItem(((CEventInfo)(x)).Event + " " + ((CEventInfo)(x)).DisplayName(), ((CEventInfo)(x)).Event));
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
				case 0:
					{
						return ((IEnumerable<CEventInfo>)(list)).Select((Func<CEventInfo, ValueDropdownItem>)(func));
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

		public CEventInfo GetOrDefault(string key)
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

		public CEventInfo Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEventInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEventInfo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEventInfo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEventInfo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
