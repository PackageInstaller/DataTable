namespace cfg.ip_character
{
	public class TbCharacterStory : TableBase<CCharacterStory>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterStory, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCharacterStory x)
			{
				return new ValueDropdownItem(((cfg.ip_character.CCharacterStory)(x)).ID + " " + ((cfg.ip_character.CCharacterStory)(x)).DisplayName(), ((cfg.ip_character.CCharacterStory)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCharacterStory> _dataMap;

		private readonly List<CCharacterStory> _dataList;

		public override string NameSpace => "ip_character";

		public Dictionary<int, CCharacterStory> DataMap => _dataMap;

		public List<CCharacterStory> DataList => _dataList;

		public CCharacterStory this[int key] => _dataMap[key];

		public TbCharacterStory(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1769_default;
			__obf_state_1769_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCharacterStory>();
				_dataList = new List<CCharacterStory>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1769_2:
				if (num2 > 0)
				{
					goto __obf_state_1769_0;
				}
				return;
			__obf_state_1769_0:
				{
					CCharacterStory cCharacterStory = cfg.ip_character.CCharacterStory.DeserializeCCharacterStory((ByteBuf)(_buf));
					_dataList.Add(cCharacterStory);
					_dataMap.Add(((cfg.ip_character.CCharacterStory)(cCharacterStory)).ID, cCharacterStory);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1769_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CCharacterStory cCharacterStory = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.ip_character.CCharacterStory)(_dataMap[((cfg.ip_character.CCharacterStory)(cCharacterStory)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00c6;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterStory = cfg.ip_character.CCharacterStory.DeserializeCCharacterStory((ByteBuf)(_buf));
					if (!((TableBase<cfg.ip_character.CCharacterStory>)(this)).AddItem((cfg.ip_character.CCharacterStory)(cCharacterStory)))
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (num2 > 0)
					{
						num = 4;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_00c6;
					}
					IL_00c6:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCharacterStory item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((cfg.ip_character.CCharacterStory)(item)).ID, item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterStory item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((cfg.ip_character.CCharacterStory)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCharacterStory> list = default;
			Func<CCharacterStory, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterStory> list2;
				Func<CCharacterStory, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCharacterStory x) => new ValueDropdownItem(((cfg.ip_character.CCharacterStory)(x)).ID + " " + ((cfg.ip_character.CCharacterStory)(x)).DisplayName(), ((cfg.ip_character.CCharacterStory)(x)).ID));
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
				case 0:
					{
						return ((IEnumerable<cfg.ip_character.CCharacterStory>)(list)).Select((Func<cfg.ip_character.CCharacterStory, ValueDropdownItem>)(func));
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

		public CCharacterStory GetOrDefault(int key)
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

		public CCharacterStory Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCharacterStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterStory)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterStory>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.ip_character.CCharacterStory)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
