namespace cfg.buff
{
	public class TbBuffView : TableBase<CBuffView>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBuffView, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CBuffView x)
			{
				return new ValueDropdownItem((((CBuffView)(x)).Id, ((CBuffView)(x)).Level).ToString() + " " + ((CBuffView)(x)).DisplayName(), (((CBuffView)(x)).Id, ((CBuffView)(x)).Level));
			}
		}

		private readonly List<CBuffView> _dataList;

		private Dictionary<(int, int), CBuffView> _dataMapUnion;

		public override string NameSpace => "buff";

		public List<CBuffView> DataList => _dataList;

		public TbBuffView(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CBuffView item = CBuffView.DeserializeCBuffView((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0032;
				}
				case 3:
					num = ((num2 <= 0) ? 1 : 2);
					break;
				default:
					base..ctor();
					_dataList = new List<CBuffView>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0032;
				case 1:
					{
						_dataMapUnion = new Dictionary<(int, int), CBuffView>();
						List<CBuffView>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									break;
								}
								CBuffView current = enumerator.Current;
								_dataMapUnion.Add((((CBuffView)(current)).Id, ((CBuffView)(current)).Level), current);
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
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CBuffView cBuffView = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cBuffView = CBuffView.DeserializeCBuffView((ByteBuf)(_buf));
					if (!((TableBase<CBuffView>)(this)).AddItem((CBuffView)(cBuffView)))
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CBuffView)(_dataMapUnion[(((CBuffView)(cBuffView)).Id, ((CBuffView)(cBuffView)).Level)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_0022;
					}
					IL_0022:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CBuffView, ValueDropdownItem> func = default;
			List<CBuffView> list = default;
			while (true)
			{
				List<CBuffView> list2;
				Func<CBuffView, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CBuffView x) => new ValueDropdownItem((((CBuffView)(x)).Id, ((CBuffView)(x)).Level).ToString() + " " + ((CBuffView)(x)).DisplayName(), (((CBuffView)(x)).Id, ((CBuffView)(x)).Level)));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CBuffView>)(list)).Select((Func<CBuffView, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CBuffView item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMapUnion.TryAdd((((CBuffView)(item)).Id, ((CBuffView)(item)).Level), item)) ? 2 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBuffView item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				case 1:
					_dataMapUnion.Remove((((CBuffView)(item)).Id, ((CBuffView)(item)).Level));
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CBuffView Get(int id, int level)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((id, level), out var value))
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
				List<CBuffView>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffView)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBuffView>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffView)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
