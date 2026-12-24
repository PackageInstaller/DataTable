namespace cfg.Cultivation
{
	public class TBDanceSotry : TableBase<CDanceSotry>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDanceSotry, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDanceSotry x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CDanceSotry)(x)).ScriptID + " " + ((cfg.Cultivation.CDanceSotry)(x)).DisplayName(), ((cfg.Cultivation.CDanceSotry)(x)).ScriptID);
			}
		}

		private readonly Dictionary<int, CDanceSotry> _dataMap;

		private readonly List<CDanceSotry> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CDanceSotry> DataMap => _dataMap;

		public List<CDanceSotry> DataList => _dataList;

		public CDanceSotry this[int key] => _dataMap[key];

		public TBDanceSotry(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CDanceSotry>();
					_dataList = new List<CDanceSotry>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CDanceSotry cDanceSotry = cfg.Cultivation.CDanceSotry.DeserializeCDanceSotry((ByteBuf)(_buf));
					_dataList.Add(cDanceSotry);
					_dataMap.Add(((cfg.Cultivation.CDanceSotry)(cDanceSotry)).ScriptID, cDanceSotry);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CDanceSotry cDanceSotry = default;
			int num3 = default;
						goto __obf_state_1868_default;
			__obf_state_1868_2:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cDanceSotry = cfg.Cultivation.CDanceSotry.DeserializeCDanceSotry((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CDanceSotry>)(this)).AddItem((cfg.Cultivation.CDanceSotry)(cDanceSotry)))
				{
					goto __obf_state_1868_3;
				}
				goto IL_0060;
			__obf_state_1868_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0058;
			__obf_state_1868_4:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1868_2;
			__obf_state_1868_0:
				num3 -= 1;
				goto IL_0058;
			__obf_state_1868_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CDanceSotry)(_dataMap[((cfg.Cultivation.CDanceSotry)(cDanceSotry)).ScriptID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_1868_0;
			IL_0058:
				goto __obf_state_1868_4;


		}

		public override bool AddItem(CDanceSotry item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CDanceSotry)(item)).ScriptID, item)) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDanceSotry item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CDanceSotry)(item)).ScriptID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CDanceSotry, ValueDropdownItem> func = default;
			List<CDanceSotry> list = default;
			while (true)
			{
				List<CDanceSotry> list2;
				Func<CDanceSotry, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDanceSotry x) => new ValueDropdownItem(((cfg.Cultivation.CDanceSotry)(x)).ScriptID + " " + ((cfg.Cultivation.CDanceSotry)(x)).DisplayName(), ((cfg.Cultivation.CDanceSotry)(x)).ScriptID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CDanceSotry>)(list)).Select((Func<cfg.Cultivation.CDanceSotry, ValueDropdownItem>)(func));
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

		public CDanceSotry GetOrDefault(int key)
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

		public CDanceSotry Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDanceSotry>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CDanceSotry)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDanceSotry>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CDanceSotry)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
