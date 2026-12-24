namespace cfg.Cultivation
{
	public class TBSignBoardCharacterInfo : TableBase<CSignBoardCharacter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSignBoardCharacter, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSignBoardCharacter x)
			{
				return new ValueDropdownItem(((CSignBoardCharacter)(x)).IpId.ToString() + " " + ((CSignBoardCharacter)(x)).DisplayName(), ((CSignBoardCharacter)(x)).IpId);
			}
		}

		private readonly Dictionary<cfg.ip_character.IPCharacterEnum, CSignBoardCharacter> _dataMap;

		private readonly List<CSignBoardCharacter> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<cfg.ip_character.IPCharacterEnum, CSignBoardCharacter> DataMap => _dataMap;

		public List<CSignBoardCharacter> DataList => _dataList;

		public CSignBoardCharacter this[cfg.ip_character.IPCharacterEnum key] => _dataMap[key];

		public TBSignBoardCharacterInfo(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1872_default;
			__obf_state_1872_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.ip_character.IPCharacterEnum, CSignBoardCharacter>();
				_dataList = new List<CSignBoardCharacter>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1872_1:
				if (num2 > 0)
				{
					goto __obf_state_1872_2;
				}
				return;
			__obf_state_1872_2:
				{
					CSignBoardCharacter cSignBoardCharacter = CSignBoardCharacter.DeserializeCSignBoardCharacter((ByteBuf)(_buf));
					_dataList.Add(cSignBoardCharacter);
					_dataMap.Add(((CSignBoardCharacter)(cSignBoardCharacter)).IpId, cSignBoardCharacter);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1872_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CSignBoardCharacter cSignBoardCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					goto IL_0051;
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CSignBoardCharacter)(_dataMap[((CSignBoardCharacter)(cSignBoardCharacter)).IpId])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cSignBoardCharacter = CSignBoardCharacter.DeserializeCSignBoardCharacter((ByteBuf)(_buf));
					if (!((TableBase<CSignBoardCharacter>)(this)).AddItem((CSignBoardCharacter)(cSignBoardCharacter)))
					{
						num = 3;
						continue;
					}
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0051;
					}
					IL_0051:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CSignBoardCharacter item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CSignBoardCharacter)(item)).IpId, item)) ? 2 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSignBoardCharacter item)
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
					_dataMap.Remove(((CSignBoardCharacter)(item)).IpId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CSignBoardCharacter, ValueDropdownItem> func = default;
			List<CSignBoardCharacter> list = default;
			while (true)
			{
				List<CSignBoardCharacter> list2;
				Func<CSignBoardCharacter, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSignBoardCharacter x) => new ValueDropdownItem(((CSignBoardCharacter)(x)).IpId.ToString() + " " + ((CSignBoardCharacter)(x)).DisplayName(), ((CSignBoardCharacter)(x)).IpId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CSignBoardCharacter>)(list)).Select((Func<CSignBoardCharacter, ValueDropdownItem>)(func));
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

		public CSignBoardCharacter GetOrDefault(cfg.ip_character.IPCharacterEnum key)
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

		public CSignBoardCharacter Get(cfg.ip_character.IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSignBoardCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSignBoardCharacter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSignBoardCharacter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSignBoardCharacter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
