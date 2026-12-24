namespace cfg.action
{
	public class TbAttackCombo : TableBase<CAttackCombo>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAttackCombo, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CAttackCombo x)
			{
				return new ValueDropdownItem((((CAttackCombo)(x)).OwnerID, ((CAttackCombo)(x)).Id).ToString() + " " + ((CAttackCombo)(x)).DisplayName(), (((CAttackCombo)(x)).OwnerID, ((CAttackCombo)(x)).Id));
			}
		}

		private readonly List<CAttackCombo> _dataList;

		private Dictionary<(int, int), CAttackCombo> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CAttackCombo> DataList => _dataList;

		public TbAttackCombo(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CAttackCombo item = CAttackCombo.DeserializeCAttackCombo((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0079;
				}
				default:
					base..ctor();
					_dataList = new List<CAttackCombo>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0079;
				case 0:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 3 : 2);
					break;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CAttackCombo>();
						List<CAttackCombo>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CAttackCombo current = enumerator.Current;
								_dataMapUnion.Add((((CAttackCombo)(current)).OwnerID, ((CAttackCombo)(current)).Id), current);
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
					IL_0079:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CAttackCombo cAttackCombo = default;
						goto __obf_state_1893_default;
			__obf_state_1893_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1893_0;
			__obf_state_1893_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cAttackCombo = CAttackCombo.DeserializeCAttackCombo((ByteBuf)(_buf));
				if (!((TableBase<CAttackCombo>)(this)).AddItem((CAttackCombo)(cAttackCombo)))
				{
					goto __obf_state_1893_2;
				}
				goto IL_0022;
			__obf_state_1893_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004d;
			__obf_state_1893_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CAttackCombo)(_dataMapUnion[(((CAttackCombo)(cAttackCombo)).OwnerID, ((CAttackCombo)(cAttackCombo)).Id)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1893_1:
				{
					num2 -= 1;
					goto IL_004d;
				}
			IL_004d:
				goto __obf_state_1893_4;
			IL_0022:
				goto __obf_state_1893_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CAttackCombo> list = default;
			Func<CAttackCombo, ValueDropdownItem> func = default;
			while (true)
			{
				List<CAttackCombo> list2;
				Func<CAttackCombo, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CAttackCombo x) => new ValueDropdownItem((((CAttackCombo)(x)).OwnerID, ((CAttackCombo)(x)).Id).ToString() + " " + ((CAttackCombo)(x)).DisplayName(), (((CAttackCombo)(x)).OwnerID, ((CAttackCombo)(x)).Id)));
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
						return ((IEnumerable<CAttackCombo>)(list)).Select((Func<CAttackCombo, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CAttackCombo item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((!_dataMapUnion.TryAdd((((CAttackCombo)(item)).OwnerID, ((CAttackCombo)(item)).Id), item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CAttackCombo item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 0 : 1);
					break;
				case 0:
					_dataMapUnion.Remove((((CAttackCombo)(item)).OwnerID, ((CAttackCombo)(item)).Id));
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CAttackCombo Get(int ownerID, int id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ownerID, id), out var value))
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
				List<CAttackCombo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAttackCombo)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAttackCombo>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CAttackCombo)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
