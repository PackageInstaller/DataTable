namespace cfg.Style
{
	public class TBCharacterStyleDetail : TableBase<CCharacterStyleDetail>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterStyleDetail, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterStyleDetail x)
			{
				return new ValueDropdownItem((((CCharacterStyleDetail)(x)).ConfigID, ((CCharacterStyleDetail)(x)).StyleID, ((CCharacterStyleDetail)(x)).Level).ToString() + " " + ((CCharacterStyleDetail)(x)).DisplayName(), (((CCharacterStyleDetail)(x)).ConfigID, ((CCharacterStyleDetail)(x)).StyleID, ((CCharacterStyleDetail)(x)).Level));
			}
		}

		private readonly List<CCharacterStyleDetail> _dataList;

		private Dictionary<(int, int, int), CCharacterStyleDetail> _dataMapUnion;

		public override string NameSpace => "Style";

		public List<CCharacterStyleDetail> DataList => _dataList;

		public TBCharacterStyleDetail(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= 0) ? 0 : 3);
					break;
				default:
					base..ctor();
					_dataList = new List<CCharacterStyleDetail>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0030;
				case 3:
				{
					CCharacterStyleDetail item = CCharacterStyleDetail.DeserializeCCharacterStyleDetail((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0030;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int, int), CCharacterStyleDetail>();
						List<CCharacterStyleDetail>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								CCharacterStyleDetail current = enumerator.Current;
								_dataMapUnion.Add((((CCharacterStyleDetail)(current)).ConfigID, ((CCharacterStyleDetail)(current)).StyleID, ((CCharacterStyleDetail)(current)).Level), current);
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
					IL_0030:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			CCharacterStyleDetail cCharacterStyleDetail = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCharacterStyleDetail)(_dataMapUnion[(((CCharacterStyleDetail)(cCharacterStyleDetail)).ConfigID, ((CCharacterStyleDetail)(cCharacterStyleDetail)).StyleID, ((CCharacterStyleDetail)(cCharacterStyleDetail)).Level)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c8;
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterStyleDetail = CCharacterStyleDetail.DeserializeCCharacterStyleDetail((ByteBuf)(_buf));
					if (!((TableBase<CCharacterStyleDetail>)(this)).AddItem((CCharacterStyleDetail)(cCharacterStyleDetail)))
					{
						num = 3;
						continue;
					}
					goto IL_00c8;
				case 0:
					num2 -= 1;
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_00c8:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CCharacterStyleDetail, ValueDropdownItem> func = default;
			List<CCharacterStyleDetail> list = default;
			while (true)
			{
				List<CCharacterStyleDetail> list2;
				Func<CCharacterStyleDetail, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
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
					func2 = (<>c.<>9__6_0 = (CCharacterStyleDetail x) => new ValueDropdownItem((((CCharacterStyleDetail)(x)).ConfigID, ((CCharacterStyleDetail)(x)).StyleID, ((CCharacterStyleDetail)(x)).Level).ToString() + " " + ((CCharacterStyleDetail)(x)).DisplayName(), (((CCharacterStyleDetail)(x)).ConfigID, ((CCharacterStyleDetail)(x)).StyleID, ((CCharacterStyleDetail)(x)).Level)));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CCharacterStyleDetail>)(list)).Select((Func<CCharacterStyleDetail, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterStyleDetail item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CCharacterStyleDetail)(item)).ConfigID, ((CCharacterStyleDetail)(item)).StyleID, ((CCharacterStyleDetail)(item)).Level), item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterStyleDetail item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMapUnion.Remove((((CCharacterStyleDetail)(item)).ConfigID, ((CCharacterStyleDetail)(item)).StyleID, ((CCharacterStyleDetail)(item)).Level));
					return (byte)(1) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCharacterStyleDetail Get(int configID, int StyleID, int Level)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((configID, StyleID, Level), out var value))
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
				List<CCharacterStyleDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterStyleDetail)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterStyleDetail>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCharacterStyleDetail)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
