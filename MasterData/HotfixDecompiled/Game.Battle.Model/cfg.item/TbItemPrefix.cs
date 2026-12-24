namespace cfg.item
{
	public class TbItemPrefix : TableBase<CItemPrefix>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CItemPrefix, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CItemPrefix x)
			{
				return new ValueDropdownItem(((CItemPrefix)(x)).Id + " " + ((CItemPrefix)(x)).DisplayName(), ((CItemPrefix)(x)).Id);
			}
		}

		private readonly Dictionary<int, CItemPrefix> _dataMap;

		private readonly List<CItemPrefix> _dataList;

		public override string NameSpace => "item";

		public Dictionary<int, CItemPrefix> DataMap => _dataMap;

		public List<CItemPrefix> DataList => _dataList;

		public CItemPrefix this[int key] => _dataMap[key];

		public TbItemPrefix(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CItemPrefix>();
					_dataList = new List<CItemPrefix>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CItemPrefix cItemPrefix = CItemPrefix.DeserializeCItemPrefix((ByteBuf)(_buf));
					_dataList.Add(cItemPrefix);
					_dataMap.Add(((CItemPrefix)(cItemPrefix)).Id, cItemPrefix);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			CItemPrefix cItemPrefix = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CItemPrefix)(_dataMap[((CItemPrefix)(cItemPrefix)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0078;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 3:
					if (num3 > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cItemPrefix = CItemPrefix.DeserializeCItemPrefix((ByteBuf)(_buf));
						if (!((TableBase<CItemPrefix>)(this)).AddItem((CItemPrefix)(cItemPrefix)))
						{
							num = 4;
							continue;
						}
						goto IL_0078;
					}
					IL_0078:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CItemPrefix item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CItemPrefix)(item)).Id, item)) ? 0 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CItemPrefix item)
		{
			int num = ((item == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CItemPrefix)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CItemPrefix, ValueDropdownItem> func = default;
			List<CItemPrefix> list = default;
			while (true)
			{
				List<CItemPrefix> list2;
				Func<CItemPrefix, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CItemPrefix x) => new ValueDropdownItem(((CItemPrefix)(x)).Id + " " + ((CItemPrefix)(x)).DisplayName(), ((CItemPrefix)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CItemPrefix>)(list)).Select((Func<CItemPrefix, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 1;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CItemPrefix GetOrDefault(int key)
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

		public CItemPrefix Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CItemPrefix>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CItemPrefix)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CItemPrefix>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CItemPrefix)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
