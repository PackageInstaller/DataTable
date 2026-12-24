namespace cfg.ip_character
{
	public class TBIPCharacterCycle : TableBase<CIPCharacterCycle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CIPCharacterCycle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CIPCharacterCycle x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CIPCharacterCycle)(x)).Id + " " + ((cfg.ip_character.CIPCharacterCycle)(x)).DisplayName(), ((cfg.ip_character.CIPCharacterCycle)(x)).Id);
			}
		}

		private readonly Dictionary<int, CIPCharacterCycle> _dataMap;

		private readonly List<CIPCharacterCycle> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CIPCharacterCycle> DataMap => _dataMap;

		public List<CIPCharacterCycle> DataList => _dataList;

		public CIPCharacterCycle this[int key] => _dataMap[key];

		public TBIPCharacterCycle(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1770_default;
			__obf_state_1770_0:
				{
					CIPCharacterCycle cIPCharacterCycle = cfg.ip_character.CIPCharacterCycle.DeserializeCIPCharacterCycle((ByteBuf)(_buf));
					_dataList.Add(cIPCharacterCycle);
					_dataMap.Add(((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)).Id, cIPCharacterCycle);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1770_default:
				base..ctor();
				_dataMap = new Dictionary<int, CIPCharacterCycle>();
				_dataList = new List<CIPCharacterCycle>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1770_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1770_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1770_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CIPCharacterCycle cIPCharacterCycle = default;
			int num3 = default;
						goto __obf_state_1771_default;
			__obf_state_1771_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cIPCharacterCycle = cfg.ip_character.CIPCharacterCycle.DeserializeCIPCharacterCycle((ByteBuf)(_buf));
				if (!((TableBase<cfg.ip_character.CIPCharacterCycle>)(this)).AddItem((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)))
				{
					goto __obf_state_1771_4;
				}
				goto IL_0083;
			__obf_state_1771_1:
				num3 -= 1;
				goto IL_007b;
			__obf_state_1771_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_007b;
			__obf_state_1771_0:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1771_3;
				}
				return;
			__obf_state_1771_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.ip_character.CIPCharacterCycle)(_dataMap[((cfg.ip_character.CIPCharacterCycle)(cIPCharacterCycle)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_1771_1;
			IL_007b:
				goto __obf_state_1771_0;


		}

		public override bool AddItem(CIPCharacterCycle item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.ip_character.CIPCharacterCycle)(item)).Id, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CIPCharacterCycle item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.ip_character.CIPCharacterCycle)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CIPCharacterCycle> list = default;
			Func<CIPCharacterCycle, ValueDropdownItem> func = default;
			while (true)
			{
				List<CIPCharacterCycle> list2;
				Func<CIPCharacterCycle, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CIPCharacterCycle x) => new ValueDropdownItem(((cfg.ip_character.CIPCharacterCycle)(x)).Id + " " + ((cfg.ip_character.CIPCharacterCycle)(x)).DisplayName(), ((cfg.ip_character.CIPCharacterCycle)(x)).Id));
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
						return ((IEnumerable<cfg.ip_character.CIPCharacterCycle>)(list)).Select((Func<cfg.ip_character.CIPCharacterCycle, ValueDropdownItem>)(func));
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

		public CIPCharacterCycle GetOrDefault(int key)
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

		public CIPCharacterCycle Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CIPCharacterCycle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CIPCharacterCycle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CIPCharacterCycle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CIPCharacterCycle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
