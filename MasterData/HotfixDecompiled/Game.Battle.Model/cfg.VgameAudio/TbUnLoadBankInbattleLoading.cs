namespace cfg.VgameAudio
{
	public class TbUnLoadBankInbattleLoading : TableBase<CUnLoadBankInBattlLoading>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CUnLoadBankInBattlLoading, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CUnLoadBankInBattlLoading x)
			{
				return new ValueDropdownItem(((CUnLoadBankInBattlLoading)(x)).Id + " " + ((CUnLoadBankInBattlLoading)(x)).DisplayName(), ((CUnLoadBankInBattlLoading)(x)).Id);
			}
		}

		private readonly Dictionary<int, CUnLoadBankInBattlLoading> _dataMap;

		private readonly List<CUnLoadBankInBattlLoading> _dataList;

		public override string NameSpace => "VgameAudio";

		public Dictionary<int, CUnLoadBankInBattlLoading> DataMap => _dataMap;

		public List<CUnLoadBankInBattlLoading> DataList => _dataList;

		public CUnLoadBankInBattlLoading this[int key] => _dataMap[key];

		public TbUnLoadBankInbattleLoading(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CUnLoadBankInBattlLoading cUnLoadBankInBattlLoading = CUnLoadBankInBattlLoading.DeserializeCUnLoadBankInBattlLoading((ByteBuf)(_buf));
					_dataList.Add(cUnLoadBankInBattlLoading);
					_dataMap.Add(((CUnLoadBankInBattlLoading)(cUnLoadBankInBattlLoading)).Id, cUnLoadBankInBattlLoading);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CUnLoadBankInBattlLoading>();
					_dataList = new List<CUnLoadBankInBattlLoading>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CUnLoadBankInBattlLoading cUnLoadBankInBattlLoading = default;
			int num2 = default;
						goto __obf_state_1505_default;
			__obf_state_1505_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CUnLoadBankInBattlLoading)(_dataMap[((CUnLoadBankInBattlLoading)(cUnLoadBankInBattlLoading)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0064;
			__obf_state_1505_2:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_002d;
			__obf_state_1505_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cUnLoadBankInBattlLoading = CUnLoadBankInBattlLoading.DeserializeCUnLoadBankInBattlLoading((ByteBuf)(_buf));
				if (!((TableBase<CUnLoadBankInBattlLoading>)(this)).AddItem((CUnLoadBankInBattlLoading)(cUnLoadBankInBattlLoading)))
				{
					goto __obf_state_1505_3;
				}
				goto IL_0064;
			__obf_state_1505_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002d;
			__obf_state_1505_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1505_0;
					}
					return;
				}
			IL_0064:
				goto __obf_state_1505_2;
			IL_002d:
				goto __obf_state_1505_1;


		}

		public override bool AddItem(CUnLoadBankInBattlLoading item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CUnLoadBankInBattlLoading)(item)).Id, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CUnLoadBankInBattlLoading item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CUnLoadBankInBattlLoading)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CUnLoadBankInBattlLoading, ValueDropdownItem> func = default;
			List<CUnLoadBankInBattlLoading> list = default;
			while (true)
			{
				List<CUnLoadBankInBattlLoading> list2;
				Func<CUnLoadBankInBattlLoading, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CUnLoadBankInBattlLoading x) => new ValueDropdownItem(((CUnLoadBankInBattlLoading)(x)).Id + " " + ((CUnLoadBankInBattlLoading)(x)).DisplayName(), ((CUnLoadBankInBattlLoading)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CUnLoadBankInBattlLoading>)(list)).Select((Func<CUnLoadBankInBattlLoading, ValueDropdownItem>)(func));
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

		public CUnLoadBankInBattlLoading GetOrDefault(int key)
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

		public CUnLoadBankInBattlLoading Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CUnLoadBankInBattlLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CUnLoadBankInBattlLoading)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CUnLoadBankInBattlLoading>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CUnLoadBankInBattlLoading)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
