namespace cfg.story
{
	public class TbCEditorSentiment : TableBase<CEditorSentiment>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorSentiment, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorSentiment x)
			{
				return new ValueDropdownItem(((CEditorSentiment)(x)).ID + " " + ((CEditorSentiment)(x)).DisplayName(), ((CEditorSentiment)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorSentiment> _dataMap;

		private readonly List<CEditorSentiment> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorSentiment> DataMap => _dataMap;

		public List<CEditorSentiment> DataList => _dataList;

		public CEditorSentiment this[int key] => _dataMap[key];

		public TbCEditorSentiment(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					CEditorSentiment cEditorSentiment = CEditorSentiment.DeserializeCEditorSentiment((ByteBuf)(_buf));
					_dataList.Add(cEditorSentiment);
					_dataMap.Add(((CEditorSentiment)(cEditorSentiment)).ID, cEditorSentiment);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorSentiment>();
					_dataList = new List<CEditorSentiment>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			CEditorSentiment cEditorSentiment = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cEditorSentiment = CEditorSentiment.DeserializeCEditorSentiment((ByteBuf)(_buf));
					if (!((TableBase<CEditorSentiment>)(this)).AddItem((CEditorSentiment)(cEditorSentiment)))
					{
						num = 2;
						continue;
					}
					goto IL_002a;
				case 3:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CEditorSentiment)(_dataMap[((CEditorSentiment)(cEditorSentiment)).ID])).ReDeserialize((ByteBuf)(_buf));
						goto IL_002a;
					}
					IL_002a:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CEditorSentiment item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CEditorSentiment)(item)).ID, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorSentiment item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((CEditorSentiment)(item)).ID);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEditorSentiment, ValueDropdownItem> func = default;
			List<CEditorSentiment> list = default;
			while (true)
			{
				List<CEditorSentiment> list2;
				Func<CEditorSentiment, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CEditorSentiment x) => new ValueDropdownItem(((CEditorSentiment)(x)).ID + " " + ((CEditorSentiment)(x)).DisplayName(), ((CEditorSentiment)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEditorSentiment>)(list)).Select((Func<CEditorSentiment, ValueDropdownItem>)(func));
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

		public CEditorSentiment GetOrDefault(int key)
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

		public CEditorSentiment Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorSentiment>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorSentiment)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorSentiment>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorSentiment)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
