namespace cfg.story
{
	public class TbCEditorMouthAssets : TableBase<CEditorMouthAssets>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorMouthAssets, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorMouthAssets x)
			{
				return new ValueDropdownItem(((CEditorMouthAssets)(x)).ID + " " + ((CEditorMouthAssets)(x)).DisplayName(), ((CEditorMouthAssets)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorMouthAssets> _dataMap;

		private readonly List<CEditorMouthAssets> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorMouthAssets> DataMap => _dataMap;

		public List<CEditorMouthAssets> DataList => _dataList;

		public CEditorMouthAssets this[int key] => _dataMap[key];

		public TbCEditorMouthAssets(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1797_default;
			__obf_state_1797_0:
				{
					CEditorMouthAssets cEditorMouthAssets = CEditorMouthAssets.DeserializeCEditorMouthAssets((ByteBuf)(_buf));
					_dataList.Add(cEditorMouthAssets);
					_dataMap.Add(((CEditorMouthAssets)(cEditorMouthAssets)).ID, cEditorMouthAssets);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a5;
				}
			__obf_state_1797_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorMouthAssets>();
				_dataList = new List<CEditorMouthAssets>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a5;
			__obf_state_1797_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1797_0;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_1797_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_002a;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorMouthAssets)(_dataMap[((CEditorMouthAssets)(cEditorMouthAssets)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorMouthAssets = CEditorMouthAssets.DeserializeCEditorMouthAssets((ByteBuf)(_buf));
					if (!((TableBase<CEditorMouthAssets>)(this)).AddItem((CEditorMouthAssets)(cEditorMouthAssets)))
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 2:
					{
						if (num2 > 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_002a:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CEditorMouthAssets item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CEditorMouthAssets)(item)).ID, item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorMouthAssets item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataMap.Remove(((CEditorMouthAssets)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			int num = 0;
			Func<CEditorMouthAssets, ValueDropdownItem> func = default;
			List<CEditorMouthAssets> list = default;
			while (true)
			{
				List<CEditorMouthAssets> list2;
				Func<CEditorMouthAssets, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorMouthAssets x) => new ValueDropdownItem(((CEditorMouthAssets)(x)).ID + " " + ((CEditorMouthAssets)(x)).DisplayName(), ((CEditorMouthAssets)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorMouthAssets>)(list)).Select((Func<CEditorMouthAssets, ValueDropdownItem>)(func));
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

		public CEditorMouthAssets GetOrDefault(int key)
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

		public CEditorMouthAssets Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorMouthAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorMouthAssets)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorMouthAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorMouthAssets)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
