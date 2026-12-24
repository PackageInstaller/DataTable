namespace cfg.story
{
	public class TbCEditorBodyAssets : TableBase<CEditorBodyAssetsTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBodyAssetsTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorBodyAssetsTable x)
			{
				return new ValueDropdownItem(((CEditorBodyAssetsTable)(x)).ID + " " + ((CEditorBodyAssetsTable)(x)).DisplayName(), ((CEditorBodyAssetsTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorBodyAssetsTable> _dataMap;

		private readonly List<CEditorBodyAssetsTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorBodyAssetsTable> DataMap => _dataMap;

		public List<CEditorBodyAssetsTable> DataList => _dataList;

		public CEditorBodyAssetsTable this[int key] => _dataMap[key];

		public TbCEditorBodyAssets(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CEditorBodyAssetsTable cEditorBodyAssetsTable = CEditorBodyAssetsTable.DeserializeCEditorBodyAssetsTable((ByteBuf)(_buf));
					_dataList.Add(cEditorBodyAssetsTable);
					_dataMap.Add(((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).ID, cEditorBodyAssetsTable);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorBodyAssetsTable>();
					_dataList = new List<CEditorBodyAssetsTable>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					if (num2 > 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
						goto __obf_state_1782_default;
			__obf_state_1782_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_00a1;
			__obf_state_1782_2:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CEditorBodyAssetsTable)(_dataMap[((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0096;
			__obf_state_1782_4:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1782_0;
				}
				return;
			__obf_state_1782_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a1;
			__obf_state_1782_0:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorBodyAssetsTable = CEditorBodyAssetsTable.DeserializeCEditorBodyAssetsTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorBodyAssetsTable>)(this)).AddItem((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)))
					{
						goto __obf_state_1782_2;
					}
					goto IL_0096;
				}
			IL_00a1:
				goto __obf_state_1782_4;
			IL_0096:
				goto __obf_state_1782_1;


		}

		public override bool AddItem(CEditorBodyAssetsTable item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CEditorBodyAssetsTable)(item)).ID, item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorBodyAssetsTable item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CEditorBodyAssetsTable)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CEditorBodyAssetsTable> list = default;
			Func<CEditorBodyAssetsTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorBodyAssetsTable> list2;
				Func<CEditorBodyAssetsTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorBodyAssetsTable x) => new ValueDropdownItem(((CEditorBodyAssetsTable)(x)).ID + " " + ((CEditorBodyAssetsTable)(x)).DisplayName(), ((CEditorBodyAssetsTable)(x)).ID));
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
						return ((IEnumerable<CEditorBodyAssetsTable>)(list)).Select((Func<CEditorBodyAssetsTable, ValueDropdownItem>)(func));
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

		public CEditorBodyAssetsTable GetOrDefault(int key)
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

		public CEditorBodyAssetsTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorBodyAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyAssetsTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorBodyAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyAssetsTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
