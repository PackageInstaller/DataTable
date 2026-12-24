namespace cfg.EditorUIName
{
	public class TbEditorUIName : TableBase<CEditorUINameMap>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorUINameMap, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorUINameMap x)
			{
				return new ValueDropdownItem(((CEditorUINameMap)(x)).UIName + " " + ((CEditorUINameMap)(x)).DisplayName(), ((CEditorUINameMap)(x)).UIName);
			}
		}

		private readonly Dictionary<string, CEditorUINameMap> _dataMap;

		private readonly List<CEditorUINameMap> _dataList;

		public override string NameSpace => "EditorUIName";

		public Dictionary<string, CEditorUINameMap> DataMap => _dataMap;

		public List<CEditorUINameMap> DataList => _dataList;

		public CEditorUINameMap this[string key] => _dataMap[key];

		public TbEditorUIName(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CEditorUINameMap cEditorUINameMap = CEditorUINameMap.DeserializeCEditorUINameMap((ByteBuf)(_buf));
					_dataList.Add(cEditorUINameMap);
					_dataMap.Add(((CEditorUINameMap)(cEditorUINameMap)).UIName, cEditorUINameMap);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<string, CEditorUINameMap>();
					_dataList = new List<CEditorUINameMap>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CEditorUINameMap cEditorUINameMap = default;
						goto __obf_state_1640_default;
			__obf_state_1640_4:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00b5;
			__obf_state_1640_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEditorUINameMap = CEditorUINameMap.DeserializeCEditorUINameMap((ByteBuf)(_buf));
				if (!((TableBase<CEditorUINameMap>)(this)).AddItem((CEditorUINameMap)(cEditorUINameMap)))
				{
					goto __obf_state_1640_0;
				}
				goto IL_004e;
			__obf_state_1640_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEditorUINameMap)(_dataMap[((CEditorUINameMap)(cEditorUINameMap)).UIName])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004e;
			__obf_state_1640_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00b5;
			__obf_state_1640_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1640_2;
					}
					return;
				}
			IL_00b5:
				goto __obf_state_1640_1;
			IL_004e:
				goto __obf_state_1640_4;


		}

		public override bool AddItem(CEditorUINameMap item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CEditorUINameMap)(item)).UIName, item) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorUINameMap item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 2:
					_dataMap.Remove(((CEditorUINameMap)(item)).UIName);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CEditorUINameMap, ValueDropdownItem> func = default;
			List<CEditorUINameMap> list = default;
			while (true)
			{
				List<CEditorUINameMap> list2;
				Func<CEditorUINameMap, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorUINameMap x) => new ValueDropdownItem(((CEditorUINameMap)(x)).UIName + " " + ((CEditorUINameMap)(x)).DisplayName(), ((CEditorUINameMap)(x)).UIName));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorUINameMap>)(list)).Select((Func<CEditorUINameMap, ValueDropdownItem>)(func));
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

		public CEditorUINameMap GetOrDefault(string key)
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

		public CEditorUINameMap Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorUINameMap>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorUINameMap)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorUINameMap>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorUINameMap)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
