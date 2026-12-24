namespace cfg.CommentaryVoice
{
	public class TbCommentaryVoice : TableBase<CCommentaryVoice>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommentaryVoice, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCommentaryVoice x)
			{
				return new ValueDropdownItem(((CCommentaryVoice)(x)).Id + " " + ((CCommentaryVoice)(x)).DisplayName(), ((CCommentaryVoice)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCommentaryVoice> _dataMap;

		private readonly List<CCommentaryVoice> _dataList;

		public override string NameSpace => "CommentaryVoice";

		public Dictionary<int, CCommentaryVoice> DataMap => _dataMap;

		public List<CCommentaryVoice> DataList => _dataList;

		public CCommentaryVoice this[int key] => _dataMap[key];

		public TbCommentaryVoice(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CCommentaryVoice cCommentaryVoice = CCommentaryVoice.DeserializeCCommentaryVoice((ByteBuf)(_buf));
					_dataList.Add(cCommentaryVoice);
					_dataMap.Add(((CCommentaryVoice)(cCommentaryVoice)).Id, cCommentaryVoice);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCommentaryVoice>();
					_dataList = new List<CCommentaryVoice>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			CCommentaryVoice cCommentaryVoice = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num3 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCommentaryVoice = CCommentaryVoice.DeserializeCCommentaryVoice((ByteBuf)(_buf));
					if (!((TableBase<CCommentaryVoice>)(this)).AddItem((CCommentaryVoice)(cCommentaryVoice)))
					{
						num = 4;
						continue;
					}
					goto IL_0083;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 4:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CCommentaryVoice)(_dataMap[((CCommentaryVoice)(cCommentaryVoice)).Id])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0083;
					}
					IL_0083:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCommentaryVoice item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((CCommentaryVoice)(item)).Id, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommentaryVoice item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CCommentaryVoice)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCommentaryVoice, ValueDropdownItem> func = default;
			List<CCommentaryVoice> list = default;
			while (true)
			{
				List<CCommentaryVoice> list2;
				Func<CCommentaryVoice, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCommentaryVoice x) => new ValueDropdownItem(((CCommentaryVoice)(x)).Id + " " + ((CCommentaryVoice)(x)).DisplayName(), ((CCommentaryVoice)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CCommentaryVoice>)(list)).Select((Func<CCommentaryVoice, ValueDropdownItem>)(func));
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

		public CCommentaryVoice GetOrDefault(int key)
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

		public CCommentaryVoice Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCommentaryVoice>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommentaryVoice)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommentaryVoice>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommentaryVoice)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
