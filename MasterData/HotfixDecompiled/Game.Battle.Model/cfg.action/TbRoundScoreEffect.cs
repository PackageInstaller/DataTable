namespace cfg.action
{
	public class TbRoundScoreEffect : TableBase<CRoundScoreEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRoundScoreEffect, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CRoundScoreEffect x)
			{
				return new ValueDropdownItem((((CRoundScoreEffect)(x)).ScoreLeft, ((CRoundScoreEffect)(x)).ScoreRight, ((CRoundScoreEffect)(x)).LastLeft, ((CRoundScoreEffect)(x)).LastRight).ToString() + " " + ((CRoundScoreEffect)(x)).DisplayName(), (((CRoundScoreEffect)(x)).ScoreLeft, ((CRoundScoreEffect)(x)).ScoreRight, ((CRoundScoreEffect)(x)).LastLeft, ((CRoundScoreEffect)(x)).LastRight));
			}
		}

		private readonly List<CRoundScoreEffect> _dataList;

		private Dictionary<(int, int, int, int), CRoundScoreEffect> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CRoundScoreEffect> DataList => _dataList;

		public TbRoundScoreEffect(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CRoundScoreEffect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0032;
				case 1:
				{
					CRoundScoreEffect item = CRoundScoreEffect.DeserializeCRoundScoreEffect((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0032;
				}
				case 3:
					num = ((num2 <= 0) ? 2 : 1);
					break;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int, int, int), CRoundScoreEffect>();
						List<CRoundScoreEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CRoundScoreEffect current = enumerator.Current;
								_dataMapUnion.Add((((CRoundScoreEffect)(current)).ScoreLeft, ((CRoundScoreEffect)(current)).ScoreRight, ((CRoundScoreEffect)(current)).LastLeft, ((CRoundScoreEffect)(current)).LastRight), current);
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
			int num2 = default;
			CRoundScoreEffect cRoundScoreEffect = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cRoundScoreEffect = CRoundScoreEffect.DeserializeCRoundScoreEffect((ByteBuf)(_buf));
					if (!((TableBase<CRoundScoreEffect>)(this)).AddItem((CRoundScoreEffect)(cRoundScoreEffect)))
					{
						num = 2;
						continue;
					}
					goto IL_00a8;
				case 3:
					num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 1:
					if (num3 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((CRoundScoreEffect)(_dataMapUnion[(((CRoundScoreEffect)(cRoundScoreEffect)).ScoreLeft, ((CRoundScoreEffect)(cRoundScoreEffect)).ScoreRight, ((CRoundScoreEffect)(cRoundScoreEffect)).LastLeft, ((CRoundScoreEffect)(cRoundScoreEffect)).LastRight)])).ReDeserialize((ByteBuf)(_buf));
						goto IL_00a8;
					}
					IL_00a8:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CRoundScoreEffect> list = default;
			Func<CRoundScoreEffect, ValueDropdownItem> func = default;
			while (true)
			{
				List<CRoundScoreEffect> list2;
				Func<CRoundScoreEffect, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CRoundScoreEffect x) => new ValueDropdownItem((((CRoundScoreEffect)(x)).ScoreLeft, ((CRoundScoreEffect)(x)).ScoreRight, ((CRoundScoreEffect)(x)).LastLeft, ((CRoundScoreEffect)(x)).LastRight).ToString() + " " + ((CRoundScoreEffect)(x)).DisplayName(), (((CRoundScoreEffect)(x)).ScoreLeft, ((CRoundScoreEffect)(x)).ScoreRight, ((CRoundScoreEffect)(x)).LastLeft, ((CRoundScoreEffect)(x)).LastRight)));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<CRoundScoreEffect>)(list)).Select((Func<CRoundScoreEffect, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CRoundScoreEffect item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CRoundScoreEffect)(item)).ScoreLeft, ((CRoundScoreEffect)(item)).ScoreRight, ((CRoundScoreEffect)(item)).LastLeft, ((CRoundScoreEffect)(item)).LastRight), item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CRoundScoreEffect item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataMapUnion.Remove((((CRoundScoreEffect)(item)).ScoreLeft, ((CRoundScoreEffect)(item)).ScoreRight, ((CRoundScoreEffect)(item)).LastLeft, ((CRoundScoreEffect)(item)).LastRight));
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CRoundScoreEffect Get(int ScoreLeft, int ScoreRight, int LastLeft, int LastRight)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ScoreLeft, ScoreRight, LastLeft, LastRight), out var value))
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
				List<CRoundScoreEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRoundScoreEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRoundScoreEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRoundScoreEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
