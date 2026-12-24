namespace cfg.story
{
	public class TbCEditorBodyEmote : TableBase<CEditorBodyEmote>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBodyEmote, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorBodyEmote x)
			{
				return new ValueDropdownItem(((CEditorBodyEmote)(x)).ID + " " + ((CEditorBodyEmote)(x)).DisplayName(), ((CEditorBodyEmote)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorBodyEmote> _dataMap;

		private readonly List<CEditorBodyEmote> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorBodyEmote> DataMap => _dataMap;

		public List<CEditorBodyEmote> DataList => _dataList;

		public CEditorBodyEmote this[int key] => _dataMap[key];

		public TbCEditorBodyEmote(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					CEditorBodyEmote cEditorBodyEmote = CEditorBodyEmote.DeserializeCEditorBodyEmote((ByteBuf)(_buf));
					_dataList.Add(cEditorBodyEmote);
					_dataMap.Add(((CEditorBodyEmote)(cEditorBodyEmote)).ID, cEditorBodyEmote);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorBodyEmote>();
					_dataList = new List<CEditorBodyEmote>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CEditorBodyEmote cEditorBodyEmote = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorBodyEmote = CEditorBodyEmote.DeserializeCEditorBodyEmote((ByteBuf)(_buf));
					if (!((TableBase<CEditorBodyEmote>)(this)).AddItem((CEditorBodyEmote)(cEditorBodyEmote)))
					{
						num = 1;
						continue;
					}
					goto IL_00c9;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEditorBodyEmote)(_dataMap[((CEditorBodyEmote)(cEditorBodyEmote)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c9;
				case 3:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					return;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00c9:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CEditorBodyEmote item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CEditorBodyEmote)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorBodyEmote item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 3:
					_dataMap.Remove(((CEditorBodyEmote)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CEditorBodyEmote> list = default;
			Func<CEditorBodyEmote, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorBodyEmote> list2;
				Func<CEditorBodyEmote, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorBodyEmote x) => new ValueDropdownItem(((CEditorBodyEmote)(x)).ID + " " + ((CEditorBodyEmote)(x)).DisplayName(), ((CEditorBodyEmote)(x)).ID));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<CEditorBodyEmote>)(list)).Select((Func<CEditorBodyEmote, ValueDropdownItem>)(func));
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

		public CEditorBodyEmote GetOrDefault(int key)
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

		public CEditorBodyEmote Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorBodyEmote>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyEmote)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorBodyEmote>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorBodyEmote)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
