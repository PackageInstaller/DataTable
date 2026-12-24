namespace cfg.story
{
	public class TbCEditorStationTemplate : TableBase<CEditorStationTemplate>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorStationTemplate, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorStationTemplate x)
			{
				return new ValueDropdownItem(((CEditorStationTemplate)(x)).ID + " " + ((CEditorStationTemplate)(x)).DisplayName(), ((CEditorStationTemplate)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorStationTemplate> _dataMap;

		private readonly List<CEditorStationTemplate> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorStationTemplate> DataMap => _dataMap;

		public List<CEditorStationTemplate> DataList => _dataList;

		public CEditorStationTemplate this[int key] => _dataMap[key];

		public TbCEditorStationTemplate(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorStationTemplate>();
					_dataList = new List<CEditorStationTemplate>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					CEditorStationTemplate cEditorStationTemplate = CEditorStationTemplate.DeserializeCEditorStationTemplate((ByteBuf)(_buf));
					_dataList.Add(cEditorStationTemplate);
					_dataMap.Add(((CEditorStationTemplate)(cEditorStationTemplate)).ID, cEditorStationTemplate);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CEditorStationTemplate cEditorStationTemplate = default;
			int num2 = default;
						goto __obf_state_1802_default;
			__obf_state_1802_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEditorStationTemplate = CEditorStationTemplate.DeserializeCEditorStationTemplate((ByteBuf)(_buf));
				if (!((TableBase<CEditorStationTemplate>)(this)).AddItem((CEditorStationTemplate)(cEditorStationTemplate)))
				{
					goto __obf_state_1802_4;
				}
				goto IL_00b0;
			__obf_state_1802_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1802_3;
			__obf_state_1802_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0079;
			__obf_state_1802_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEditorStationTemplate)(_dataMap[((CEditorStationTemplate)(cEditorStationTemplate)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b0;
			__obf_state_1802_1:
				{
					num2 -= 1;
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_1802_0;
			IL_00b0:
				goto __obf_state_1802_1;


		}

		public override bool AddItem(CEditorStationTemplate item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CEditorStationTemplate)(item)).ID, item) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorStationTemplate item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((CEditorStationTemplate)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CEditorStationTemplate> list = default;
			Func<CEditorStationTemplate, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorStationTemplate> list2;
				Func<CEditorStationTemplate, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorStationTemplate x) => new ValueDropdownItem(((CEditorStationTemplate)(x)).ID + " " + ((CEditorStationTemplate)(x)).DisplayName(), ((CEditorStationTemplate)(x)).ID));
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
						return ((IEnumerable<CEditorStationTemplate>)(list)).Select((Func<CEditorStationTemplate, ValueDropdownItem>)(func));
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

		public CEditorStationTemplate GetOrDefault(int key)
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

		public CEditorStationTemplate Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorStationTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorStationTemplate)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorStationTemplate>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorStationTemplate)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
