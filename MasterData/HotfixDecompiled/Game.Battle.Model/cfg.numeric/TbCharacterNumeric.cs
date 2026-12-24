namespace cfg.numeric
{
	public class TbCharacterNumeric : TableBase<CCharacterNumeric>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCharacterNumeric, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CCharacterNumeric x)
			{
				return new ValueDropdownItem((((cfg.numeric.CCharacterNumeric)(x)).Id, ((cfg.numeric.CCharacterNumeric)(x)).Level).ToString() + " " + ((cfg.numeric.CCharacterNumeric)(x)).DisplayName(), (((cfg.numeric.CCharacterNumeric)(x)).Id, ((cfg.numeric.CCharacterNumeric)(x)).Level));
			}
		}

		private readonly List<CCharacterNumeric> _dataList;

		private Dictionary<(int, int), CCharacterNumeric> _dataMapUnion;

		public override string NameSpace => "numeric";

		public List<CCharacterNumeric> DataList => _dataList;

		public TbCharacterNumeric(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CCharacterNumeric item = cfg.numeric.CCharacterNumeric.DeserializeCCharacterNumeric((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0073;
				}
				case 0:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				default:
					base..ctor();
					_dataList = new List<CCharacterNumeric>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0073;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CCharacterNumeric>();
						List<CCharacterNumeric>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CCharacterNumeric current = enumerator.Current;
								_dataMapUnion.Add((((cfg.numeric.CCharacterNumeric)(current)).Id, ((cfg.numeric.CCharacterNumeric)(current)).Level), current);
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
					IL_0073:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			CCharacterNumeric cCharacterNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 -= 1;
					break;
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.numeric.CCharacterNumeric)(_dataMapUnion[(((cfg.numeric.CCharacterNumeric)(cCharacterNumeric)).Id, ((cfg.numeric.CCharacterNumeric)(cCharacterNumeric)).Level)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0040;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCharacterNumeric = cfg.numeric.CCharacterNumeric.DeserializeCCharacterNumeric((ByteBuf)(_buf));
					if (!((TableBase<cfg.numeric.CCharacterNumeric>)(this)).AddItem((cfg.numeric.CCharacterNumeric)(cCharacterNumeric)))
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					{
						if (num2 > ExprUtility.Multiply((-1691519837), (0)))
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0040:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCharacterNumeric> list = default;
			Func<CCharacterNumeric, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCharacterNumeric> list2;
				Func<CCharacterNumeric, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CCharacterNumeric x) => new ValueDropdownItem((((cfg.numeric.CCharacterNumeric)(x)).Id, ((cfg.numeric.CCharacterNumeric)(x)).Level).ToString() + " " + ((cfg.numeric.CCharacterNumeric)(x)).DisplayName(), (((cfg.numeric.CCharacterNumeric)(x)).Id, ((cfg.numeric.CCharacterNumeric)(x)).Level)));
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
						return ((IEnumerable<cfg.numeric.CCharacterNumeric>)(list)).Select((Func<cfg.numeric.CCharacterNumeric, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CCharacterNumeric item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMapUnion.TryAdd((((cfg.numeric.CCharacterNumeric)(item)).Id, ((cfg.numeric.CCharacterNumeric)(item)).Level), item) ? 2 : 3);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCharacterNumeric item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMapUnion.Remove((((cfg.numeric.CCharacterNumeric)(item)).Id, ((cfg.numeric.CCharacterNumeric)(item)).Level));
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CCharacterNumeric Get(int id, int level)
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
				List<CCharacterNumeric>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.CCharacterNumeric)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCharacterNumeric>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.CCharacterNumeric)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
