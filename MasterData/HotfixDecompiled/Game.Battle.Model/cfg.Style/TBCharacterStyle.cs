namespace cfg.Style
{
	public class TBCharacterStyle : TableBase<CCharacterStyle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterStyle, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterStyle x)
			{
				return new ValueDropdownItem((((cfg.Style.CCharacterStyle)(x)).ConfigID, ((cfg.Style.CCharacterStyle)(x)).StyleID).ToString() + " " + ((cfg.Style.CCharacterStyle)(x)).DisplayName(), (((cfg.Style.CCharacterStyle)(x)).ConfigID, ((cfg.Style.CCharacterStyle)(x)).StyleID));
			}
		}

		private readonly List<CCharacterStyle> _dataList;

		private Dictionary<(int, int), CCharacterStyle> _dataMapUnion;

		public override string NameSpace => "Style";

		public List<CCharacterStyle> DataList => _dataList;

		public TBCharacterStyle(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CCharacterStyle item = cfg.Style.CCharacterStyle.DeserializeCCharacterStyle((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0092;
				}
				case 3:
					num = ((num2 <= 0) ? 1 : 2);
					break;
				default:
					base..ctor();
					_dataList = new List<CCharacterStyle>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0092;
				case 1:
					{
						_dataMapUnion = new Dictionary<(int, int), CCharacterStyle>();
						List<CCharacterStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCharacterStyle current = enumerator.Current;
								_dataMapUnion.Add((((cfg.Style.CCharacterStyle)(current)).ConfigID, ((cfg.Style.CCharacterStyle)(current)).StyleID), current);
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
					IL_0092:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			int num2 = default;
			CCharacterStyle cCharacterStyle = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					num3 = ExprUtility.Subtract((num3), (1));
					break;
				case 1:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterStyle = cfg.Style.CCharacterStyle.DeserializeCCharacterStyle((ByteBuf)(_buf));
					if (!((TableBase<cfg.Style.CCharacterStyle>)(this)).AddItem((cfg.Style.CCharacterStyle)(cCharacterStyle)))
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.Style.CCharacterStyle)(_dataMapUnion[(((cfg.Style.CCharacterStyle)(cCharacterStyle)).ConfigID, ((cfg.Style.CCharacterStyle)(cCharacterStyle)).StyleID)])).ReDeserialize((ByteBuf)(_buf));
						goto IL_0051;
					}
					IL_0051:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCharacterStyle> list = default;
			Func<CCharacterStyle, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterStyle> list2;
				Func<CCharacterStyle, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCharacterStyle x) => new ValueDropdownItem((((cfg.Style.CCharacterStyle)(x)).ConfigID, ((cfg.Style.CCharacterStyle)(x)).StyleID).ToString() + " " + ((cfg.Style.CCharacterStyle)(x)).DisplayName(), (((cfg.Style.CCharacterStyle)(x)).ConfigID, ((cfg.Style.CCharacterStyle)(x)).StyleID)));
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
						return ((IEnumerable<cfg.Style.CCharacterStyle>)(list)).Select((Func<cfg.Style.CCharacterStyle, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterStyle item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMapUnion.TryAdd((((cfg.Style.CCharacterStyle)(item)).ConfigID, ((cfg.Style.CCharacterStyle)(item)).StyleID), item)) ? 2 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterStyle item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMapUnion.Remove((((cfg.Style.CCharacterStyle)(item)).ConfigID, ((cfg.Style.CCharacterStyle)(item)).StyleID));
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

		public CCharacterStyle Get(int configID, int StyleID)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((configID, StyleID), out var value))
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
				List<CCharacterStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Style.CCharacterStyle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Style.CCharacterStyle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
