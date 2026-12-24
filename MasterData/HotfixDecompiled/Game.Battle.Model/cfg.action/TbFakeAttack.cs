namespace cfg.action
{
	public class TbFakeAttack : TableBase<CFakeAttack>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFakeAttack, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CFakeAttack x)
			{
				return new ValueDropdownItem((((CFakeAttack)(x)).OwnerID, ((CFakeAttack)(x)).Id).ToString() + " " + ((CFakeAttack)(x)).DisplayName(), (((CFakeAttack)(x)).OwnerID, ((CFakeAttack)(x)).Id));
			}
		}

		private readonly List<CFakeAttack> _dataList;

		private Dictionary<(int, int), CFakeAttack> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CFakeAttack> DataList => _dataList;

		public TbFakeAttack(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CFakeAttack>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0048;
				case 3:
					num = ((num2 <= 0) ? 0 : 1);
					break;
				case 1:
				{
					CFakeAttack item = CFakeAttack.DeserializeCFakeAttack((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0048;
				}
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, int), CFakeAttack>();
						List<CFakeAttack>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CFakeAttack current = enumerator.Current;
								_dataMapUnion.Add((((CFakeAttack)(current)).OwnerID, ((CFakeAttack)(current)).Id), current);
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
					IL_0048:
					num = 3;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CFakeAttack cFakeAttack = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					num2 -= 1;
					goto IL_0092;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CFakeAttack)(_dataMapUnion[(((CFakeAttack)(cFakeAttack)).OwnerID, ((CFakeAttack)(cFakeAttack)).Id)])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cFakeAttack = CFakeAttack.DeserializeCFakeAttack((ByteBuf)(_buf));
					if (!((TableBase<CFakeAttack>)(this)).AddItem((CFakeAttack)(cFakeAttack)))
					{
						num = 0;
						continue;
					}
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_0092;
					}
					IL_0092:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CFakeAttack> list = default;
			Func<CFakeAttack, ValueDropdownItem> func = default;
			while (true)
			{
				List<CFakeAttack> list2;
				Func<CFakeAttack, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CFakeAttack x) => new ValueDropdownItem((((CFakeAttack)(x)).OwnerID, ((CFakeAttack)(x)).Id).ToString() + " " + ((CFakeAttack)(x)).DisplayName(), (((CFakeAttack)(x)).OwnerID, ((CFakeAttack)(x)).Id)));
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
						return ((IEnumerable<CFakeAttack>)(list)).Select((Func<CFakeAttack, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CFakeAttack item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataMapUnion.TryAdd((((CFakeAttack)(item)).OwnerID, ((CFakeAttack)(item)).Id), item) ? 3 : 2);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CFakeAttack item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMapUnion.Remove((((CFakeAttack)(item)).OwnerID, ((CFakeAttack)(item)).Id));
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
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

		public CFakeAttack Get(int ownerID, int id)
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
				List<CFakeAttack>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFakeAttack)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFakeAttack>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFakeAttack)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
