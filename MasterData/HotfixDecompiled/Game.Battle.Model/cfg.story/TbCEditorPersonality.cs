namespace cfg.story
{
	public class TbCEditorPersonality : TableBase<CEditorPersonality>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorPersonality, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEditorPersonality x)
			{
				return new ValueDropdownItem(((CEditorPersonality)(x)).ID + " " + ((CEditorPersonality)(x)).DisplayName(), ((CEditorPersonality)(x)).ID);
			}
		}

		private readonly Dictionary<int, CEditorPersonality> _dataMap;

		private readonly List<CEditorPersonality> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CEditorPersonality> DataMap => _dataMap;

		public List<CEditorPersonality> DataList => _dataList;

		public CEditorPersonality this[int key] => _dataMap[key];

		public TbCEditorPersonality(ByteBuf _buf)
		{
			int num = 2;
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
					num = 0;
					continue;
				case 0:
				{
					CEditorPersonality cEditorPersonality = CEditorPersonality.DeserializeCEditorPersonality((ByteBuf)(_buf));
					_dataList.Add(cEditorPersonality);
					_dataMap.Add(((CEditorPersonality)(cEditorPersonality)).ID, cEditorPersonality);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CEditorPersonality>();
					_dataList = new List<CEditorPersonality>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CEditorPersonality cEditorPersonality = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0087;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CEditorPersonality)(_dataMap[((CEditorPersonality)(cEditorPersonality)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num3 -= 1;
					goto IL_0087;
				case 3:
					if (num3 > 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cEditorPersonality = CEditorPersonality.DeserializeCEditorPersonality((ByteBuf)(_buf));
						if (!((TableBase<CEditorPersonality>)(this)).AddItem((CEditorPersonality)(cEditorPersonality)))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0087:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CEditorPersonality item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CEditorPersonality)(item)).ID, item) ? 3 : 2);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEditorPersonality item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((CEditorPersonality)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CEditorPersonality> list = default;
			Func<CEditorPersonality, ValueDropdownItem> func = default;
			while (true)
			{
				List<CEditorPersonality> list2;
				Func<CEditorPersonality, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEditorPersonality x) => new ValueDropdownItem(((CEditorPersonality)(x)).ID + " " + ((CEditorPersonality)(x)).DisplayName(), ((CEditorPersonality)(x)).ID));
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
						return ((IEnumerable<CEditorPersonality>)(list)).Select((Func<CEditorPersonality, ValueDropdownItem>)(func));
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

		public CEditorPersonality GetOrDefault(int key)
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

		public CEditorPersonality Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEditorPersonality>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorPersonality)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEditorPersonality>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEditorPersonality)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
