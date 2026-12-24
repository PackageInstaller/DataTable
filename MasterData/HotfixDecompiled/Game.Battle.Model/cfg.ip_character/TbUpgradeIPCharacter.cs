namespace cfg.ip_character
{
	public class TbUpgradeIPCharacter : TableBase<CUpgradeIPCharacter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CUpgradeIPCharacter, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CUpgradeIPCharacter x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CUpgradeIPCharacter)(x)).Id.ToString() + " " + ((cfg.ip_character.CUpgradeIPCharacter)(x)).DisplayName(), ((cfg.ip_character.CUpgradeIPCharacter)(x)).Id);
			}
		}

		private readonly Dictionary<IPCharacterEnum, CUpgradeIPCharacter> _dataMap;

		private readonly List<CUpgradeIPCharacter> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<IPCharacterEnum, CUpgradeIPCharacter> DataMap => _dataMap;

		public List<CUpgradeIPCharacter> DataList => _dataList;

		public CUpgradeIPCharacter this[IPCharacterEnum key] => _dataMap[key];

		public TbUpgradeIPCharacter(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CUpgradeIPCharacter cUpgradeIPCharacter = cfg.ip_character.CUpgradeIPCharacter.DeserializeCUpgradeIPCharacter((ByteBuf)(_buf));
					_dataList.Add(cUpgradeIPCharacter);
					_dataMap.Add(((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).Id, cUpgradeIPCharacter);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<IPCharacterEnum, CUpgradeIPCharacter>();
					_dataList = new List<CUpgradeIPCharacter>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CUpgradeIPCharacter cUpgradeIPCharacter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ip_character.CUpgradeIPCharacter)(_dataMap[((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0069;
				case 3:
					num2 -= 1;
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cUpgradeIPCharacter = cfg.ip_character.CUpgradeIPCharacter.DeserializeCUpgradeIPCharacter((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CUpgradeIPCharacter>)(this)).AddItem((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)))
					{
						num = 1;
						continue;
					}
					goto IL_0069;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					{
						if (num2 <= 0)
						{
							return;
						}
						num = 4;
						continue;
					}
					IL_0069:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CUpgradeIPCharacter item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((cfg.ip_character.CUpgradeIPCharacter)(item)).Id, item) ? 1 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CUpgradeIPCharacter item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				case 1:
					_dataMap.Remove(((cfg.ip_character.CUpgradeIPCharacter)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CUpgradeIPCharacter> list = default;
			Func<CUpgradeIPCharacter, ValueDropdownItem> func = default;
			while (true)
			{
				List<CUpgradeIPCharacter> list2;
				Func<CUpgradeIPCharacter, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CUpgradeIPCharacter x) => new ValueDropdownItem(((cfg.ip_character.CUpgradeIPCharacter)(x)).Id.ToString() + " " + ((cfg.ip_character.CUpgradeIPCharacter)(x)).DisplayName(), ((cfg.ip_character.CUpgradeIPCharacter)(x)).Id));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<cfg.ip_character.CUpgradeIPCharacter>)(list)).Select((Func<cfg.ip_character.CUpgradeIPCharacter, ValueDropdownItem>)(func));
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

		public CUpgradeIPCharacter GetOrDefault(IPCharacterEnum key)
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

		public CUpgradeIPCharacter Get(IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CUpgradeIPCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CUpgradeIPCharacter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CUpgradeIPCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CUpgradeIPCharacter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
