namespace cfg.MemoryCard
{
	public class TbMemoryCard : TableBase<CMemoryCard>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMemoryCard, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMemoryCard x)
			{
				return new ValueDropdownItem(((cfg.MemoryCard.CMemoryCard)(x)).ID + " " + ((cfg.MemoryCard.CMemoryCard)(x)).DisplayName(), ((cfg.MemoryCard.CMemoryCard)(x)).ID);
			}
		}

		private readonly Dictionary<int, CMemoryCard> _dataMap;

		private readonly List<CMemoryCard> _dataList;

		public override string NameSpace => "MemoryCard";

		public Dictionary<int, CMemoryCard> DataMap => _dataMap;

		public List<CMemoryCard> DataList => _dataList;

		public CMemoryCard this[int key] => _dataMap[key];

		public TbMemoryCard(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1614_default;
			__obf_state_1614_1:
				{
					CMemoryCard cMemoryCard = cfg.MemoryCard.CMemoryCard.DeserializeCMemoryCard((ByteBuf)(_buf));
					_dataList.Add(cMemoryCard);
					_dataMap.Add(((cfg.MemoryCard.CMemoryCard)(cMemoryCard)).ID, cMemoryCard);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0097;
				}
			__obf_state_1614_default:
				base..ctor();
				_dataMap = new Dictionary<int, CMemoryCard>();
				_dataList = new List<CMemoryCard>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1614_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1614_1;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1614_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CMemoryCard cMemoryCard = default;
						goto __obf_state_1615_default;
			__obf_state_1615_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1615_3:
				((ByteBuf)(_buf)).ReaderIndex = (num2);
				((cfg.MemoryCard.CMemoryCard)(_dataMap[((cfg.MemoryCard.CMemoryCard)(cMemoryCard)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_007f;
			__obf_state_1615_0:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0038;
			__obf_state_1615_1:
				if (num3 > 0)
				{
					goto __obf_state_1615_2;
				}
				return;
			__obf_state_1615_2:
				{
					num2 = ((ByteBuf)(_buf)).ReaderIndex;
					cMemoryCard = cfg.MemoryCard.CMemoryCard.DeserializeCMemoryCard((ByteBuf)(_buf));
					if (!((TableBase<cfg.MemoryCard.CMemoryCard>)(this)).AddItem((cfg.MemoryCard.CMemoryCard)(cMemoryCard)))
					{
						goto __obf_state_1615_3;
					}
					goto IL_007f;
				}
			IL_0038:
				goto __obf_state_1615_1;
			IL_007f:
				goto __obf_state_1615_0;


		}

		public override bool AddItem(CMemoryCard item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.MemoryCard.CMemoryCard)(item)).ID, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CMemoryCard item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 2 : 3);
					break;
				case 2:
					_dataMap.Remove(((cfg.MemoryCard.CMemoryCard)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CMemoryCard, ValueDropdownItem> func = default;
			List<CMemoryCard> list = default;
			while (true)
			{
				List<CMemoryCard> list2;
				Func<CMemoryCard, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CMemoryCard x) => new ValueDropdownItem(((cfg.MemoryCard.CMemoryCard)(x)).ID + " " + ((cfg.MemoryCard.CMemoryCard)(x)).DisplayName(), ((cfg.MemoryCard.CMemoryCard)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.MemoryCard.CMemoryCard>)(list)).Select((Func<cfg.MemoryCard.CMemoryCard, ValueDropdownItem>)(func));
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

		public CMemoryCard GetOrDefault(int key)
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

		public CMemoryCard Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMemoryCard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MemoryCard.CMemoryCard)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMemoryCard>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MemoryCard.CMemoryCard)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
