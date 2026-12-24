namespace cfg.character
{
	public class TbCharacter : TableBase<cfg.unit.CUnit>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacter, bool> <>9__1_0;

			public static Func<cfg.unit.CUnit, bool> <>9__6_0;

			public static Func<cfg.unit.CUnit, bool> <>9__8_0;

			public static Func<cfg.unit.CUnit, bool> <>9__10_0;

			public static Func<cfg.unit.CUnit, ValueDropdownItem> <>9__19_0;

			internal bool <GetBattleCharacters>b__1_0(CCharacter x)
			{
				return ((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(x)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000));
			}

			internal bool <GetCCharacters>b__6_0(cfg.unit.CUnit x)
			{
				return x is CCharacter;
			}

			internal bool <GetCStoryItems>b__8_0(cfg.unit.CUnit x)
			{
				return x is CStoryItem;
			}

			internal bool <GetCNpcCharacters>b__10_0(cfg.unit.CUnit x)
			{
				return x is CNpcCharacter;
			}

			internal ValueDropdownItem <RefTbDropDown>b__19_0(cfg.unit.CUnit x)
			{
				return new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.unit.CUnit)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public CCharacter character;

			public cfg.dialogue.AvatarType avatarType;

			internal bool <GetAvatarCharacterId>b__0(CCharacter x)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((cfg.character.CCharacter)(x)).AvatarType == avatarType;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((((cfg.character.CCharacter)(x)).IpId != ((cfg.character.CCharacter)(character)).IpId) ? 0 : 2);
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_1
		{
			public CNpcCharacter npcCharacter;

			public <>c__DisplayClass4_0 CS$<>8__locals1;

			internal bool <GetAvatarCharacterId>b__1(CNpcCharacter x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((cfg.character.CNpcCharacter)(x)).AvatarType == CS$<>8__locals1.avatarType;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((cfg.character.CNpcCharacter)(x)).IpId != ((cfg.character.CNpcCharacter)(npcCharacter)).IpId) ? 1 : 2);
				}
			}
		}

		private List<cfg.unit.CUnit> _battleUnits;

		private List<CCharacter> _CCharacterUnits;

		private List<CStoryItem> _CStoryItemUnits;

		private List<CNpcCharacter> _CNpcCharacterUnits;

		private readonly Dictionary<int, cfg.unit.CUnit> _dataMap;

		private readonly List<cfg.unit.CUnit> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, cfg.unit.CUnit> DataMap => _dataMap;

		public List<cfg.unit.CUnit> DataList => _dataList;

		public cfg.unit.CUnit this[int key] => _dataMap[key];

		public List<cfg.unit.CUnit> GetBattleCharacters()
		{
			int num = 4;
			TbCharacter tbCharacter = default;
			List<CCharacter> list = default;
			Func<CCharacter, bool> func = default;
			while (true)
			{
				TbCharacter tbCharacter2;
				List<CCharacter> list2;
				Func<CCharacter, bool> func2;
				switch (num)
				{
				case 3:
					tbCharacter2 = tbCharacter;
					list2 = list;
					func2 = (<>c.<>9__1_0 = (CCharacter x) => ((IEnumerable<cfg.character.ECharacterTag>)(((cfg.character.CCharacter)(x)).CharacterTags)).Contains((cfg.character.ECharacterTag)(90000000)));
					goto IL_00f9;
				case 0:
					tbCharacter._battleUnits = ((IEnumerable<cfg.unit.CUnit>)(((IEnumerable)(((IEnumerable<cfg.character.CCharacter>)(list)).Where((Func<cfg.character.CCharacter, bool>)(func)))).Cast<cfg.unit.CUnit>())).ToList();
					_battleUnits.AddRange(((TbPuppet)(((Tables)(CfgManager.tables)).TbPuppet)).DataList);
					return _battleUnits;
				case 2:
					tbCharacter2 = this;
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters();
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						tbCharacter = tbCharacter2;
						num = 3;
						break;
					}
					goto IL_00f9;
				default:
					num = ((_battleUnits != null) ? 1 : 2);
					break;
				case 1:
					{
						return _battleUnits;
					}
					IL_00f9:
					func = func2;
					list = list2;
					tbCharacter = tbCharacter2;
					num = 0;
					break;
				}
			}
		}

		public CCharacter GetCharacterById(int characterId)
		{
			int num = 0;
			cfg.unit.CUnit cUnit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return cUnit as CCharacter;
				case 1:
					if (cUnit is CCharacter)
					{
						num = 2;
						continue;
					}
					return null;
				}
				cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId));
				if (cUnit != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public T GetCharacterById<T>(int characterId) where T : cfg.unit.CUnit
		{
			cfg.unit.CUnit cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId));
			if (cUnit == null || !(cUnit is T))
			{
				return null;
			}
			return cUnit as T;
		}

		public int GetAvatarCharacterId(int characterId, cfg.dialogue.AvatarType avatarType)
		{
			int num = 2;
			<>c__DisplayClass4_0 obj2 = default;
			cfg.unit.CUnit cUnit = default;
			CNpcCharacter cNpcCharacter = default;
			<>c__DisplayClass4_1 obj = default;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj2 = new <>c__DisplayClass4_0();
					obj2.avatarType = avatarType;
					cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterId));
					obj2.character = cUnit as CCharacter;
					num = ((obj2.character != null) ? 0 : 5);
					break;
				case 1:
					cNpcCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCNpcCharacters().Find(obj.<GetAvatarCharacterId>b__1);
					if (cNpcCharacter != null)
					{
						num = 3;
						break;
					}
					goto IL_0165;
				case 3:
					return ((cfg.unit.CUnit)(cNpcCharacter)).Id;
				case 0:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCCharacters().Find(obj2.<GetAvatarCharacterId>b__0);
					if (cCharacter != null)
					{
						num = 6;
						break;
					}
					goto IL_0165;
				case 6:
					return ((cfg.unit.CUnit)(cCharacter)).Id;
				case 5:
					obj = new <>c__DisplayClass4_1();
					obj.CS$<>8__locals1 = obj2;
					obj.npcCharacter = cUnit as CNpcCharacter;
					if (obj.npcCharacter != null)
					{
						num = 1;
						break;
					}
					goto IL_0165;
				case 4:
					{
						return 0;
					}
					IL_0165:
					num = 4;
					break;
				}
			}
		}

		public List<CCharacter> GetCCharacters()
		{
			int num = 1;
			TbCharacter tbCharacter = default;
			List<cfg.unit.CUnit> list = default;
			Func<cfg.unit.CUnit, bool> func = default;
			while (true)
			{
				TbCharacter tbCharacter2;
				List<cfg.unit.CUnit> list2;
				Func<cfg.unit.CUnit, bool> func2;
				switch (num)
				{
				case 3:
					tbCharacter2 = tbCharacter;
					list2 = list;
					func2 = (<>c.<>9__6_0 = (cfg.unit.CUnit x) => x is CCharacter);
					goto IL_00c7;
				case 2:
					tbCharacter2 = this;
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						tbCharacter = tbCharacter2;
						num = 3;
						break;
					}
					goto IL_00c7;
				default:
					num = ((_CCharacterUnits == null) ? 2 : 0);
					break;
				case 4:
					tbCharacter._CCharacterUnits = ((IEnumerable<cfg.character.CCharacter>)(((IEnumerable)(((IEnumerable<cfg.unit.CUnit>)(list)).Where((Func<cfg.unit.CUnit, bool>)(func)))).Cast<cfg.character.CCharacter>())).ToList();
					return _CCharacterUnits;
				case 0:
					{
						return _CCharacterUnits;
					}
					IL_00c7:
					func = func2;
					list = list2;
					tbCharacter = tbCharacter2;
					num = 4;
					break;
				}
			}
		}

		public List<CStoryItem> GetCStoryItems()
		{
			int num = 1;
			TbCharacter tbCharacter2 = default;
			List<cfg.unit.CUnit> list2 = default;
			Func<cfg.unit.CUnit, bool> func2 = default;
			while (true)
			{
				TbCharacter tbCharacter;
				List<cfg.unit.CUnit> list;
				Func<cfg.unit.CUnit, bool> func;
				switch (num)
				{
				case 0:
					tbCharacter2._CStoryItemUnits = ((IEnumerable<cfg.character.CStoryItem>)(((IEnumerable)(((IEnumerable<cfg.unit.CUnit>)(list2)).Where((Func<cfg.unit.CUnit, bool>)(func2)))).Cast<cfg.character.CStoryItem>())).ToList();
					return _CStoryItemUnits;
				case 3:
					tbCharacter = tbCharacter2;
					list = list2;
					func = (<>c.<>9__8_0 = (cfg.unit.CUnit x) => x is CStoryItem);
					goto IL_00c7;
				case 2:
					tbCharacter = this;
					list = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataList;
					func = <>c.<>9__8_0;
					if (func == null)
					{
						func2 = func;
						list2 = list;
						tbCharacter2 = tbCharacter;
						num = 3;
						break;
					}
					goto IL_00c7;
				default:
					num = ((_CStoryItemUnits != null) ? 4 : 2);
					break;
				case 4:
					{
						return _CStoryItemUnits;
					}
					IL_00c7:
					func2 = func;
					list2 = list;
					tbCharacter2 = tbCharacter;
					num = 0;
					break;
				}
			}
		}

		public List<CNpcCharacter> GetCNpcCharacters()
		{
			int num = 3;
			TbCharacter tbCharacter = default;
			List<cfg.unit.CUnit> list = default;
			Func<cfg.unit.CUnit, bool> func = default;
			while (true)
			{
				TbCharacter tbCharacter2;
				List<cfg.unit.CUnit> list2;
				Func<cfg.unit.CUnit, bool> func2;
				switch (num)
				{
				case 1:
					tbCharacter2 = tbCharacter;
					list2 = list;
					func2 = (<>c.<>9__10_0 = (cfg.unit.CUnit x) => x is CNpcCharacter);
					goto IL_00d0;
				case 2:
					tbCharacter._CNpcCharacterUnits = ((IEnumerable<cfg.character.CNpcCharacter>)(((IEnumerable)(((IEnumerable<cfg.unit.CUnit>)(list)).Where((Func<cfg.unit.CUnit, bool>)(func)))).Cast<cfg.character.CNpcCharacter>())).ToList();
					return _CNpcCharacterUnits;
				case 0:
					tbCharacter2 = this;
					list2 = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).DataList;
					func2 = <>c.<>9__10_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						tbCharacter = tbCharacter2;
						num = 1;
						break;
					}
					goto IL_00d0;
				default:
					num = ((_CNpcCharacterUnits == null) ? 0 : 4);
					break;
				case 4:
					{
						return _CNpcCharacterUnits;
					}
					IL_00d0:
					func = func2;
					list = list2;
					tbCharacter = tbCharacter2;
					num = 2;
					break;
				}
			}
		}

		public TbCharacter(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1912_default;
			__obf_state_1912_1:
				{
					cfg.unit.CUnit cUnit = cfg.unit.CUnit.DeserializeCUnit((ByteBuf)(_buf));
					_dataList.Add(cUnit);
					_dataMap.Add(((cfg.unit.CUnit)(cUnit)).Id, cUnit);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_006a;
				}
			__obf_state_1912_2:
				if (num2 > 0)
				{
					goto __obf_state_1912_1;
				}
				return;
			__obf_state_1912_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, cfg.unit.CUnit>();
					_dataList = new List<cfg.unit.CUnit>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_1912_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 6;
			int num3 = default;
			cfg.unit.CUnit cUnit2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 >= _dataList.Count)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					cUnit2 = cfg.unit.CUnit.DeserializeCUnit((ByteBuf)(_buf));
					if (!((TableBase<cfg.unit.CUnit>)(this)).AddItem((cfg.unit.CUnit)(cUnit2)))
					{
						num = 7;
						break;
					}
					goto IL_0065;
				case 7:
					_dataMap[((cfg.unit.CUnit)(cUnit2)).Id] = cUnit2;
					goto IL_0065;
				case 1:
				{
					cfg.unit.CUnit cUnit = _dataList[num3];
					_dataList[num3] = _dataMap[((cfg.unit.CUnit)(cUnit)).Id];
					num3 += 1;
					goto IL_006e;
				}
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00f2;
				case 5:
					num3 = 0;
					goto IL_006e;
				case 4:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 0);
					break;
				case 2:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_00f2;
					}
					IL_0065:
					num = 2;
					break;
					IL_00f2:
					num = 4;
					break;
					IL_006e:
					num = 3;
					break;
				}
			}
		}

		public override bool AddItem(cfg.unit.CUnit item)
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
					num = (_dataMap.TryAdd(((cfg.unit.CUnit)(item)).Id, item) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(cfg.unit.CUnit item)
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
					_dataMap.Remove(((cfg.unit.CUnit)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<cfg.unit.CUnit, ValueDropdownItem> func = default;
			List<cfg.unit.CUnit> list = default;
			while (true)
			{
				List<cfg.unit.CUnit> list2;
				Func<cfg.unit.CUnit, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__19_0;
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
					func2 = (<>c.<>9__19_0 = (cfg.unit.CUnit x) => new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.unit.CUnit)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.unit.CUnit>)(list)).Select((Func<cfg.unit.CUnit, ValueDropdownItem>)(func));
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

		public T GetOrDefaultAs<T>(int key) where T : cfg.unit.CUnit
		{
			if (!_dataMap.TryGetValue(key, out var value))
			{
				return null;
			}
			return (T)value;
		}

		public T GetAs<T>(int key) where T : cfg.unit.CUnit
		{
			return (T)_dataMap[key];
		}

		public cfg.unit.CUnit GetOrDefault(int key)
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

		public cfg.unit.CUnit Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.unit.CUnit>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<cfg.unit.CUnit>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
