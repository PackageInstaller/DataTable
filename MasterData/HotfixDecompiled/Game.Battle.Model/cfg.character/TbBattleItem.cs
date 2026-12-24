namespace cfg.character
{
	public class TbBattleItem : TableBase<CBattleItem>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattleItem, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBattleItem x)
			{
				return new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.character.CBattleItem)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBattleItem> _dataMap;

		private readonly List<CBattleItem> _dataList;

		public override string NameSpace => "character";

		public Dictionary<int, CBattleItem> DataMap => _dataMap;

		public List<CBattleItem> DataList => _dataList;

		public CBattleItem this[int key] => _dataMap[key];

		public TbBattleItem(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1917_default;
			__obf_state_1917_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBattleItem>();
				_dataList = new List<CBattleItem>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1917_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1917_2;
			__obf_state_1917_2:
				{
					CBattleItem cBattleItem = cfg.character.CBattleItem.DeserializeCBattleItem((ByteBuf)(_buf));
					_dataList.Add(cBattleItem);
					_dataMap.Add(((cfg.unit.CUnit)(cBattleItem)).Id, cBattleItem);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1917_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			CBattleItem cBattleItem = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cBattleItem = cfg.character.CBattleItem.DeserializeCBattleItem((ByteBuf)(_buf));
					if (!((TableBase<cfg.character.CBattleItem>)(this)).AddItem((cfg.character.CBattleItem)(cBattleItem)))
					{
						num = 2;
						continue;
					}
					goto IL_0022;
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 0;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.character.CBattleItem)(_dataMap[((cfg.unit.CUnit)(cBattleItem)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				case 4:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CBattleItem item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMap.TryAdd(((cfg.unit.CUnit)(item)).Id, item) ? 0 : 3);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattleItem item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.unit.CUnit)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBattleItem, ValueDropdownItem> func = default;
			List<CBattleItem> list = default;
			while (true)
			{
				List<CBattleItem> list2;
				Func<CBattleItem, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBattleItem x) => new ValueDropdownItem(((cfg.unit.CUnit)(x)).Id + " " + ((cfg.character.CBattleItem)(x)).DisplayName(), ((cfg.unit.CUnit)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.character.CBattleItem>)(list)).Select((Func<cfg.character.CBattleItem, ValueDropdownItem>)(func));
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

		public CBattleItem GetOrDefault(int key)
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

		public CBattleItem Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBattleItem>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattleItem>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.unit.CUnit)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
