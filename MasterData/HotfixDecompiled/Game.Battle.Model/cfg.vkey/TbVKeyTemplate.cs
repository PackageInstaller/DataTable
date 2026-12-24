namespace cfg.vkey
{
	public class TbVKeyTemplate : TableBase<CVKeyTemplate>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CVKeyTemplate, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CVKeyTemplate x)
			{
				return new ValueDropdownItem(((CVKeyTemplate)(x)).Id + " " + ((CVKeyTemplate)(x)).DisplayName(), ((CVKeyTemplate)(x)).Id);
			}
		}

		private readonly Dictionary<int, CVKeyTemplate> _dataMap;

		private readonly List<CVKeyTemplate> _dataList;

		public override string NameSpace => "vkey";

		public Dictionary<int, CVKeyTemplate> DataMap => _dataMap;

		public List<CVKeyTemplate> DataList => _dataList;

		public CVKeyTemplate this[int key] => _dataMap[key];

		public TbVKeyTemplate(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1832_default;
			__obf_state_1832_1:
				{
					CVKeyTemplate cVKeyTemplate = CVKeyTemplate.DeserializeCVKeyTemplate((ByteBuf)(_buf));
					_dataList.Add(cVKeyTemplate);
					_dataMap.Add(((CVKeyTemplate)(cVKeyTemplate)).Id, cVKeyTemplate);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1832_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1832_1;
			__obf_state_1832_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CVKeyTemplate>();
					_dataList = new List<CVKeyTemplate>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_1832_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CVKeyTemplate cVKeyTemplate = default;
						goto __obf_state_1833_default;
			__obf_state_1833_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_002a;
			__obf_state_1833_4:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1833_0;
			__obf_state_1833_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cVKeyTemplate = CVKeyTemplate.DeserializeCVKeyTemplate((ByteBuf)(_buf));
				if (!((TableBase<CVKeyTemplate>)(this)).AddItem((CVKeyTemplate)(cVKeyTemplate)))
				{
					goto __obf_state_1833_3;
				}
				goto IL_0022;
			__obf_state_1833_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_002a;
			__obf_state_1833_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CVKeyTemplate)(_dataMap[((CVKeyTemplate)(cVKeyTemplate)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1833_1;
			IL_002a:
				goto __obf_state_1833_4;


		}

		public override bool AddItem(CVKeyTemplate item)
		{
			int num = ((item == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CVKeyTemplate)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CVKeyTemplate item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CVKeyTemplate)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CVKeyTemplate, ValueDropdownItem> func = default;
			List<CVKeyTemplate> list = default;
			while (true)
			{
				List<CVKeyTemplate> list2;
				Func<CVKeyTemplate, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CVKeyTemplate x) => new ValueDropdownItem(((CVKeyTemplate)(x)).Id + " " + ((CVKeyTemplate)(x)).DisplayName(), ((CVKeyTemplate)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CVKeyTemplate>)(list)).Select((Func<CVKeyTemplate, ValueDropdownItem>)(func));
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

		public CVKeyTemplate GetOrDefault(int key)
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

		public CVKeyTemplate Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CVKeyTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKeyTemplate)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CVKeyTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CVKeyTemplate)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
