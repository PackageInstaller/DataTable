namespace cfg.VgameAudio
{
	public class TbUnLoadBankInLobby : TableBase<CUnLoadBankInLobby>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CUnLoadBankInLobby, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CUnLoadBankInLobby x)
			{
				return new ValueDropdownItem(((CUnLoadBankInLobby)(x)).Id + " " + ((CUnLoadBankInLobby)(x)).DisplayName(), ((CUnLoadBankInLobby)(x)).Id);
			}
		}

		private readonly Dictionary<int, CUnLoadBankInLobby> _dataMap;

		private readonly List<CUnLoadBankInLobby> _dataList;

		public override string NameSpace => "VgameAudio";

		public Dictionary<int, CUnLoadBankInLobby> DataMap => _dataMap;

		public List<CUnLoadBankInLobby> DataList => _dataList;

		public CUnLoadBankInLobby this[int key] => _dataMap[key];

		public TbUnLoadBankInLobby(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1506_default;
			__obf_state_1506_default:
				base..ctor();
				_dataMap = new Dictionary<int, CUnLoadBankInLobby>();
				_dataList = new List<CUnLoadBankInLobby>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1506_1:
				{
					CUnLoadBankInLobby cUnLoadBankInLobby = CUnLoadBankInLobby.DeserializeCUnLoadBankInLobby((ByteBuf)(_buf));
					_dataList.Add(cUnLoadBankInLobby);
					_dataMap.Add(((CUnLoadBankInLobby)(cUnLoadBankInLobby)).Id, cUnLoadBankInLobby);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1506_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1506_1;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1506_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CUnLoadBankInLobby cUnLoadBankInLobby = default;
			int num2 = default;
						goto __obf_state_1507_default;
			__obf_state_1507_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CUnLoadBankInLobby)(_dataMap[((CUnLoadBankInLobby)(cUnLoadBankInLobby)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0025;
			__obf_state_1507_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cUnLoadBankInLobby = CUnLoadBankInLobby.DeserializeCUnLoadBankInLobby((ByteBuf)(_buf));
				if (!((TableBase<CUnLoadBankInLobby>)(this)).AddItem((CUnLoadBankInLobby)(cUnLoadBankInLobby)))
				{
					goto __obf_state_1507_2;
				}
				goto IL_0025;
			__obf_state_1507_1:
				if (num2 > 0)
				{
					goto __obf_state_1507_0;
				}
				return;
			__obf_state_1507_4:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0035;
			__obf_state_1507_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_1507_1;
			IL_0025:
				goto __obf_state_1507_4;


		}

		public override bool AddItem(CUnLoadBankInLobby item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = (_dataMap.TryAdd(((CUnLoadBankInLobby)(item)).Id, item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CUnLoadBankInLobby item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CUnLoadBankInLobby)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CUnLoadBankInLobby, ValueDropdownItem> func = default;
			List<CUnLoadBankInLobby> list = default;
			while (true)
			{
				List<CUnLoadBankInLobby> list2;
				Func<CUnLoadBankInLobby, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CUnLoadBankInLobby x) => new ValueDropdownItem(((CUnLoadBankInLobby)(x)).Id + " " + ((CUnLoadBankInLobby)(x)).DisplayName(), ((CUnLoadBankInLobby)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CUnLoadBankInLobby>)(list)).Select((Func<CUnLoadBankInLobby, ValueDropdownItem>)(func));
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

		public CUnLoadBankInLobby GetOrDefault(int key)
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

		public CUnLoadBankInLobby Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CUnLoadBankInLobby>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CUnLoadBankInLobby)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CUnLoadBankInLobby>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CUnLoadBankInLobby)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
