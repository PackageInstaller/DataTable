namespace cfg.action
{
	public class TbPerformAction : TableBase<CPerformAction>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPerformAction, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CPerformAction x)
			{
				return new ValueDropdownItem((((CPerformAction)(x)).OwnerID, ((CPerformAction)(x)).Id).ToString() + " " + ((CPerformAction)(x)).DisplayName(), (((CPerformAction)(x)).OwnerID, ((CPerformAction)(x)).Id));
			}
		}

		private readonly List<CPerformAction> _dataList;

		private Dictionary<(int, int), CPerformAction> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CPerformAction> DataList => _dataList;

		public TbPerformAction(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CPerformAction item = CPerformAction.DeserializeCPerformAction((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_005a;
				}
				default:
					base..ctor();
					_dataList = new List<CPerformAction>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_005a;
				case 0:
					num = ((num2 <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 1);
					break;
				case 2:
					{
						_dataMapUnion = new Dictionary<(int, int), CPerformAction>();
						List<CPerformAction>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CPerformAction current = enumerator.Current;
								_dataMapUnion.Add((((CPerformAction)(current)).OwnerID, ((CPerformAction)(current)).Id), current);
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
					IL_005a:
					num = 0;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CPerformAction cPerformAction = default;
						goto __obf_state_1903_default;
			__obf_state_1903_2:
				if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1903_3;
			__obf_state_1903_0:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((CPerformAction)(_dataMapUnion[(((CPerformAction)(cPerformAction)).OwnerID, ((CPerformAction)(cPerformAction)).Id)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0025;
			__obf_state_1903_1:
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_004c;
			__obf_state_1903_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004c;
			__obf_state_1903_3:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cPerformAction = CPerformAction.DeserializeCPerformAction((ByteBuf)(_buf));
					if (!((TableBase<CPerformAction>)(this)).AddItem((CPerformAction)(cPerformAction)))
					{
						goto __obf_state_1903_0;
					}
					goto IL_0025;
				}
			IL_004c:
				goto __obf_state_1903_2;
			IL_0025:
				goto __obf_state_1903_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CPerformAction> list = default;
			Func<CPerformAction, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPerformAction> list2;
				Func<CPerformAction, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CPerformAction x) => new ValueDropdownItem((((CPerformAction)(x)).OwnerID, ((CPerformAction)(x)).Id).ToString() + " " + ((CPerformAction)(x)).DisplayName(), (((CPerformAction)(x)).OwnerID, ((CPerformAction)(x)).Id)));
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
						return ((IEnumerable<CPerformAction>)(list)).Select((Func<CPerformAction, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override bool AddItem(CPerformAction item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMapUnion.TryAdd((((CPerformAction)(item)).OwnerID, ((CPerformAction)(item)).Id), item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPerformAction item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMapUnion.Remove((((CPerformAction)(item)).OwnerID, ((CPerformAction)(item)).Id));
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CPerformAction Get(int ownerID, int id)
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
				List<CPerformAction>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformAction)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPerformAction>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformAction)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
