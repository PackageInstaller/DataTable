namespace cfg.story
{
	public class TbCEditorNewMouthAssets : TableBase<CEditorNewMouthAssets>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorNewMouthAssets, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorNewMouthAssets x)
			{
				return new ValueDropdownItem(((CEditorNewMouthAssets)(x)).ID + " " + ((CEditorNewMouthAssets)(x)).DisplayName(), ((CEditorNewMouthAssets)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorNewMouthAssets> _dataMap;

		private readonly List<CEditorNewMouthAssets> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorNewMouthAssets> DataMap => _dataMap;

		public List<CEditorNewMouthAssets> DataList => _dataList;

		public CEditorNewMouthAssets this[int key] => _dataMap[key];

		public TbCEditorNewMouthAssets(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1799_default;
			__obf_state_1799_0:
				{
					CEditorNewMouthAssets cEditorNewMouthAssets = CEditorNewMouthAssets.DeserializeCEditorNewMouthAssets((ByteBuf)(_buf));
					_dataList.Add(cEditorNewMouthAssets);
					_dataMap.Add(((CEditorNewMouthAssets)(cEditorNewMouthAssets)).ID, cEditorNewMouthAssets);
					num2 -= 1;
					goto IL_001a;
				}
			__obf_state_1799_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorNewMouthAssets>();
				_dataList = new List<CEditorNewMouthAssets>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1799_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1799_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1799_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CEditorNewMouthAssets cEditorNewMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0040;
				case 3:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0040;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorNewMouthAssets = CEditorNewMouthAssets.DeserializeCEditorNewMouthAssets((ByteBuf)(_buf));
					if (!((TableBase<CEditorNewMouthAssets>)(this)).AddItem((CEditorNewMouthAssets)(cEditorNewMouthAssets)))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					if (num3 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CEditorNewMouthAssets)(_dataMap[((CEditorNewMouthAssets)(cEditorNewMouthAssets)).ID])).ReDeserialize((ByteBuf)(_buf));
						break;
					}
					IL_0040:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CEditorNewMouthAssets item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CEditorNewMouthAssets)(item)).ID, item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorNewMouthAssets item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CEditorNewMouthAssets)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CEditorNewMouthAssets, ValueDropdownItem> func = default;
			List<CEditorNewMouthAssets> list = default;
			while (true)
			{
				List<CEditorNewMouthAssets> list2;
				Func<CEditorNewMouthAssets, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorNewMouthAssets x) => new ValueDropdownItem(((CEditorNewMouthAssets)(x)).ID + " " + ((CEditorNewMouthAssets)(x)).DisplayName(), ((CEditorNewMouthAssets)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEditorNewMouthAssets>)(list)).Select((Func<CEditorNewMouthAssets, ValueDropdownItem>)(func));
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

		public CEditorNewMouthAssets GetOrDefault(int key)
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

		public CEditorNewMouthAssets Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorNewMouthAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorNewMouthAssets)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorNewMouthAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorNewMouthAssets)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
