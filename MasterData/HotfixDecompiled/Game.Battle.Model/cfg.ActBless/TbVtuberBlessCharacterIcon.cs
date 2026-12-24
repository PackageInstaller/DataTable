namespace cfg.ActBless
{
	public class TbVtuberBlessCharacterIcon : TableBase<CVtuberBlessCharacterIcon>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVtuberBlessCharacterIcon, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVtuberBlessCharacterIcon x)
			{
				return new ValueDropdownItem(((CVtuberBlessCharacterIcon)(x)).IpID.ToString() + " " + ((CVtuberBlessCharacterIcon)(x)).DisplayName(), ((CVtuberBlessCharacterIcon)(x)).IpID);
			}
		}

		private readonly Dictionary<cfg.ip_character.IPCharacterEnum, CVtuberBlessCharacterIcon> _dataMap;

		private readonly List<CVtuberBlessCharacterIcon> _dataList;

		public override string NameSpace => "ActBless";

		public Dictionary<cfg.ip_character.IPCharacterEnum, CVtuberBlessCharacterIcon> DataMap => _dataMap;

		public List<CVtuberBlessCharacterIcon> DataList => _dataList;

		public CVtuberBlessCharacterIcon this[cfg.ip_character.IPCharacterEnum key] => _dataMap[key];

		public TbVtuberBlessCharacterIcon(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<cfg.ip_character.IPCharacterEnum, CVtuberBlessCharacterIcon>();
					_dataList = new List<CVtuberBlessCharacterIcon>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CVtuberBlessCharacterIcon cVtuberBlessCharacterIcon = CVtuberBlessCharacterIcon.DeserializeCVtuberBlessCharacterIcon((ByteBuf)(_buf));
					_dataList.Add(cVtuberBlessCharacterIcon);
					_dataMap.Add(((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)).IpID, cVtuberBlessCharacterIcon);
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CVtuberBlessCharacterIcon cVtuberBlessCharacterIcon = default;
						goto __obf_state_1749_default;
			__obf_state_1749_2:
				num3 -= 1;
				goto IL_0079;
			__obf_state_1749_1:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CVtuberBlessCharacterIcon)(_dataMap[((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)).IpID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1749_4:
				if (num3 > 0)
				{
					goto __obf_state_1749_0;
				}
				return;
			__obf_state_1749_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0079;
			__obf_state_1749_0:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cVtuberBlessCharacterIcon = CVtuberBlessCharacterIcon.DeserializeCVtuberBlessCharacterIcon((ByteBuf)(_buf));
					if (!((TableBase<CVtuberBlessCharacterIcon>)(this)).AddItem((CVtuberBlessCharacterIcon)(cVtuberBlessCharacterIcon)))
					{
						goto __obf_state_1749_1;
					}
					goto IL_0022;
				}
			IL_0079:
				goto __obf_state_1749_4;
			IL_0022:
				goto __obf_state_1749_2;


		}

		public override bool AddItem(CVtuberBlessCharacterIcon item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CVtuberBlessCharacterIcon)(item)).IpID, item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVtuberBlessCharacterIcon item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CVtuberBlessCharacterIcon)(item)).IpID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CVtuberBlessCharacterIcon> list = default;
			Func<CVtuberBlessCharacterIcon, ValueDropdownItem> func = default;
			while (true)
			{
				List<CVtuberBlessCharacterIcon> list2;
				Func<CVtuberBlessCharacterIcon, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CVtuberBlessCharacterIcon x) => new ValueDropdownItem(((CVtuberBlessCharacterIcon)(x)).IpID.ToString() + " " + ((CVtuberBlessCharacterIcon)(x)).DisplayName(), ((CVtuberBlessCharacterIcon)(x)).IpID));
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
				case 0:
					{
						return ((IEnumerable<CVtuberBlessCharacterIcon>)(list)).Select((Func<CVtuberBlessCharacterIcon, ValueDropdownItem>)(func));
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

		public CVtuberBlessCharacterIcon GetOrDefault(cfg.ip_character.IPCharacterEnum key)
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

		public CVtuberBlessCharacterIcon Get(cfg.ip_character.IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVtuberBlessCharacterIcon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVtuberBlessCharacterIcon)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVtuberBlessCharacterIcon>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVtuberBlessCharacterIcon)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
