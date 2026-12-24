namespace cfg.BattleSettle
{
	public class TbBattleSettle : TableBase<CBattleSettle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattleSettle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBattleSettle x)
			{
				return new ValueDropdownItem(((CBattleSettle)(x)).Id + " " + ((CBattleSettle)(x)).DisplayName(), ((CBattleSettle)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBattleSettle> _dataMap;

		private readonly List<CBattleSettle> _dataList;

		public override string NameSpace => "BattleSettle";

		public Dictionary<int, CBattleSettle> DataMap => _dataMap;

		public List<CBattleSettle> DataList => _dataList;

		public CBattleSettle this[int key] => _dataMap[key];

		public TbBattleSettle(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1706_default;
			__obf_state_1706_1:
				{
					CBattleSettle cBattleSettle = CBattleSettle.DeserializeCBattleSettle((ByteBuf)(_buf));
					_dataList.Add(cBattleSettle);
					_dataMap.Add(((CBattleSettle)(cBattleSettle)).Id, cBattleSettle);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_008c;
				}
			__obf_state_1706_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBattleSettle>();
				_dataList = new List<CBattleSettle>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008c;
			__obf_state_1706_0:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1706_1;
				}
			IL_008c:
				goto __obf_state_1706_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CBattleSettle cBattleSettle = default;
						goto __obf_state_1707_default;
			__obf_state_1707_2:
				num2 -= 1;
				goto IL_0060;
			__obf_state_1707_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0060;
			__obf_state_1707_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBattleSettle = CBattleSettle.DeserializeCBattleSettle((ByteBuf)(_buf));
				if (!((TableBase<CBattleSettle>)(this)).AddItem((CBattleSettle)(cBattleSettle)))
				{
					goto __obf_state_1707_4;
				}
				goto IL_0048;
			__obf_state_1707_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBattleSettle)(_dataMap[((CBattleSettle)(cBattleSettle)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0048;
			__obf_state_1707_3:
				{
					if (num2 > 0)
					{
						goto __obf_state_1707_0;
					}
					return;
				}
			IL_0060:
				goto __obf_state_1707_3;
			IL_0048:
				goto __obf_state_1707_2;


		}

		public override bool AddItem(CBattleSettle item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((CBattleSettle)(item)).Id, item)) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattleSettle item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 2);
					break;
				case 2:
					_dataMap.Remove(((CBattleSettle)(item)).Id);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBattleSettle, ValueDropdownItem> func = default;
			List<CBattleSettle> list = default;
			while (true)
			{
				List<CBattleSettle> list2;
				Func<CBattleSettle, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBattleSettle x) => new ValueDropdownItem(((CBattleSettle)(x)).Id + " " + ((CBattleSettle)(x)).DisplayName(), ((CBattleSettle)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CBattleSettle>)(list)).Select((Func<CBattleSettle, ValueDropdownItem>)(func));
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

		public CBattleSettle GetOrDefault(int key)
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

		public CBattleSettle Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBattleSettle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleSettle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattleSettle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleSettle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
