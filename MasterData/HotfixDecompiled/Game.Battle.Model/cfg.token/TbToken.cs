namespace cfg.token
{
	public class TbToken : TableBase<CToken>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CToken, ValueDropdownItem> <>9__9_0;

			internal ValueDropdownItem <RefTbDropDown>b__9_0(CToken x)
			{
				return new ValueDropdownItem((((cfg.token.CToken)(x)).Type, ((cfg.token.CToken)(x)).State).ToString() + " " + ((cfg.token.CToken)(x)).DisplayName(), (((cfg.token.CToken)(x)).Type, ((cfg.token.CToken)(x)).State));
			}
		}

		private readonly Dictionary<cfg.numeric.ENumericId, int> _holdCaps;

		private readonly List<CToken> _dataList;

		private Dictionary<(ETokenType, int), CToken> _dataMapUnion;

		public override string NameSpace => "token";

		public List<CToken> DataList => _dataList;

		public int GetHoldCap(cfg.numeric.ENumericId id)
		{
			switch (0)
			{
			default:
			{
				if (!_holdCaps.TryGetValue(id, out var value))
				{
					return -1;
				}
				return value;
			}
			}
		}

		public IEnumerable<CToken> GetTokenList(ETokenFlag flag)
		{
			return ((cfg.token.ETokenFlag)((int)flag)).GetTokenList();
		}

		public TbToken(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					CToken item = cfg.token.CToken.DeserializeCToken((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0051;
				}
				case 2:
					num = ((num2 > 0) ? 3 : 0);
					break;
				default:
					_holdCaps = new Dictionary<cfg.numeric.ENumericId, int>();
					base..ctor();
					_dataList = new List<CToken>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0051;
				case 0:
					{
						_dataMapUnion = new Dictionary<(ETokenType, int), CToken>();
						List<CToken>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e8:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00cc;
										}
										num = 0;
										continue;
									}
									CToken current = enumerator.Current;
									_dataMapUnion.Add((((cfg.token.CToken)(current)).Type, ((cfg.token.CToken)(current)).State), current);
									goto IL_00e8;
									continue;
									end_IL_00cc:
									break;
								}
								break;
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
						switch (0)
						{
						}
						((cfg.token.TbToken)(this)).PostInit();
						return;
					}
					IL_0051:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CToken cToken = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cToken = cfg.token.CToken.DeserializeCToken((ByteBuf)(_buf));
					if (!((TableBase<cfg.token.CToken>)(this)).AddItem((cfg.token.CToken)(cToken)))
					{
						num = 0;
						break;
					}
					goto IL_007c;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0026;
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0026;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.token.CToken)(_dataMapUnion[(((cfg.token.CToken)(cToken)).Type, ((cfg.token.CToken)(cToken)).State)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_007c;
				case 5:
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				case 1:
					{
						((cfg.token.TbToken)(this)).PostInit();
						return;
					}
					IL_007c:
					num = 4;
					break;
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CToken, ValueDropdownItem> func = default;
			List<CToken> list = default;
			while (true)
			{
				List<CToken> list2;
				Func<CToken, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__9_0;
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
					func2 = (<>c.<>9__9_0 = (CToken x) => new ValueDropdownItem((((cfg.token.CToken)(x)).Type, ((cfg.token.CToken)(x)).State).ToString() + " " + ((cfg.token.CToken)(x)).DisplayName(), (((cfg.token.CToken)(x)).Type, ((cfg.token.CToken)(x)).State)));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.token.CToken>)(list)).Select((Func<cfg.token.CToken, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CToken item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMapUnion.TryAdd((((cfg.token.CToken)(item)).Type, ((cfg.token.CToken)(item)).State), item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CToken item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMapUnion.Remove((((cfg.token.CToken)(item)).Type, ((cfg.token.CToken)(item)).State));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CToken Get(ETokenType Type, int State)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Type, State), out var value))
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
				List<CToken>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.token.CToken)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CToken>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.token.CToken)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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

		private void PostInit()
		{
			switch (0)
			{
			default:
			{
				_holdCaps.Clear();
				List<CToken>.Enumerator enumerator = ((cfg.token.TbToken)(this)).DataList.GetEnumerator();
				try
				{
					CToken current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								_holdCaps[((cfg.token.CToken)(current)).HoldNum] = ((cfg.token.CToken)(current)).Max;
								break;
							case 1:
								if (((cfg.token.CToken)(current)).Max >= 0)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							default:
								current = enumerator.Current;
								if (((cfg.token.CToken)(current)).State == 0)
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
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
