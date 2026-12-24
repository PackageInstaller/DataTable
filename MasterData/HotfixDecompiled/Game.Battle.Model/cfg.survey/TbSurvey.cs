namespace cfg.survey
{
	public class TbSurvey : TableBase<CSurvey>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSurvey, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSurvey x)
			{
				return new ValueDropdownItem(((CSurvey)(x)).Id + " " + ((CSurvey)(x)).DisplayName(), ((CSurvey)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSurvey> _dataMap;

		private readonly List<CSurvey> _dataList;

		public override string NameSpace => "survey";

		public Dictionary<int, CSurvey> DataMap => _dataMap;

		public List<CSurvey> DataList => _dataList;

		public CSurvey this[int key] => _dataMap[key];

		public TbSurvey(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1519_default;
			__obf_state_1519_2:
				{
					CSurvey cSurvey = CSurvey.DeserializeCSurvey((ByteBuf)(_buf));
					_dataList.Add(cSurvey);
					_dataMap.Add(((CSurvey)(cSurvey)).Id, cSurvey);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0062;
				}
			__obf_state_1519_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1519_2;
			__obf_state_1519_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CSurvey>();
					_dataList = new List<CSurvey>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1519_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CSurvey cSurvey = default;
						goto __obf_state_1520_default;
			__obf_state_1520_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005c;
			__obf_state_1520_1:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1520_2;
			__obf_state_1520_4:
				num3 -= 1;
				goto IL_005c;
			__obf_state_1520_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CSurvey)(_dataMap[((CSurvey)(cSurvey)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1520_2:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cSurvey = CSurvey.DeserializeCSurvey((ByteBuf)(_buf));
					if (!((TableBase<CSurvey>)(this)).AddItem((CSurvey)(cSurvey)))
					{
						goto __obf_state_1520_0;
					}
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1520_4;
			IL_005c:
				goto __obf_state_1520_1;


		}

		public override bool AddItem(CSurvey item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((CSurvey)(item)).Id, item)) ? 3 : 0);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSurvey item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CSurvey)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			Func<CSurvey, ValueDropdownItem> func = default;
			List<CSurvey> list = default;
			while (true)
			{
				List<CSurvey> list2;
				Func<CSurvey, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSurvey x) => new ValueDropdownItem(((CSurvey)(x)).Id + " " + ((CSurvey)(x)).DisplayName(), ((CSurvey)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CSurvey>)(list)).Select((Func<CSurvey, ValueDropdownItem>)(func));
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

		public CSurvey GetOrDefault(int key)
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

		public CSurvey Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSurvey>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSurvey)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSurvey>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSurvey)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
