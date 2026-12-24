namespace cfg.story
{
	public class TbBEditorStoryConfigTable : TableBase<BEditorStoryConfigTable>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BEditorStoryConfigTable, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(BEditorStoryConfigTable x)
			{
				return new ValueDropdownItem(((BEditorStoryConfigTable)(x)).ClipID + " " + ((BEditorStoryConfigTable)(x)).DisplayName(), ((BEditorStoryConfigTable)(x)).ClipID);
			}
		}

		private readonly Dictionary<int, BEditorStoryConfigTable> _dataMap;

		private readonly List<BEditorStoryConfigTable> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, BEditorStoryConfigTable> DataMap => _dataMap;

		public List<BEditorStoryConfigTable> DataList => _dataList;

		public BEditorStoryConfigTable this[int key] => _dataMap[key];

		public TbBEditorStoryConfigTable(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, BEditorStoryConfigTable>();
					_dataList = new List<BEditorStoryConfigTable>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					BEditorStoryConfigTable bEditorStoryConfigTable = BEditorStoryConfigTable.DeserializeBEditorStoryConfigTable((ByteBuf)(_buf));
					_dataList.Add(bEditorStoryConfigTable);
					_dataMap.Add(((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID, bEditorStoryConfigTable);
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			BEditorStoryConfigTable bEditorStoryConfigTable = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((BEditorStoryConfigTable)(_dataMap[((BEditorStoryConfigTable)(bEditorStoryConfigTable)).ClipID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0051;
				case 1:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 3;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					num3 -= 1;
					break;
				case 3:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						bEditorStoryConfigTable = BEditorStoryConfigTable.DeserializeBEditorStoryConfigTable((ByteBuf)(_buf));
						if (!((TableBase<BEditorStoryConfigTable>)(this)).AddItem((BEditorStoryConfigTable)(bEditorStoryConfigTable)))
						{
							num = 2;
							continue;
						}
						goto IL_0051;
					}
					IL_0051:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(BEditorStoryConfigTable item)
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
					num = (_dataMap.TryAdd(((BEditorStoryConfigTable)(item)).ClipID, item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(BEditorStoryConfigTable item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((BEditorStoryConfigTable)(item)).ClipID);
					return (byte)(1) != 0;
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
			int num = 2;
			List<BEditorStoryConfigTable> list = default;
			Func<BEditorStoryConfigTable, ValueDropdownItem> func = default;
			while (true)
			{
				List<BEditorStoryConfigTable> list2;
				Func<BEditorStoryConfigTable, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (BEditorStoryConfigTable x) => new ValueDropdownItem(((BEditorStoryConfigTable)(x)).ClipID + " " + ((BEditorStoryConfigTable)(x)).DisplayName(), ((BEditorStoryConfigTable)(x)).ClipID));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<BEditorStoryConfigTable>)(list)).Select((Func<BEditorStoryConfigTable, ValueDropdownItem>)(func));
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

		public BEditorStoryConfigTable GetOrDefault(int key)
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

		public BEditorStoryConfigTable Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<BEditorStoryConfigTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BEditorStoryConfigTable)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<BEditorStoryConfigTable>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BEditorStoryConfigTable)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
