namespace cfg.MemoryCard
{
	public class TbMemoryCardEffect : TableBase<CMemoryCardEffect>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CMemoryCardEffect, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CMemoryCardEffect x)
			{
				return new ValueDropdownItem(((cfg.MemoryCard.CMemoryCardEffect)(x)).ID + " " + ((cfg.MemoryCard.CMemoryCardEffect)(x)).DisplayName(), ((cfg.MemoryCard.CMemoryCardEffect)(x)).ID);
			}
		}

		private readonly Dictionary<int, CMemoryCardEffect> _dataMap;

		private readonly List<CMemoryCardEffect> _dataList;

		public override string NameSpace => "MemoryCard";

		public Dictionary<int, CMemoryCardEffect> DataMap => _dataMap;

		public List<CMemoryCardEffect> DataList => _dataList;

		public CMemoryCardEffect this[int key] => _dataMap[key];

		public TbMemoryCardEffect(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1616_default;
			__obf_state_1616_0:
				{
					CMemoryCardEffect cMemoryCardEffect = cfg.MemoryCard.CMemoryCardEffect.DeserializeCMemoryCardEffect((ByteBuf)(_buf));
					_dataList.Add(cMemoryCardEffect);
					_dataMap.Add(((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect)).ID, cMemoryCardEffect);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1616_2:
				if (num2 > 0)
				{
					goto __obf_state_1616_0;
				}
				return;
			__obf_state_1616_default:
				{
					base..ctor();
					_dataMap = new Dictionary<int, CMemoryCardEffect>();
					_dataList = new List<CMemoryCardEffect>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1616_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			CMemoryCardEffect cMemoryCardEffect = default;
			int num3 = default;
						goto __obf_state_1617_default;
			__obf_state_1617_3:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cMemoryCardEffect = cfg.MemoryCard.CMemoryCardEffect.DeserializeCMemoryCardEffect((ByteBuf)(_buf));
				if (!((TableBase<cfg.MemoryCard.CMemoryCardEffect>)(this)).AddItem((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect)))
				{
					goto __obf_state_1617_1;
				}
				goto IL_00b8;
			__obf_state_1617_4:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ce;
			__obf_state_1617_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00ce;
			__obf_state_1617_2:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1617_3;
			__obf_state_1617_1:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.MemoryCard.CMemoryCardEffect)(_dataMap[((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00b8;
				}
			IL_00b8:
				goto __obf_state_1617_4;
			IL_00ce:
				goto __obf_state_1617_2;


		}

		public override bool AddItem(CMemoryCardEffect item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.MemoryCard.CMemoryCardEffect)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CMemoryCardEffect item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((cfg.MemoryCard.CMemoryCardEffect)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CMemoryCardEffect, ValueDropdownItem> func = default;
			List<CMemoryCardEffect> list = default;
			while (true)
			{
				List<CMemoryCardEffect> list2;
				Func<CMemoryCardEffect, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 1;
						break;
					}
					goto IL_0057;
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CMemoryCardEffect x) => new ValueDropdownItem(((cfg.MemoryCard.CMemoryCardEffect)(x)).ID + " " + ((cfg.MemoryCard.CMemoryCardEffect)(x)).DisplayName(), ((cfg.MemoryCard.CMemoryCardEffect)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<cfg.MemoryCard.CMemoryCardEffect>)(list)).Select((Func<cfg.MemoryCard.CMemoryCardEffect, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CMemoryCardEffect GetOrDefault(int key)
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

		public CMemoryCardEffect Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CMemoryCardEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MemoryCard.CMemoryCardEffect)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CMemoryCardEffect>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.MemoryCard.CMemoryCardEffect)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
