namespace cfg.story
{
	public class TbCEditorBreathMaskAssets : TableBase<CEditorBreathMaskAssetsTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBreathMaskAssetsTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorBreathMaskAssetsTable x)
			{
				return new ValueDropdownItem(((CEditorBreathMaskAssetsTable)(x)).ID + " " + ((CEditorBreathMaskAssetsTable)(x)).DisplayName(), ((CEditorBreathMaskAssetsTable)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorBreathMaskAssetsTable> _dataMap;

		private readonly List<CEditorBreathMaskAssetsTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorBreathMaskAssetsTable> DataMap => _dataMap;

		public List<CEditorBreathMaskAssetsTable> DataList => _dataList;

		public CEditorBreathMaskAssetsTable this[int key] => _dataMap[key];

		public TbCEditorBreathMaskAssets(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1784_default;
			__obf_state_1784_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorBreathMaskAssetsTable>();
				_dataList = new List<CEditorBreathMaskAssetsTable>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009b;
			__obf_state_1784_1:
				{
					CEditorBreathMaskAssetsTable cEditorBreathMaskAssetsTable = CEditorBreathMaskAssetsTable.DeserializeCEditorBreathMaskAssetsTable((ByteBuf)(_buf));
					_dataList.Add(cEditorBreathMaskAssetsTable);
					_dataMap.Add(((CEditorBreathMaskAssetsTable)(cEditorBreathMaskAssetsTable)).ID, cEditorBreathMaskAssetsTable);
					num2 -= 1;
					goto IL_009b;
				}
			__obf_state_1784_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1784_1;
				}
			IL_009b:
				goto __obf_state_1784_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CEditorBreathMaskAssetsTable cEditorBreathMaskAssetsTable = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorBreathMaskAssetsTable = CEditorBreathMaskAssetsTable.DeserializeCEditorBreathMaskAssetsTable((ByteBuf)(_buf));
					if (!((TableBase<CEditorBreathMaskAssetsTable>)(this)).AddItem((CEditorBreathMaskAssetsTable)(cEditorBreathMaskAssetsTable)))
					{
						num = 1;
						continue;
					}
					goto IL_008f;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorBreathMaskAssetsTable)(_dataMap[((CEditorBreathMaskAssetsTable)(cEditorBreathMaskAssetsTable)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_008f;
				case 2:
					num2 -= 1;
					break;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_008f:
					num = 2;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CEditorBreathMaskAssetsTable item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((CEditorBreathMaskAssetsTable)(item)).ID, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorBreathMaskAssetsTable item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CEditorBreathMaskAssetsTable)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CEditorBreathMaskAssetsTable> list = default;
			Func<CEditorBreathMaskAssetsTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorBreathMaskAssetsTable> list2;
				Func<CEditorBreathMaskAssetsTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorBreathMaskAssetsTable x) => new ValueDropdownItem(((CEditorBreathMaskAssetsTable)(x)).ID + " " + ((CEditorBreathMaskAssetsTable)(x)).DisplayName(), ((CEditorBreathMaskAssetsTable)(x)).ID));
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
						return ((IEnumerable<CEditorBreathMaskAssetsTable>)(list)).Select((Func<CEditorBreathMaskAssetsTable, ValueDropdownItem>)(func));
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

		public CEditorBreathMaskAssetsTable GetOrDefault(int key)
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

		public CEditorBreathMaskAssetsTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorBreathMaskAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBreathMaskAssetsTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorBreathMaskAssetsTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBreathMaskAssetsTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
