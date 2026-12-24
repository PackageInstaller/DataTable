namespace cfg.story
{
	public class TbCEditorHandheldTable : TableBase<CEditorHandheldTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorHandheldTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorHandheldTable x)
			{
				return new ValueDropdownItem(((CEditorHandheldTable)(x)).ID + " " + ((CEditorHandheldTable)(x)).DisplayName(), ((CEditorHandheldTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorHandheldTable> _dataMap;

		private readonly List<CEditorHandheldTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorHandheldTable> DataMap => _dataMap;

		public List<CEditorHandheldTable> DataList => _dataList;

		public CEditorHandheldTable this[int key] => _dataMap[key];

		public TbCEditorHandheldTable(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1793_default;
			__obf_state_1793_0:
				{
					CEditorHandheldTable cEditorHandheldTable = CEditorHandheldTable.DeserializeCEditorHandheldTable((ByteBuf)(_buf));
					_dataList.Add(cEditorHandheldTable);
					_dataMap.Add(((CEditorHandheldTable)(cEditorHandheldTable)).ID, cEditorHandheldTable);
					num2 -= 1;
					goto IL_0069;
				}
			__obf_state_1793_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorHandheldTable>();
				_dataList = new List<CEditorHandheldTable>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0069;
			__obf_state_1793_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1793_0;
					}
					return;
				}
			IL_0069:
				goto __obf_state_1793_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			CEditorHandheldTable cEditorHandheldTable = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorHandheldTable = CEditorHandheldTable.DeserializeCEditorHandheldTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorHandheldTable>)(this)).AddItem((CEditorHandheldTable)(cEditorHandheldTable)))
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 2:
					num3 -= 1;
					break;
				case 0:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CEditorHandheldTable)(_dataMap[((CEditorHandheldTable)(cEditorHandheldTable)).ID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0091;
					}
					IL_0091:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CEditorHandheldTable item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CEditorHandheldTable)(item)).ID, item) ? 0 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorHandheldTable item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CEditorHandheldTable)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CEditorHandheldTable> list = default;
			Func<CEditorHandheldTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorHandheldTable> list2;
				Func<CEditorHandheldTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorHandheldTable x) => new ValueDropdownItem(((CEditorHandheldTable)(x)).ID + " " + ((CEditorHandheldTable)(x)).DisplayName(), ((CEditorHandheldTable)(x)).ID));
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
						return ((IEnumerable<CEditorHandheldTable>)(list)).Select((Func<CEditorHandheldTable, ValueDropdownItem>)(func));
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

		public CEditorHandheldTable GetOrDefault(int key)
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

		public CEditorHandheldTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorHandheldTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorHandheldTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorHandheldTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorHandheldTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
