namespace cfg.story
{
	public class TbCEditorBreathAssets : TableBase<CEditorBreathAssetsTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBreathAssetsTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorBreathAssetsTable x)
			{
				return new ValueDropdownItem(((CEditorBreathAssetsTable)(x)).ID + " " + ((CEditorBreathAssetsTable)(x)).DisplayName(), ((CEditorBreathAssetsTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorBreathAssetsTable> _dataMap;

		private readonly List<CEditorBreathAssetsTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorBreathAssetsTable> DataMap => _dataMap;

		public List<CEditorBreathAssetsTable> DataList => _dataList;

		public CEditorBreathAssetsTable this[int key] => _dataMap[key];

		public TbCEditorBreathAssets(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					CEditorBreathAssetsTable cEditorBreathAssetsTable = CEditorBreathAssetsTable.DeserializeCEditorBreathAssetsTable((ByteBuf)(_buf));
					_dataList.Add(cEditorBreathAssetsTable);
					_dataMap.Add(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).ID, cEditorBreathAssetsTable);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorBreathAssetsTable>();
					_dataList = new List<CEditorBreathAssetsTable>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
						goto __obf_state_1783_default;
			__obf_state_1783_1:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_008a;
			__obf_state_1783_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cEditorBreathAssetsTable = CEditorBreathAssetsTable.DeserializeCEditorBreathAssetsTable((ByteBuf)(_buf));
				if (!((TableBase<CEditorBreathAssetsTable>)(this)).AddItem((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)))
				{
					goto __obf_state_1783_2;
				}
				goto IL_0095;
			__obf_state_1783_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008a;
			__obf_state_1783_0:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1783_4;
			__obf_state_1783_2:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CEditorBreathAssetsTable)(_dataMap[((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0095;
				}
			IL_008a:
				goto __obf_state_1783_0;
			IL_0095:
				goto __obf_state_1783_1;


		}

		public override bool AddItem(CEditorBreathAssetsTable item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CEditorBreathAssetsTable)(item)).ID, item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorBreathAssetsTable item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CEditorBreathAssetsTable)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
			Func<CEditorBreathAssetsTable, ValueDropdownItem> func = default;
			List<CEditorBreathAssetsTable> list = default;
			while (true)
			{
				List<CEditorBreathAssetsTable> list2;
				Func<CEditorBreathAssetsTable, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorBreathAssetsTable x) => new ValueDropdownItem(((CEditorBreathAssetsTable)(x)).ID + " " + ((CEditorBreathAssetsTable)(x)).DisplayName(), ((CEditorBreathAssetsTable)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEditorBreathAssetsTable>)(list)).Select((Func<CEditorBreathAssetsTable, ValueDropdownItem>)(func));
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

		public CEditorBreathAssetsTable GetOrDefault(int key)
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

		public CEditorBreathAssetsTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorBreathAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBreathAssetsTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorBreathAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBreathAssetsTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
