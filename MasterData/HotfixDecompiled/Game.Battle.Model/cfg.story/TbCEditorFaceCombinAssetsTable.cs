namespace cfg.story
{
	public class TbCEditorFaceCombinAssetsTable : TableBase<CEditorFaceCombinAssetsTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorFaceCombinAssetsTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorFaceCombinAssetsTable x)
			{
				return new ValueDropdownItem(((CEditorFaceCombinAssetsTable)(x)).ID + " " + ((CEditorFaceCombinAssetsTable)(x)).DisplayName(), ((CEditorFaceCombinAssetsTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorFaceCombinAssetsTable> _dataMap;

		private readonly List<CEditorFaceCombinAssetsTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorFaceCombinAssetsTable> DataMap => _dataMap;

		public List<CEditorFaceCombinAssetsTable> DataList => _dataList;

		public CEditorFaceCombinAssetsTable this[int key] => _dataMap[key];

		public TbCEditorFaceCombinAssetsTable(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1788_default;
			__obf_state_1788_2:
				{
					CEditorFaceCombinAssetsTable cEditorFaceCombinAssetsTable = CEditorFaceCombinAssetsTable.DeserializeCEditorFaceCombinAssetsTable((ByteBuf)(_buf));
					_dataList.Add(cEditorFaceCombinAssetsTable);
					_dataMap.Add(((CEditorFaceCombinAssetsTable)(cEditorFaceCombinAssetsTable)).ID, cEditorFaceCombinAssetsTable);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				}
			__obf_state_1788_0:
				if (num2 > 0)
				{
					goto __obf_state_1788_2;
				}
				return;
			__obf_state_1788_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CEditorFaceCombinAssetsTable>();
					_dataList = new List<CEditorFaceCombinAssetsTable>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_1788_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CEditorFaceCombinAssetsTable cEditorFaceCombinAssetsTable = default;
						goto __obf_state_1789_default;
			__obf_state_1789_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1789_4;
			__obf_state_1789_1:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0022;
			__obf_state_1789_2:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CEditorFaceCombinAssetsTable)(_dataMap[((CEditorFaceCombinAssetsTable)(cEditorFaceCombinAssetsTable)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0048;
			__obf_state_1789_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1789_4:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorFaceCombinAssetsTable = CEditorFaceCombinAssetsTable.DeserializeCEditorFaceCombinAssetsTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorFaceCombinAssetsTable>)(this)).AddItem((CEditorFaceCombinAssetsTable)(cEditorFaceCombinAssetsTable)))
					{
						goto __obf_state_1789_2;
					}
					goto IL_0048;
				}
			IL_0048:
				goto __obf_state_1789_1;
			IL_0022:
				goto __obf_state_1789_3;


		}

		public override bool AddItem(CEditorFaceCombinAssetsTable item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataMap.TryAdd(((CEditorFaceCombinAssetsTable)(item)).ID, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorFaceCombinAssetsTable item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CEditorFaceCombinAssetsTable)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CEditorFaceCombinAssetsTable, ValueDropdownItem> func = default;
			List<CEditorFaceCombinAssetsTable> list = default;
			while (true)
			{
				List<CEditorFaceCombinAssetsTable> list2;
				Func<CEditorFaceCombinAssetsTable, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorFaceCombinAssetsTable x) => new ValueDropdownItem(((CEditorFaceCombinAssetsTable)(x)).ID + " " + ((CEditorFaceCombinAssetsTable)(x)).DisplayName(), ((CEditorFaceCombinAssetsTable)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CEditorFaceCombinAssetsTable>)(list)).Select((Func<CEditorFaceCombinAssetsTable, ValueDropdownItem>)(func));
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

		public CEditorFaceCombinAssetsTable GetOrDefault(int key)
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

		public CEditorFaceCombinAssetsTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorFaceCombinAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceCombinAssetsTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorFaceCombinAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceCombinAssetsTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
