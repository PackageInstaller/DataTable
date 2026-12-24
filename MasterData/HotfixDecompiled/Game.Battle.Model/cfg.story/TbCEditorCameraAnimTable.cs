namespace cfg.story
{
	public class TbCEditorCameraAnimTable : TableBase<CEditorCameraAnimTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorCameraAnimTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorCameraAnimTable x)
			{
				return new ValueDropdownItem(((CEditorCameraAnimTable)(x)).ID + " " + ((CEditorCameraAnimTable)(x)).DisplayName(), ((CEditorCameraAnimTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorCameraAnimTable> _dataMap;

		private readonly List<CEditorCameraAnimTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorCameraAnimTable> DataMap => _dataMap;

		public List<CEditorCameraAnimTable> DataList => _dataList;

		public CEditorCameraAnimTable this[int key] => _dataMap[key];

		public TbCEditorCameraAnimTable(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1785_default;
			__obf_state_1785_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorCameraAnimTable>();
				_dataList = new List<CEditorCameraAnimTable>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1785_0:
				{
					CEditorCameraAnimTable cEditorCameraAnimTable = CEditorCameraAnimTable.DeserializeCEditorCameraAnimTable((ByteBuf)(_buf));
					_dataList.Add(cEditorCameraAnimTable);
					_dataMap.Add(((CEditorCameraAnimTable)(cEditorCameraAnimTable)).ID, cEditorCameraAnimTable);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1785_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1785_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1785_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CEditorCameraAnimTable cEditorCameraAnimTable = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorCameraAnimTable)(_dataMap[((CEditorCameraAnimTable)(cEditorCameraAnimTable)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0040;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorCameraAnimTable = CEditorCameraAnimTable.DeserializeCEditorCameraAnimTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorCameraAnimTable>)(this)).AddItem((CEditorCameraAnimTable)(cEditorCameraAnimTable)))
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0040:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CEditorCameraAnimTable item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CEditorCameraAnimTable)(item)).ID, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorCameraAnimTable item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				case 1:
					_dataMap.Remove(((CEditorCameraAnimTable)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEditorCameraAnimTable> list = default;
			Func<CEditorCameraAnimTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorCameraAnimTable> list2;
				Func<CEditorCameraAnimTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorCameraAnimTable x) => new ValueDropdownItem(((CEditorCameraAnimTable)(x)).ID + " " + ((CEditorCameraAnimTable)(x)).DisplayName(), ((CEditorCameraAnimTable)(x)).ID));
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
						return ((IEnumerable<CEditorCameraAnimTable>)(list)).Select((Func<CEditorCameraAnimTable, ValueDropdownItem>)(func));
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

		public CEditorCameraAnimTable GetOrDefault(int key)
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

		public CEditorCameraAnimTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorCameraAnimTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorCameraAnimTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorCameraAnimTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorCameraAnimTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
