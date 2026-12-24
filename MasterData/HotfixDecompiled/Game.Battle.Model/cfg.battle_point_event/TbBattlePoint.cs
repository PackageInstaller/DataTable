namespace cfg.battle_point_event
{
	public class TbBattlePoint : TableBase<CBattlePoint>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattlePoint, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBattlePoint x)
			{
				return new ValueDropdownItem(((CBattlePoint)(x)).EvtId + " " + ((CBattlePoint)(x)).DisplayName(), ((CBattlePoint)(x)).EvtId);
			}
		}

		private readonly Dictionary<int, CBattlePoint> _dataMap;

		private readonly List<CBattlePoint> _dataList;

		public override string NameSpace => "battle_point_event";

		public Dictionary<int, CBattlePoint> DataMap => _dataMap;

		public List<CBattlePoint> DataList => _dataList;

		public CBattlePoint this[int key] => _dataMap[key];

		public TbBattlePoint(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					CBattlePoint cBattlePoint = CBattlePoint.DeserializeCBattlePoint((ByteBuf)(_buf));
					_dataList.Add(cBattlePoint);
					_dataMap.Add(((CBattlePoint)(cBattlePoint)).EvtId, cBattlePoint);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CBattlePoint>();
					_dataList = new List<CBattlePoint>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CBattlePoint cBattlePoint = default;
			int num2 = default;
						goto __obf_state_1704_default;
			__obf_state_1704_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBattlePoint)(_dataMap[((CBattlePoint)(cBattlePoint)).EvtId])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0084;
			__obf_state_1704_2:
				num2 -= 1;
				goto IL_0064;
			__obf_state_1704_1:
				if (num2 > 0)
				{
					goto __obf_state_1704_0;
				}
				return;
			__obf_state_1704_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBattlePoint = CBattlePoint.DeserializeCBattlePoint((ByteBuf)(_buf));
				if (!((TableBase<CBattlePoint>)(this)).AddItem((CBattlePoint)(cBattlePoint)))
				{
					goto __obf_state_1704_4;
				}
				goto IL_0084;
			__obf_state_1704_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0064;
				}
			IL_0084:
				goto __obf_state_1704_2;
			IL_0064:
				goto __obf_state_1704_1;


		}

		public override bool AddItem(CBattlePoint item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CBattlePoint)(item)).EvtId, item)) ? 1 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattlePoint item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 3:
					_dataMap.Remove(((CBattlePoint)(item)).EvtId);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CBattlePoint, ValueDropdownItem> func = default;
			List<CBattlePoint> list = default;
			while (true)
			{
				List<CBattlePoint> list2;
				Func<CBattlePoint, ValueDropdownItem> func2;
				switch (num)
				{
				default:
					list2 = _dataList;
					func2 = <>c.<>9__8_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBattlePoint x) => new ValueDropdownItem(((CBattlePoint)(x)).EvtId + " " + ((CBattlePoint)(x)).DisplayName(), ((CBattlePoint)(x)).EvtId));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBattlePoint>)(list)).Select((Func<CBattlePoint, ValueDropdownItem>)(func));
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

		public CBattlePoint GetOrDefault(int key)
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

		public CBattlePoint Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBattlePoint>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattlePoint)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattlePoint>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattlePoint)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
