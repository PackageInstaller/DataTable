namespace cfg.story
{
	public class TbCEditorPostprocessTemplateTable : TableBase<CEditorPostprocessTemplateTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorPostprocessTemplateTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorPostprocessTemplateTable x)
			{
				return new ValueDropdownItem(((CEditorPostprocessTemplateTable)(x)).ID + " " + ((CEditorPostprocessTemplateTable)(x)).DisplayName(), ((CEditorPostprocessTemplateTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorPostprocessTemplateTable> _dataMap;

		private readonly List<CEditorPostprocessTemplateTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorPostprocessTemplateTable> DataMap => _dataMap;

		public List<CEditorPostprocessTemplateTable> DataList => _dataList;

		public CEditorPostprocessTemplateTable this[int key] => _dataMap[key];

		public TbCEditorPostprocessTemplateTable(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1800_default;
			__obf_state_1800_1:
				{
					CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = CEditorPostprocessTemplateTable.DeserializeCEditorPostprocessTemplateTable((ByteBuf)(_buf));
					_dataList.Add(cEditorPostprocessTemplateTable);
					_dataMap.Add(((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).ID, cEditorPostprocessTemplateTable);
					num2 -= 1;
					goto IL_0059;
				}
			__obf_state_1800_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorPostprocessTemplateTable>();
				_dataList = new List<CEditorPostprocessTemplateTable>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0059;
			__obf_state_1800_0:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1800_1;
				}
			IL_0059:
				goto __obf_state_1800_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CEditorPostprocessTemplateTable cEditorPostprocessTemplateTable = default;
						goto __obf_state_1801_default;
			__obf_state_1801_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1801_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEditorPostprocessTemplateTable)(_dataMap[((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00bd;
			__obf_state_1801_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEditorPostprocessTemplateTable = CEditorPostprocessTemplateTable.DeserializeCEditorPostprocessTemplateTable((ByteBuf)(_buf));
				if (!((TableBase<CEditorPostprocessTemplateTable>)(this)).AddItem((CEditorPostprocessTemplateTable)(cEditorPostprocessTemplateTable)))
				{
					goto __obf_state_1801_3;
				}
				goto IL_00bd;
			__obf_state_1801_1:
				num2 -= 1;
				goto IL_0097;
			__obf_state_1801_4:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1801_0;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1801_4;
			IL_00bd:
				goto __obf_state_1801_1;


		}

		public override bool AddItem(CEditorPostprocessTemplateTable item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CEditorPostprocessTemplateTable)(item)).ID, item)) ? 3 : 1);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorPostprocessTemplateTable item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CEditorPostprocessTemplateTable)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CEditorPostprocessTemplateTable> list = default;
			Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorPostprocessTemplateTable> list2;
				Func<CEditorPostprocessTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorPostprocessTemplateTable x) => new ValueDropdownItem(((CEditorPostprocessTemplateTable)(x)).ID + " " + ((CEditorPostprocessTemplateTable)(x)).DisplayName(), ((CEditorPostprocessTemplateTable)(x)).ID));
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
						return ((IEnumerable<CEditorPostprocessTemplateTable>)(list)).Select((Func<CEditorPostprocessTemplateTable, ValueDropdownItem>)(func));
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

		public CEditorPostprocessTemplateTable GetOrDefault(int key)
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

		public CEditorPostprocessTemplateTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorPostprocessTemplateTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorPostprocessTemplateTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorPostprocessTemplateTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorPostprocessTemplateTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
