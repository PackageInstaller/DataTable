namespace cfg.story
{
	public class TbCEditorNewEyeAndBrowAssets : TableBase<CEditorNewEyeAndBrowAssets>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorNewEyeAndBrowAssets, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorNewEyeAndBrowAssets x)
			{
				return new ValueDropdownItem(((CEditorNewEyeAndBrowAssets)(x)).ID + " " + ((CEditorNewEyeAndBrowAssets)(x)).DisplayName(), ((CEditorNewEyeAndBrowAssets)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorNewEyeAndBrowAssets> _dataMap;

		private readonly List<CEditorNewEyeAndBrowAssets> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorNewEyeAndBrowAssets> DataMap => _dataMap;

		public List<CEditorNewEyeAndBrowAssets> DataList => _dataList;

		public CEditorNewEyeAndBrowAssets this[int key] => _dataMap[key];

		public TbCEditorNewEyeAndBrowAssets(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1798_default;
			__obf_state_1798_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorNewEyeAndBrowAssets>();
				_dataList = new List<CEditorNewEyeAndBrowAssets>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1798_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1798_2;
				}
				return;
			__obf_state_1798_2:
				{
					CEditorNewEyeAndBrowAssets cEditorNewEyeAndBrowAssets = CEditorNewEyeAndBrowAssets.DeserializeCEditorNewEyeAndBrowAssets((ByteBuf)(_buf));
					_dataList.Add(cEditorNewEyeAndBrowAssets);
					_dataMap.Add(((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).ID, cEditorNewEyeAndBrowAssets);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1798_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			CEditorNewEyeAndBrowAssets cEditorNewEyeAndBrowAssets = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorNewEyeAndBrowAssets = CEditorNewEyeAndBrowAssets.DeserializeCEditorNewEyeAndBrowAssets((ByteBuf)(_buf));
					if (!((TableBase<CEditorNewEyeAndBrowAssets>)(this)).AddItem((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)))
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorNewEyeAndBrowAssets)(_dataMap[((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0060;
				case 1:
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0060:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CEditorNewEyeAndBrowAssets item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CEditorNewEyeAndBrowAssets)(item)).ID, item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorNewEyeAndBrowAssets item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CEditorNewEyeAndBrowAssets)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CEditorNewEyeAndBrowAssets, ValueDropdownItem> func = default;
			List<CEditorNewEyeAndBrowAssets> list = default;
			while (true)
			{
				List<CEditorNewEyeAndBrowAssets> list2;
				Func<CEditorNewEyeAndBrowAssets, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorNewEyeAndBrowAssets x) => new ValueDropdownItem(((CEditorNewEyeAndBrowAssets)(x)).ID + " " + ((CEditorNewEyeAndBrowAssets)(x)).DisplayName(), ((CEditorNewEyeAndBrowAssets)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorNewEyeAndBrowAssets>)(list)).Select((Func<CEditorNewEyeAndBrowAssets, ValueDropdownItem>)(func));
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

		public CEditorNewEyeAndBrowAssets GetOrDefault(int key)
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

		public CEditorNewEyeAndBrowAssets Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorNewEyeAndBrowAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorNewEyeAndBrowAssets)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorNewEyeAndBrowAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorNewEyeAndBrowAssets)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
