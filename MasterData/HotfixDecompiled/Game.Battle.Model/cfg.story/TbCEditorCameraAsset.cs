namespace cfg.story
{
	public class TbCEditorCameraAsset : TableBase<CEditorCameraAsset>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorCameraAsset, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorCameraAsset x)
			{
				return new ValueDropdownItem(((CEditorCameraAsset)(x)).ID + " " + ((CEditorCameraAsset)(x)).DisplayName(), ((CEditorCameraAsset)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorCameraAsset> _dataMap;

		private readonly List<CEditorCameraAsset> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorCameraAsset> DataMap => _dataMap;

		public List<CEditorCameraAsset> DataList => _dataList;

		public CEditorCameraAsset this[int key] => _dataMap[key];

		public TbCEditorCameraAsset(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1786_default;
			__obf_state_1786_1:
				{
					CEditorCameraAsset cEditorCameraAsset = CEditorCameraAsset.DeserializeCEditorCameraAsset((ByteBuf)(_buf));
					_dataList.Add(cEditorCameraAsset);
					_dataMap.Add(((CEditorCameraAsset)(cEditorCameraAsset)).ID, cEditorCameraAsset);
					num2 -= 1;
					goto IL_0022;
				}
			__obf_state_1786_0:
				if (num2 > 0)
				{
					goto __obf_state_1786_1;
				}
				return;
			__obf_state_1786_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CEditorCameraAsset>();
					_dataList = new List<CEditorCameraAsset>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1786_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			CEditorCameraAsset cEditorCameraAsset = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					num2 -= 1;
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorCameraAsset)(_dataMap[((CEditorCameraAsset)(cEditorCameraAsset)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorCameraAsset = CEditorCameraAsset.DeserializeCEditorCameraAsset((ByteBuf)(_buf));
					if (!((TableBase<CEditorCameraAsset>)(this)).AddItem((CEditorCameraAsset)(cEditorCameraAsset)))
					{
						num = 3;
						continue;
					}
					goto IL_0025;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0025:
					num = 2;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CEditorCameraAsset item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CEditorCameraAsset)(item)).ID, item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorCameraAsset item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CEditorCameraAsset)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEditorCameraAsset, ValueDropdownItem> func = default;
			List<CEditorCameraAsset> list = default;
			while (true)
			{
				List<CEditorCameraAsset> list2;
				Func<CEditorCameraAsset, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorCameraAsset x) => new ValueDropdownItem(((CEditorCameraAsset)(x)).ID + " " + ((CEditorCameraAsset)(x)).DisplayName(), ((CEditorCameraAsset)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CEditorCameraAsset>)(list)).Select((Func<CEditorCameraAsset, ValueDropdownItem>)(func));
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

		public CEditorCameraAsset GetOrDefault(int key)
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

		public CEditorCameraAsset Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorCameraAsset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorCameraAsset)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorCameraAsset>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorCameraAsset)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
