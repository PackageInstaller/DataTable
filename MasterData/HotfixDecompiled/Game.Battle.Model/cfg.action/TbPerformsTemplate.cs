namespace cfg.action
{
	public class TbPerformsTemplate : TableBase<CPerformsTemplate>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPerformsTemplate, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPerformsTemplate x)
			{
				return new ValueDropdownItem(((CPerformsTemplate)(x)).Id + " " + ((CPerformsTemplate)(x)).DisplayName(), ((CPerformsTemplate)(x)).Id);
			}
		}

		private readonly Dictionary<int, CPerformsTemplate> _dataMap;

		private readonly List<CPerformsTemplate> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CPerformsTemplate> DataMap => _dataMap;

		public List<CPerformsTemplate> DataList => _dataList;

		public CPerformsTemplate this[int key] => _dataMap[key];

		public TbPerformsTemplate(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1904_default;
			__obf_state_1904_1:
				{
					CPerformsTemplate cPerformsTemplate = CPerformsTemplate.DeserializeCPerformsTemplate((ByteBuf)(_buf));
					_dataList.Add(cPerformsTemplate);
					_dataMap.Add(((CPerformsTemplate)(cPerformsTemplate)).Id, cPerformsTemplate);
					num2 -= 1;
					goto IL_0083;
				}
			__obf_state_1904_default:
				base..ctor();
				_dataMap = new Dictionary<int, CPerformsTemplate>();
				_dataList = new List<CPerformsTemplate>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0083;
			__obf_state_1904_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1904_1;
				}
			IL_0083:
				goto __obf_state_1904_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CPerformsTemplate cPerformsTemplate = default;
						goto __obf_state_1905_default;
			__obf_state_1905_0:
				num3 -= 1;
				goto IL_008a;
			__obf_state_1905_4:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CPerformsTemplate)(_dataMap[((CPerformsTemplate)(cPerformsTemplate)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0069;
			__obf_state_1905_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008a;
			__obf_state_1905_3:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1905_2;
			__obf_state_1905_2:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cPerformsTemplate = CPerformsTemplate.DeserializeCPerformsTemplate((ByteBuf)(_buf));
					if (!((TableBase<CPerformsTemplate>)(this)).AddItem((CPerformsTemplate)(cPerformsTemplate)))
					{
						goto __obf_state_1905_4;
					}
					goto IL_0069;
				}
			IL_008a:
				goto __obf_state_1905_3;
			IL_0069:
				goto __obf_state_1905_0;


		}

		public override bool AddItem(CPerformsTemplate item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CPerformsTemplate)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CPerformsTemplate item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				case 0:
					_dataMap.Remove(((CPerformsTemplate)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CPerformsTemplate> list = default;
			Func<CPerformsTemplate, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPerformsTemplate> list2;
				Func<CPerformsTemplate, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CPerformsTemplate x) => new ValueDropdownItem(((CPerformsTemplate)(x)).Id + " " + ((CPerformsTemplate)(x)).DisplayName(), ((CPerformsTemplate)(x)).Id));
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
				case 1:
					{
						return ((IEnumerable<CPerformsTemplate>)(list)).Select((Func<CPerformsTemplate, ValueDropdownItem>)(func));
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

		public CPerformsTemplate GetOrDefault(int key)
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

		public CPerformsTemplate Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPerformsTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformsTemplate)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPerformsTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformsTemplate)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
