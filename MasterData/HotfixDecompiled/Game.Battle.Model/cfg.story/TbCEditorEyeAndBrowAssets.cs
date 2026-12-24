namespace cfg.story
{
	public class TbCEditorEyeAndBrowAssets : TableBase<CEditorEyeAndBrowAssets>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorEyeAndBrowAssets, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorEyeAndBrowAssets x)
			{
				return new ValueDropdownItem(((CEditorEyeAndBrowAssets)(x)).ID + " " + ((CEditorEyeAndBrowAssets)(x)).DisplayName(), ((CEditorEyeAndBrowAssets)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorEyeAndBrowAssets> _dataMap;

		private readonly List<CEditorEyeAndBrowAssets> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorEyeAndBrowAssets> DataMap => _dataMap;

		public List<CEditorEyeAndBrowAssets> DataList => _dataList;

		public CEditorEyeAndBrowAssets this[int key] => _dataMap[key];

		public TbCEditorEyeAndBrowAssets(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1787_default;
			__obf_state_1787_1:
				{
					CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = CEditorEyeAndBrowAssets.DeserializeCEditorEyeAndBrowAssets((ByteBuf)(_buf));
					_dataList.Add(cEditorEyeAndBrowAssets);
					_dataMap.Add(((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).ID, cEditorEyeAndBrowAssets);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00b0;
				}
			__obf_state_1787_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorEyeAndBrowAssets>();
				_dataList = new List<CEditorEyeAndBrowAssets>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00b0;
			__obf_state_1787_2:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1787_1;
				}
			IL_00b0:
				goto __obf_state_1787_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 1:
					num3 -= 1;
					goto IL_0022;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CEditorEyeAndBrowAssets)(_dataMap[((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 2:
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cEditorEyeAndBrowAssets = CEditorEyeAndBrowAssets.DeserializeCEditorEyeAndBrowAssets((ByteBuf)(_buf));
						if (!((TableBase<CEditorEyeAndBrowAssets>)(this)).AddItem((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)))
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_0022:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CEditorEyeAndBrowAssets item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CEditorEyeAndBrowAssets)(item)).ID, item) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorEyeAndBrowAssets item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CEditorEyeAndBrowAssets)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CEditorEyeAndBrowAssets, ValueDropdownItem> func = default;
			List<CEditorEyeAndBrowAssets> list = default;
			while (true)
			{
				List<CEditorEyeAndBrowAssets> list2;
				Func<CEditorEyeAndBrowAssets, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorEyeAndBrowAssets x) => new ValueDropdownItem(((CEditorEyeAndBrowAssets)(x)).ID + " " + ((CEditorEyeAndBrowAssets)(x)).DisplayName(), ((CEditorEyeAndBrowAssets)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorEyeAndBrowAssets>)(list)).Select((Func<CEditorEyeAndBrowAssets, ValueDropdownItem>)(func));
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

		public CEditorEyeAndBrowAssets GetOrDefault(int key)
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

		public CEditorEyeAndBrowAssets Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorEyeAndBrowAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorEyeAndBrowAssets)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorEyeAndBrowAssets>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorEyeAndBrowAssets)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
