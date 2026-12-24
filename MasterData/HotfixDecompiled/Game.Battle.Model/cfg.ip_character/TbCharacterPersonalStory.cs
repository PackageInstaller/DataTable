namespace cfg.ip_character
{
	public class TbCharacterPersonalStory : TableBase<CCharacterPersonalStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterPersonalStory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterPersonalStory x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CCharacterPersonalStory)(x)).ID + " " + ((cfg.ip_character.CCharacterPersonalStory)(x)).DisplayName(), ((cfg.ip_character.CCharacterPersonalStory)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCharacterPersonalStory> _dataMap;

		private readonly List<CCharacterPersonalStory> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CCharacterPersonalStory> DataMap => _dataMap;

		public List<CCharacterPersonalStory> DataList => _dataList;

		public CCharacterPersonalStory this[int key] => _dataMap[key];

		public TbCharacterPersonalStory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1765_default;
			__obf_state_1765_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCharacterPersonalStory>();
				_dataList = new List<CCharacterPersonalStory>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1765_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1765_0;
				}
				return;
			__obf_state_1765_0:
				{
					CCharacterPersonalStory cCharacterPersonalStory = cfg.ip_character.CCharacterPersonalStory.DeserializeCCharacterPersonalStory((ByteBuf)(_buf));
					_dataList.Add(cCharacterPersonalStory);
					_dataMap.Add(((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).ID, cCharacterPersonalStory);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1765_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CCharacterPersonalStory cCharacterPersonalStory = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 -= 1;
					goto IL_004d;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ip_character.CCharacterPersonalStory)(_dataMap[((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterPersonalStory = cfg.ip_character.CCharacterPersonalStory.DeserializeCCharacterPersonalStory((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CCharacterPersonalStory>)(this)).AddItem((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)))
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_004d;
					}
					IL_004d:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCharacterPersonalStory item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((cfg.ip_character.CCharacterPersonalStory)(item)).ID, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterPersonalStory item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.ip_character.CCharacterPersonalStory)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCharacterPersonalStory> list = default;
			Func<CCharacterPersonalStory, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterPersonalStory> list2;
				Func<CCharacterPersonalStory, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterPersonalStory x) => new ValueDropdownItem(((cfg.ip_character.CCharacterPersonalStory)(x)).ID + " " + ((cfg.ip_character.CCharacterPersonalStory)(x)).DisplayName(), ((cfg.ip_character.CCharacterPersonalStory)(x)).ID));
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
						return ((IEnumerable<cfg.ip_character.CCharacterPersonalStory>)(list)).Select((Func<cfg.ip_character.CCharacterPersonalStory, ValueDropdownItem>)(func));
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

		public CCharacterPersonalStory GetOrDefault(int key)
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

		public CCharacterPersonalStory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterPersonalStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterPersonalStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterPersonalStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterPersonalStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
