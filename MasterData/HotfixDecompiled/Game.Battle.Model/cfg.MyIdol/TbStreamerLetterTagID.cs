namespace cfg.MyIdol
{
	public class TbStreamerLetterTagID : TableBase<CStreamerLetterTagID>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CStreamerLetterTagID, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CStreamerLetterTagID x)
			{
				return new ValueDropdownItem(((cfg.MyIdol.CStreamerLetterTagID)(x)).ID + " " + ((cfg.MyIdol.CStreamerLetterTagID)(x)).DisplayName(), ((cfg.MyIdol.CStreamerLetterTagID)(x)).ID);
			}
		}

		private readonly Dictionary<int, CStreamerLetterTagID> _dataMap;

		private readonly List<CStreamerLetterTagID> _dataList;

		public override string NameSpace => "MyIdol";

		public Dictionary<int, CStreamerLetterTagID> DataMap => _dataMap;

		public List<CStreamerLetterTagID> DataList => _dataList;

		public CStreamerLetterTagID this[int key] => _dataMap[key];

		public TbStreamerLetterTagID(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1611_default;
			__obf_state_1611_2:
				{
					CStreamerLetterTagID cStreamerLetterTagID = cfg.MyIdol.CStreamerLetterTagID.DeserializeCStreamerLetterTagID((ByteBuf)(_buf));
					_dataList.Add(cStreamerLetterTagID);
					_dataMap.Add(((cfg.MyIdol.CStreamerLetterTagID)(cStreamerLetterTagID)).ID, cStreamerLetterTagID);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1611_default:
				base..ctor();
				_dataMap = new Dictionary<int, CStreamerLetterTagID>();
				_dataList = new List<CStreamerLetterTagID>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1611_1:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1611_2;
				}
			IL_001a:
				goto __obf_state_1611_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CStreamerLetterTagID cStreamerLetterTagID = default;
						goto __obf_state_1612_default;
			__obf_state_1612_2:
				num3 -= 1;
				goto IL_0032;
			__obf_state_1612_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cStreamerLetterTagID = cfg.MyIdol.CStreamerLetterTagID.DeserializeCStreamerLetterTagID((ByteBuf)(_buf));
				if (!((TableBase<cfg.MyIdol.CStreamerLetterTagID>)(this)).AddItem((cfg.MyIdol.CStreamerLetterTagID)(cStreamerLetterTagID)))
				{
					goto __obf_state_1612_1;
				}
				goto IL_0072;
			__obf_state_1612_4:
				if (num3 > 0)
				{
					goto __obf_state_1612_0;
				}
				return;
			__obf_state_1612_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0032;
			__obf_state_1612_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.MyIdol.CStreamerLetterTagID)(_dataMap[((cfg.MyIdol.CStreamerLetterTagID)(cStreamerLetterTagID)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0072;
				}
			IL_0032:
				goto __obf_state_1612_4;
			IL_0072:
				goto __obf_state_1612_2;


		}

		public override bool AddItem(CStreamerLetterTagID item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.MyIdol.CStreamerLetterTagID)(item)).ID, item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CStreamerLetterTagID item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.MyIdol.CStreamerLetterTagID)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CStreamerLetterTagID> list = default;
			Func<CStreamerLetterTagID, ValueDropdownItem> func = default;
			while (true)
			{
				List<CStreamerLetterTagID> list2;
				Func<CStreamerLetterTagID, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CStreamerLetterTagID x) => new ValueDropdownItem(((cfg.MyIdol.CStreamerLetterTagID)(x)).ID + " " + ((cfg.MyIdol.CStreamerLetterTagID)(x)).DisplayName(), ((cfg.MyIdol.CStreamerLetterTagID)(x)).ID));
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
						return ((IEnumerable<cfg.MyIdol.CStreamerLetterTagID>)(list)).Select((Func<cfg.MyIdol.CStreamerLetterTagID, ValueDropdownItem>)(func));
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

		public CStreamerLetterTagID GetOrDefault(int key)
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

		public CStreamerLetterTagID Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CStreamerLetterTagID>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						((cfg.MyIdol.CStreamerLetterTagID)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CStreamerLetterTagID>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MyIdol.CStreamerLetterTagID)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
