namespace cfg.action
{
	public class TbSpChapter : TableBase<CSpChapter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSpChapter, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSpChapter x)
			{
				return new ValueDropdownItem(((CSpChapter)(x)).Id + " " + ((CSpChapter)(x)).DisplayName(), ((CSpChapter)(x)).Id);
			}
		}

		private readonly Dictionary<int, CSpChapter> _dataMap;

		private readonly List<CSpChapter> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CSpChapter> DataMap => _dataMap;

		public List<CSpChapter> DataList => _dataList;

		public CSpChapter this[int key] => _dataMap[key];

		public TbSpChapter(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1910_default;
			__obf_state_1910_1:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1910_2;
			__obf_state_1910_default:
				base..ctor();
				_dataMap = new Dictionary<int, CSpChapter>();
				_dataList = new List<CSpChapter>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1910_2:
				{
					CSpChapter cSpChapter = CSpChapter.DeserializeCSpChapter((ByteBuf)(_buf));
					_dataList.Add(cSpChapter);
					_dataMap.Add(((CSpChapter)(cSpChapter)).Id, cSpChapter);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1910_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CSpChapter cSpChapter = default;
			int num2 = default;
						goto __obf_state_1911_default;
			__obf_state_1911_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cSpChapter = CSpChapter.DeserializeCSpChapter((ByteBuf)(_buf));
				if (!((TableBase<CSpChapter>)(this)).AddItem((CSpChapter)(cSpChapter)))
				{
					goto __obf_state_1911_3;
				}
				goto IL_004a;
			__obf_state_1911_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CSpChapter)(_dataMap[((CSpChapter)(cSpChapter)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004a;
			__obf_state_1911_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005a;
			__obf_state_1911_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1911_4;
			__obf_state_1911_0:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_005a;
				}
			IL_004a:
				goto __obf_state_1911_0;
			IL_005a:
				goto __obf_state_1911_2;


		}

		public override bool AddItem(CSpChapter item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					num = (_dataMap.TryAdd(((CSpChapter)(item)).Id, item) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CSpChapter item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CSpChapter)(item)).Id);
					return (byte)(1) != 0;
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
			List<CSpChapter> list = default;
			Func<CSpChapter, ValueDropdownItem> func = default;
			while (true)
			{
				List<CSpChapter> list2;
				Func<CSpChapter, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CSpChapter x) => new ValueDropdownItem(((CSpChapter)(x)).Id + " " + ((CSpChapter)(x)).DisplayName(), ((CSpChapter)(x)).Id));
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
				case 1:
					{
						return ((IEnumerable<CSpChapter>)(list)).Select((Func<CSpChapter, ValueDropdownItem>)(func));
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

		public CSpChapter GetOrDefault(int key)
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

		public CSpChapter Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSpChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpChapter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSpChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpChapter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
