namespace cfg.action
{
	public class TbPerformActionPriority : TableBase<CPerformActionPriority>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPerformActionPriority, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CPerformActionPriority x)
			{
				return new ValueDropdownItem((((CPerformActionPriority)(x)).OwnerID, ((CPerformActionPriority)(x)).Type).ToString() + " " + ((CPerformActionPriority)(x)).DisplayName(), (((CPerformActionPriority)(x)).OwnerID, ((CPerformActionPriority)(x)).Type));
			}
		}

		private readonly List<CPerformActionPriority> _dataList;

		private Dictionary<(int, cfg.Perform.EPerformType), CPerformActionPriority> _dataMapUnion;

		public override string NameSpace => "action";

		public List<CPerformActionPriority> DataList => _dataList;

		public TbPerformActionPriority(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataList = new List<CPerformActionPriority>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0048;
				case 1:
				{
					CPerformActionPriority item = CPerformActionPriority.DeserializeCPerformActionPriority((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= 1;
					goto IL_0048;
				}
				case 3:
					num = ((num2 > 0) ? 1 : 0);
					break;
				case 0:
					{
						_dataMapUnion = new Dictionary<(int, cfg.Perform.EPerformType), CPerformActionPriority>();
						List<CPerformActionPriority>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CPerformActionPriority current = enumerator.Current;
								_dataMapUnion.Add((((CPerformActionPriority)(current)).OwnerID, ((CPerformActionPriority)(current)).Type), current);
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
			int num3 = default;
			CPerformActionPriority cPerformActionPriority = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cPerformActionPriority = CPerformActionPriority.DeserializeCPerformActionPriority((ByteBuf)(_buf));
					if (!((TableBase<CPerformActionPriority>)(this)).AddItem((CPerformActionPriority)(cPerformActionPriority)))
					{
						num = 0;
						continue;
					}
					goto IL_0025;
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CPerformActionPriority)(_dataMapUnion[(((CPerformActionPriority)(cPerformActionPriority)).OwnerID, ((CPerformActionPriority)(cPerformActionPriority)).Type)])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_0025:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CPerformActionPriority> list = default;
			Func<CPerformActionPriority, ValueDropdownItem> func = default;
			while (true)
			{
				List<CPerformActionPriority> list2;
				Func<CPerformActionPriority, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CPerformActionPriority x) => new ValueDropdownItem((((CPerformActionPriority)(x)).OwnerID, ((CPerformActionPriority)(x)).Type).ToString() + " " + ((CPerformActionPriority)(x)).DisplayName(), (((CPerformActionPriority)(x)).OwnerID, ((CPerformActionPriority)(x)).Type)));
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
						return ((IEnumerable<CPerformActionPriority>)(list)).Select((Func<CPerformActionPriority, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CPerformActionPriority item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CPerformActionPriority)(item)).OwnerID, ((CPerformActionPriority)(item)).Type), item) ? 3 : 0);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPerformActionPriority item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((CPerformActionPriority)(item)).OwnerID, ((CPerformActionPriority)(item)).Type));
					return (byte)(1) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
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

		public CPerformActionPriority Get(int ownerID, cfg.Perform.EPerformType type)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((ownerID, type), out var value))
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
				List<CPerformActionPriority>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformActionPriority)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPerformActionPriority>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerformActionPriority)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
