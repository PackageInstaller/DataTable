namespace cfg.story
{
	public class TbCEditorLightTemplateTable : TableBase<CEditorLightTemplateTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorLightTemplateTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorLightTemplateTable x)
			{
				return new ValueDropdownItem(((CEditorLightTemplateTable)(x)).ID + " " + ((CEditorLightTemplateTable)(x)).DisplayName(), ((CEditorLightTemplateTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorLightTemplateTable> _dataMap;

		private readonly List<CEditorLightTemplateTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorLightTemplateTable> DataMap => _dataMap;

		public List<CEditorLightTemplateTable> DataList => _dataList;

		public CEditorLightTemplateTable this[int key] => _dataMap[key];

		public TbCEditorLightTemplateTable(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1795_default;
			__obf_state_1795_0:
				{
					CEditorLightTemplateTable cEditorLightTemplateTable = CEditorLightTemplateTable.DeserializeCEditorLightTemplateTable((ByteBuf)(_buf));
					_dataList.Add(cEditorLightTemplateTable);
					_dataMap.Add(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).ID, cEditorLightTemplateTable);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				}
			__obf_state_1795_1:
				if (num2 > 0)
				{
					goto __obf_state_1795_0;
				}
				return;
			__obf_state_1795_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CEditorLightTemplateTable>();
					_dataList = new List<CEditorLightTemplateTable>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_1795_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CEditorLightTemplateTable cEditorLightTemplateTable = default;
						goto __obf_state_1796_default;
			__obf_state_1796_0:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1796_3;
			__obf_state_1796_1:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_006f;
			__obf_state_1796_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006f;
			__obf_state_1796_4:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CEditorLightTemplateTable)(_dataMap[((CEditorLightTemplateTable)(cEditorLightTemplateTable)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0067;
			__obf_state_1796_3:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorLightTemplateTable = CEditorLightTemplateTable.DeserializeCEditorLightTemplateTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorLightTemplateTable>)(this)).AddItem((CEditorLightTemplateTable)(cEditorLightTemplateTable)))
					{
						goto __obf_state_1796_4;
					}
					goto IL_0067;
				}
			IL_0067:
				goto __obf_state_1796_1;
			IL_006f:
				goto __obf_state_1796_0;


		}

		public override bool AddItem(CEditorLightTemplateTable item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((CEditorLightTemplateTable)(item)).ID, item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorLightTemplateTable item)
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
					_dataMap.Remove(((CEditorLightTemplateTable)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEditorLightTemplateTable> list = default;
			Func<CEditorLightTemplateTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorLightTemplateTable> list2;
				Func<CEditorLightTemplateTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorLightTemplateTable x) => new ValueDropdownItem(((CEditorLightTemplateTable)(x)).ID + " " + ((CEditorLightTemplateTable)(x)).DisplayName(), ((CEditorLightTemplateTable)(x)).ID));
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
				case 1:
					{
						return ((IEnumerable<CEditorLightTemplateTable>)(list)).Select((Func<CEditorLightTemplateTable, ValueDropdownItem>)(func));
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

		public CEditorLightTemplateTable GetOrDefault(int key)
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

		public CEditorLightTemplateTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorLightTemplateTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((CEditorLightTemplateTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorLightTemplateTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						((CEditorLightTemplateTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
