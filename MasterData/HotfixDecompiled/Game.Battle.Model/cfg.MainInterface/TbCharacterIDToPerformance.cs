namespace cfg.MainInterface
{
	public class TbCharacterIDToPerformance : TableBase<CCharacterIDToPerformance>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterIDToPerformance, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterIDToPerformance x)
			{
				return new ValueDropdownItem(((CCharacterIDToPerformance)(x)).CharacterId + " " + ((CCharacterIDToPerformance)(x)).DisplayName(), ((CCharacterIDToPerformance)(x)).CharacterId);
			}
		}

		private readonly Dictionary<int, CCharacterIDToPerformance> _dataMap;

		private readonly List<CCharacterIDToPerformance> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<int, CCharacterIDToPerformance> DataMap => _dataMap;

		public List<CCharacterIDToPerformance> DataList => _dataList;

		public CCharacterIDToPerformance this[int key] => _dataMap[key];

		public TbCharacterIDToPerformance(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1813_default;
			__obf_state_1813_2:
				if (num2 > 0)
				{
					goto __obf_state_1813_0;
				}
				return;
			__obf_state_1813_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCharacterIDToPerformance>();
				_dataList = new List<CCharacterIDToPerformance>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1813_0:
				{
					CCharacterIDToPerformance cCharacterIDToPerformance = CCharacterIDToPerformance.DeserializeCCharacterIDToPerformance((ByteBuf)(_buf));
					_dataList.Add(cCharacterIDToPerformance);
					_dataMap.Add(((CCharacterIDToPerformance)(cCharacterIDToPerformance)).CharacterId, cCharacterIDToPerformance);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1813_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCharacterIDToPerformance cCharacterIDToPerformance = default;
						goto __obf_state_1814_default;
			__obf_state_1814_3:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00d4;
			__obf_state_1814_1:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1814_2;
			__obf_state_1814_4:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CCharacterIDToPerformance)(_dataMap[((CCharacterIDToPerformance)(cCharacterIDToPerformance)).CharacterId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00be;
			__obf_state_1814_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00d4;
			__obf_state_1814_2:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterIDToPerformance = CCharacterIDToPerformance.DeserializeCCharacterIDToPerformance((ByteBuf)(_buf));
					if (!((TableBase<CCharacterIDToPerformance>)(this)).AddItem((CCharacterIDToPerformance)(cCharacterIDToPerformance)))
					{
						goto __obf_state_1814_4;
					}
					goto IL_00be;
				}
			IL_00be:
				goto __obf_state_1814_3;
			IL_00d4:
				goto __obf_state_1814_1;


		}

		public override bool AddItem(CCharacterIDToPerformance item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CCharacterIDToPerformance)(item)).CharacterId, item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterIDToPerformance item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CCharacterIDToPerformance)(item)).CharacterId);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCharacterIDToPerformance> list = default;
			Func<CCharacterIDToPerformance, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterIDToPerformance> list2;
				Func<CCharacterIDToPerformance, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterIDToPerformance x) => new ValueDropdownItem(((CCharacterIDToPerformance)(x)).CharacterId + " " + ((CCharacterIDToPerformance)(x)).DisplayName(), ((CCharacterIDToPerformance)(x)).CharacterId));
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
						return ((IEnumerable<CCharacterIDToPerformance>)(list)).Select((Func<CCharacterIDToPerformance, ValueDropdownItem>)(func));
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

		public CCharacterIDToPerformance GetOrDefault(int key)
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

		public CCharacterIDToPerformance Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterIDToPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterIDToPerformance)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterIDToPerformance>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterIDToPerformance)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
