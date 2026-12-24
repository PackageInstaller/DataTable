namespace cfg.action
{
	public class TbChapter : TableBase<CChapter>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChapter, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CChapter x)
			{
				return new ValueDropdownItem((((CChapter)(x)).ID, ((CChapter)(x)).Round).ToString() + " " + ((CChapter)(x)).DisplayName(), (((CChapter)(x)).ID, ((CChapter)(x)).Round));
			}
		}

		private readonly List<CChapter> _dataList;

		private Dictionary<(int, int), CChapter> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CChapter> DataList => _dataList;

		public TbChapter(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 <= 0) ? 2 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<CChapter>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0042;
				case 1:
				{
					CChapter item = CChapter.DeserializeCChapter((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0042;
				}
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CChapter>();
						List<CChapter>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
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
								CChapter current = enumerator.Current;
								_dataMapUnion.Add((((CChapter)(current)).ID, ((CChapter)(current)).Round), current);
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
					IL_0042:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CChapter cChapter = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00ca;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cChapter = CChapter.DeserializeCChapter((ByteBuf)(_buf));
					if (!((TableBase<CChapter>)(this)).AddItem((CChapter)(cChapter)))
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CChapter)(_dataMapUnion[(((CChapter)(cChapter)).ID, ((CChapter)(cChapter)).Round)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					{
						num2 -= 1;
						goto IL_00ca;
					}
					IL_00ca:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CChapter> list = default;
			Func<CChapter, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChapter> list2;
				Func<CChapter, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CChapter x) => new ValueDropdownItem((((CChapter)(x)).ID, ((CChapter)(x)).Round).ToString() + " " + ((CChapter)(x)).DisplayName(), (((CChapter)(x)).ID, ((CChapter)(x)).Round)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
						return ((IEnumerable<CChapter>)(list)).Select((Func<CChapter, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CChapter item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataMapUnion.TryAdd((((CChapter)(item)).ID, ((CChapter)(item)).Round), item) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CChapter item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMapUnion.Remove((((CChapter)(item)).ID, ((CChapter)(item)).Round));
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CChapter Get(int ID, int Round)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ID, Round), out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChapter)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChapter>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChapter)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
