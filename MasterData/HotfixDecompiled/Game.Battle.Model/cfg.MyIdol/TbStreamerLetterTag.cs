namespace cfg.MyIdol
{
	public class TbStreamerLetterTag : TableBase<CStreamerLetterTag>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStreamerLetterTag, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStreamerLetterTag x)
			{
				return new ValueDropdownItem(((cfg.MyIdol.CStreamerLetterTag)(x)).IpID.ToString() + " " + ((cfg.MyIdol.CStreamerLetterTag)(x)).DisplayName(), ((cfg.MyIdol.CStreamerLetterTag)(x)).IpID);
			}
		}

		private readonly Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerLetterTag> _dataMap;

		private readonly List<CStreamerLetterTag> _dataList;

		public override string NameSpace => "MyIdol";

		public Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerLetterTag> DataMap => _dataMap;

		public List<CStreamerLetterTag> DataList => _dataList;

		public CStreamerLetterTag this[cfg.ip_character.IPCharacterEnum key] => _dataMap[key];

		public TbStreamerLetterTag(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1609_default;
			__obf_state_1609_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.ip_character.IPCharacterEnum, CStreamerLetterTag>();
				_dataList = new List<CStreamerLetterTag>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1609_0:
				if (num2 > 0)
				{
					goto __obf_state_1609_2;
				}
				return;
			__obf_state_1609_2:
				{
					CStreamerLetterTag cStreamerLetterTag = cfg.MyIdol.CStreamerLetterTag.DeserializeCStreamerLetterTag((ByteBuf)(_buf));
					_dataList.Add(cStreamerLetterTag);
					_dataMap.Add(((cfg.MyIdol.CStreamerLetterTag)(cStreamerLetterTag)).IpID, cStreamerLetterTag);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_004c;
				}
			IL_004c:
				goto __obf_state_1609_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CStreamerLetterTag cStreamerLetterTag = default;
						goto __obf_state_1610_default;
			__obf_state_1610_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0080;
			__obf_state_1610_3:
				num3 -= 1;
				goto IL_0080;
			__obf_state_1610_1:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cStreamerLetterTag = cfg.MyIdol.CStreamerLetterTag.DeserializeCStreamerLetterTag((ByteBuf)(_buf));
				if (!((TableBase<cfg.MyIdol.CStreamerLetterTag>)(this)).AddItem((cfg.MyIdol.CStreamerLetterTag)(cStreamerLetterTag)))
				{
					goto __obf_state_1610_4;
				}
				goto IL_0040;
			__obf_state_1610_2:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1610_1;
			__obf_state_1610_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.MyIdol.CStreamerLetterTag)(_dataMap[((cfg.MyIdol.CStreamerLetterTag)(cStreamerLetterTag)).IpID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0040;
				}
			IL_0080:
				goto __obf_state_1610_2;
			IL_0040:
				goto __obf_state_1610_3;


		}

		public override bool AddItem(CStreamerLetterTag item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.MyIdol.CStreamerLetterTag)(item)).IpID, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStreamerLetterTag item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				case 3:
					_dataMap.Remove(((cfg.MyIdol.CStreamerLetterTag)(item)).IpID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CStreamerLetterTag, ValueDropdownItem> func = default;
			List<CStreamerLetterTag> list = default;
			while (true)
			{
				List<CStreamerLetterTag> list2;
				Func<CStreamerLetterTag, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStreamerLetterTag x) => new ValueDropdownItem(((cfg.MyIdol.CStreamerLetterTag)(x)).IpID.ToString() + " " + ((cfg.MyIdol.CStreamerLetterTag)(x)).DisplayName(), ((cfg.MyIdol.CStreamerLetterTag)(x)).IpID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.MyIdol.CStreamerLetterTag>)(list)).Select((Func<cfg.MyIdol.CStreamerLetterTag, ValueDropdownItem>)(func));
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

		public CStreamerLetterTag GetOrDefault(cfg.ip_character.IPCharacterEnum key)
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

		public CStreamerLetterTag Get(cfg.ip_character.IPCharacterEnum key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStreamerLetterTag>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MyIdol.CStreamerLetterTag)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStreamerLetterTag>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MyIdol.CStreamerLetterTag)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
