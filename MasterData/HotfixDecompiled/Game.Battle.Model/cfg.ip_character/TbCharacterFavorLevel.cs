namespace cfg.ip_character
{
	public class TbCharacterFavorLevel : TableBase<CCharacterFavorLevel>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterFavorLevel, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterFavorLevel x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CCharacterFavorLevel)(x)).LevelID + " " + ((cfg.ip_character.CCharacterFavorLevel)(x)).DisplayName(), ((cfg.ip_character.CCharacterFavorLevel)(x)).LevelID);
			}
		}

		private readonly Dictionary<int, CCharacterFavorLevel> _dataMap;

		private readonly List<CCharacterFavorLevel> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CCharacterFavorLevel> DataMap => _dataMap;

		public List<CCharacterFavorLevel> DataList => _dataList;

		public CCharacterFavorLevel this[int key] => _dataMap[key];

		public TbCharacterFavorLevel(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1763_default;
			__obf_state_1763_1:
				{
					CCharacterFavorLevel cCharacterFavorLevel = cfg.ip_character.CCharacterFavorLevel.DeserializeCCharacterFavorLevel((ByteBuf)(_buf));
					_dataList.Add(cCharacterFavorLevel);
					_dataMap.Add(((cfg.ip_character.CCharacterFavorLevel)(cCharacterFavorLevel)).LevelID, cCharacterFavorLevel);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0022;
				}
			__obf_state_1763_0:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1763_1;
				}
				return;
			__obf_state_1763_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CCharacterFavorLevel>();
					_dataList = new List<CCharacterFavorLevel>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1763_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CCharacterFavorLevel cCharacterFavorLevel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ip_character.CCharacterFavorLevel)(_dataMap[((cfg.ip_character.CCharacterFavorLevel)(cCharacterFavorLevel)).LevelID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0053;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterFavorLevel = cfg.ip_character.CCharacterFavorLevel.DeserializeCCharacterFavorLevel((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CCharacterFavorLevel>)(this)).AddItem((cfg.ip_character.CCharacterFavorLevel)(cCharacterFavorLevel)))
					{
						num = 3;
						continue;
					}
					goto IL_0053;
				case 1:
					{
						num2 -= 1;
						break;
					}
					IL_0053:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CCharacterFavorLevel item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.ip_character.CCharacterFavorLevel)(item)).LevelID, item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterFavorLevel item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.ip_character.CCharacterFavorLevel)(item)).LevelID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCharacterFavorLevel, ValueDropdownItem> func = default;
			List<CCharacterFavorLevel> list = default;
			while (true)
			{
				List<CCharacterFavorLevel> list2;
				Func<CCharacterFavorLevel, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCharacterFavorLevel x) => new ValueDropdownItem(((cfg.ip_character.CCharacterFavorLevel)(x)).LevelID + " " + ((cfg.ip_character.CCharacterFavorLevel)(x)).DisplayName(), ((cfg.ip_character.CCharacterFavorLevel)(x)).LevelID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.ip_character.CCharacterFavorLevel>)(list)).Select((Func<cfg.ip_character.CCharacterFavorLevel, ValueDropdownItem>)(func));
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

		public CCharacterFavorLevel GetOrDefault(int key)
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

		public CCharacterFavorLevel Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterFavorLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterFavorLevel)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterFavorLevel>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterFavorLevel)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
