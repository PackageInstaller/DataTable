namespace cfg.story
{
	public class TbCEditorFaceEmote : TableBase<CEditorFaceEmote>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorFaceEmote, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorFaceEmote x)
			{
				return new ValueDropdownItem(((CEditorFaceEmote)(x)).ID + " " + ((CEditorFaceEmote)(x)).DisplayName(), ((CEditorFaceEmote)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorFaceEmote> _dataMap;

		private readonly List<CEditorFaceEmote> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorFaceEmote> DataMap => _dataMap;

		public List<CEditorFaceEmote> DataList => _dataList;

		public CEditorFaceEmote this[int key] => _dataMap[key];

		public TbCEditorFaceEmote(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1790_default;
			__obf_state_1790_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEditorFaceEmote>();
				_dataList = new List<CEditorFaceEmote>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008b;
			__obf_state_1790_1:
				{
					CEditorFaceEmote cEditorFaceEmote = CEditorFaceEmote.DeserializeCEditorFaceEmote((ByteBuf)(_buf));
					_dataList.Add(cEditorFaceEmote);
					_dataMap.Add(((CEditorFaceEmote)(cEditorFaceEmote)).ID, cEditorFaceEmote);
					num2 -= 1;
					goto IL_008b;
				}
			__obf_state_1790_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1790_1;
				}
			IL_008b:
				goto __obf_state_1790_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CEditorFaceEmote cEditorFaceEmote = default;
			int num2 = default;
						goto __obf_state_1791_default;
			__obf_state_1791_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cEditorFaceEmote = CEditorFaceEmote.DeserializeCEditorFaceEmote((ByteBuf)(_buf));
				if (!((TableBase<CEditorFaceEmote>)(this)).AddItem((CEditorFaceEmote)(cEditorFaceEmote)))
				{
					goto __obf_state_1791_0;
				}
				goto IL_0080;
			__obf_state_1791_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0058;
			__obf_state_1791_2:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1791_4;
			__obf_state_1791_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CEditorFaceEmote)(_dataMap[((CEditorFaceEmote)(cEditorFaceEmote)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0080;
			__obf_state_1791_1:
				{
					num2 -= 1;
					goto IL_0058;
				}
			IL_0080:
				goto __obf_state_1791_1;
			IL_0058:
				goto __obf_state_1791_2;


		}

		public override bool AddItem(CEditorFaceEmote item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CEditorFaceEmote)(item)).ID, item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorFaceEmote item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CEditorFaceEmote)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CEditorFaceEmote, ValueDropdownItem> func = default;
			List<CEditorFaceEmote> list = default;
			while (true)
			{
				List<CEditorFaceEmote> list2;
				Func<CEditorFaceEmote, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorFaceEmote x) => new ValueDropdownItem(((CEditorFaceEmote)(x)).ID + " " + ((CEditorFaceEmote)(x)).DisplayName(), ((CEditorFaceEmote)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CEditorFaceEmote>)(list)).Select((Func<CEditorFaceEmote, ValueDropdownItem>)(func));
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

		public CEditorFaceEmote GetOrDefault(int key)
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

		public CEditorFaceEmote Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorFaceEmote>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceEmote)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorFaceEmote>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorFaceEmote)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
