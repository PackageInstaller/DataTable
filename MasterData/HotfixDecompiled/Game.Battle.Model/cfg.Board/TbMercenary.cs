namespace cfg.Board
{
	public class TbMercenary : TableBase<CMercenary>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMercenary, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMercenary x)
			{
				return new ValueDropdownItem(((cfg.Board.CMercenary)(x)).Id + " " + ((cfg.Board.CMercenary)(x)).DisplayName(), ((cfg.Board.CMercenary)(x)).Id);
			}
		}

		private readonly Dictionary<int, CMercenary> _dataMap;

		private readonly List<CMercenary> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<int, CMercenary> DataMap => _dataMap;

		public List<CMercenary> DataList => _dataList;

		public CMercenary this[int key] => _dataMap[key];

		public TbMercenary(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CMercenary>();
					_dataList = new List<CMercenary>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					CMercenary cMercenary = cfg.Board.CMercenary.DeserializeCMercenary((ByteBuf)(_buf));
					_dataList.Add(cMercenary);
					_dataMap.Add(((cfg.Board.CMercenary)(cMercenary)).Id, cMercenary);
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			CMercenary cMercenary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num3 -= 1;
					break;
				case 2:
					if (num3 > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cMercenary = cfg.Board.CMercenary.DeserializeCMercenary((ByteBuf)(_buf));
					if (!((TableBase<cfg.Board.CMercenary>)(this)).AddItem((cfg.Board.CMercenary)(cMercenary)))
					{
						num = 0;
						continue;
					}
					goto IL_004d;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					{
						((ByteBuf)(_buf)).ReaderIndex = (num2);
						((cfg.Board.CMercenary)(_dataMap[((cfg.Board.CMercenary)(cMercenary)).Id])).ReDeserialize((ByteBuf)(_buf));
						goto IL_004d;
					}
					IL_004d:
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public override bool AddItem(CMercenary item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = (_dataMap.TryAdd(((cfg.Board.CMercenary)(item)).Id, item) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CMercenary item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
					break;
				case 2:
					_dataMap.Remove(((cfg.Board.CMercenary)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CMercenary, ValueDropdownItem> func = default;
			List<CMercenary> list = default;
			while (true)
			{
				List<CMercenary> list2;
				Func<CMercenary, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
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
					func2 = (<>c.<>9__8_0 = (CMercenary x) => new ValueDropdownItem(((cfg.Board.CMercenary)(x)).Id + " " + ((cfg.Board.CMercenary)(x)).DisplayName(), ((cfg.Board.CMercenary)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Board.CMercenary>)(list)).Select((Func<cfg.Board.CMercenary, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMercenary GetOrDefault(int key)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMap.TryGetValue(key, out var value))
				{
					return null;
				}
				return value;
			}
			}
		}

		public CMercenary Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMercenary>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CMercenary)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMercenary>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Board.CMercenary)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
