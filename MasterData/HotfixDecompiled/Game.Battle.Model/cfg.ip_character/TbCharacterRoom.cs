namespace cfg.ip_character
{
	public class TbCharacterRoom : TableBase<CCharacterRoom>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterRoom, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterRoom x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CCharacterRoom)(x)).Id.ToString() + " " + ((cfg.ip_character.CCharacterRoom)(x)).DisplayName(), ((cfg.ip_character.CCharacterRoom)(x)).Id);
			}
		}

		private readonly Dictionary<IPCharacterEnum, CCharacterRoom> _dataMap;

		private readonly List<CCharacterRoom> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<IPCharacterEnum, CCharacterRoom> DataMap => _dataMap;

		public List<CCharacterRoom> DataList => _dataList;

		public CCharacterRoom this[IPCharacterEnum key] => _dataMap[key];

		public TbCharacterRoom(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CCharacterRoom cCharacterRoom = cfg.ip_character.CCharacterRoom.DeserializeCCharacterRoom((ByteBuf)(_buf));
					_dataList.Add(cCharacterRoom);
					_dataMap.Add(((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).Id, cCharacterRoom);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<IPCharacterEnum, CCharacterRoom>();
					_dataList = new List<CCharacterRoom>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CCharacterRoom cCharacterRoom = default;
						goto __obf_state_1766_default;
			__obf_state_1766_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00aa;
			__obf_state_1766_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1766_1;
			__obf_state_1766_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCharacterRoom = cfg.ip_character.CCharacterRoom.DeserializeCCharacterRoom((ByteBuf)(_buf));
				if (!((TableBase<cfg.ip_character.CCharacterRoom>)(this)).AddItem((cfg.ip_character.CCharacterRoom)(cCharacterRoom)))
				{
					goto __obf_state_1766_4;
				}
				goto IL_0073;
			__obf_state_1766_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.ip_character.CCharacterRoom)(_dataMap[((cfg.ip_character.CCharacterRoom)(cCharacterRoom)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0073;
			__obf_state_1766_3:
				{
					num2 -= 1;
					goto IL_00aa;
				}
			IL_0073:
				goto __obf_state_1766_3;
			IL_00aa:
				goto __obf_state_1766_0;


		}

		public override bool AddItem(CCharacterRoom item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.ip_character.CCharacterRoom)(item)).Id, item)) ? 2 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterRoom item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((cfg.ip_character.CCharacterRoom)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCharacterRoom, ValueDropdownItem> func = default;
			List<CCharacterRoom> list = default;
			while (true)
			{
				List<CCharacterRoom> list2;
				Func<CCharacterRoom, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterRoom x) => new ValueDropdownItem(((cfg.ip_character.CCharacterRoom)(x)).Id.ToString() + " " + ((cfg.ip_character.CCharacterRoom)(x)).DisplayName(), ((cfg.ip_character.CCharacterRoom)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.ip_character.CCharacterRoom>)(list)).Select((Func<cfg.ip_character.CCharacterRoom, ValueDropdownItem>)(func));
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

		public CCharacterRoom GetOrDefault(IPCharacterEnum key)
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

		public CCharacterRoom Get(IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterRoom>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterRoom)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterRoom>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterRoom)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
