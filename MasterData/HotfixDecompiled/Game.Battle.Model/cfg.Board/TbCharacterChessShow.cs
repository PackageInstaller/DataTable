namespace cfg.Board
{
	public class TbCharacterChessShow : TableBase<CharacterChessShow>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CharacterChessShow, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CharacterChessShow x)
			{
				return new ValueDropdownItem(((CharacterChessShow)(x)).Idx + " " + ((CharacterChessShow)(x)).DisplayName(), ((CharacterChessShow)(x)).Idx);
			}
		}

		private readonly Dictionary<int, CharacterChessShow> _dataMap;

		private readonly List<CharacterChessShow> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CharacterChessShow> DataMap => _dataMap;

		public List<CharacterChessShow> DataList => _dataList;

		public CharacterChessShow this[int key] => _dataMap[key];

		public TbCharacterChessShow(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1960_default;
			__obf_state_1960_1:
				{
					CharacterChessShow characterChessShow = CharacterChessShow.DeserializeCharacterChessShow((ByteBuf)(_buf));
					_dataList.Add(characterChessShow);
					_dataMap.Add(((CharacterChessShow)(characterChessShow)).Idx, characterChessShow);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0062;
				}
			__obf_state_1960_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1960_1;
			__obf_state_1960_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CharacterChessShow>();
					_dataList = new List<CharacterChessShow>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1960_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CharacterChessShow characterChessShow = default;
						goto __obf_state_1961_default;
			__obf_state_1961_2:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1961_4;
			__obf_state_1961_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0075;
			__obf_state_1961_1:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0075;
			__obf_state_1961_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CharacterChessShow)(_dataMap[((CharacterChessShow)(characterChessShow)).Idx])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0035;
			__obf_state_1961_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					characterChessShow = CharacterChessShow.DeserializeCharacterChessShow((ByteBuf)(_buf));
					if (!((TableBase<CharacterChessShow>)(this)).AddItem((CharacterChessShow)(characterChessShow)))
					{
						goto __obf_state_1961_0;
					}
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_1961_1;
			IL_0075:
				goto __obf_state_1961_2;


		}

		public override bool AddItem(CharacterChessShow item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CharacterChessShow)(item)).Idx, item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CharacterChessShow item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CharacterChessShow)(item)).Idx);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CharacterChessShow> list = default;
			Func<CharacterChessShow, ValueDropdownItem> func = default;
			while (true)
			{
				List<CharacterChessShow> list2;
				Func<CharacterChessShow, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CharacterChessShow x) => new ValueDropdownItem(((CharacterChessShow)(x)).Idx + " " + ((CharacterChessShow)(x)).DisplayName(), ((CharacterChessShow)(x)).Idx));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<CharacterChessShow>)(list)).Select((Func<CharacterChessShow, ValueDropdownItem>)(func));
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

		public CharacterChessShow GetOrDefault(int key)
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

		public CharacterChessShow Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CharacterChessShow>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CharacterChessShow)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CharacterChessShow>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CharacterChessShow)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
