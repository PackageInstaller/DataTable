namespace cfg.Board
{
	public class TbChessCell : TableBase<CChessCell>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChessCell, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CChessCell x)
			{
				return new ValueDropdownItem((((CChessCell)(x)).Type, ((CChessCell)(x)).Rarity).ToString() + " " + ((CChessCell)(x)).DisplayName(), (((CChessCell)(x)).Type, ((CChessCell)(x)).Rarity));
			}
		}

		private readonly List<CChessCell> _dataList;

		private Dictionary<(ECellType, ERarityType), CChessCell> _dataMapUnion;

		public override string NameSpace => "Board";

		public List<CChessCell> DataList => _dataList;

		public TbChessCell(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CChessCell item = CChessCell.DeserializeCChessCell((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009e;
				}
				default:
					base..ctor();
					_dataList = new List<CChessCell>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009e;
				case 1:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(ECellType, ERarityType), CChessCell>();
						List<CChessCell>.Enumerator enumerator = _dataList.GetEnumerator();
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
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									break;
								}
								CChessCell current = enumerator.Current;
								_dataMapUnion.Add((((CChessCell)(current)).Type, ((CChessCell)(current)).Rarity), current);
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
					IL_009e:
					num = 1;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CChessCell cChessCell = default;
						goto __obf_state_1962_default;
			__obf_state_1962_1:
				num2 -= 1;
				goto IL_00cb;
			__obf_state_1962_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CChessCell)(_dataMapUnion[(((CChessCell)(cChessCell)).Type, ((CChessCell)(cChessCell)).Rarity)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007f;
			__obf_state_1962_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cChessCell = CChessCell.DeserializeCChessCell((ByteBuf)(_buf));
				if (!((TableBase<CChessCell>)(this)).AddItem((CChessCell)(cChessCell)))
				{
					goto __obf_state_1962_2;
				}
				goto IL_007f;
			__obf_state_1962_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00cb;
			__obf_state_1962_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1962_0;
					}
					return;
				}
			IL_00cb:
				goto __obf_state_1962_4;
			IL_007f:
				goto __obf_state_1962_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CChessCell> list = default;
			Func<CChessCell, ValueDropdownItem> func = default;
			while (true)
			{
				List<CChessCell> list2;
				Func<CChessCell, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CChessCell x) => new ValueDropdownItem((((CChessCell)(x)).Type, ((CChessCell)(x)).Rarity).ToString() + " " + ((CChessCell)(x)).DisplayName(), (((CChessCell)(x)).Type, ((CChessCell)(x)).Rarity)));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<CChessCell>)(list)).Select((Func<CChessCell, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CChessCell item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMapUnion.TryAdd((((CChessCell)(item)).Type, ((CChessCell)(item)).Rarity), item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CChessCell item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMapUnion.Remove((((CChessCell)(item)).Type, ((CChessCell)(item)).Rarity));
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CChessCell Get(ECellType Type, ERarityType Rarity)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Type, Rarity), out var value))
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
				List<CChessCell>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChessCell)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CChessCell>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CChessCell)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
