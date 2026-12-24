namespace cfg.battle_point_event
{
	public class TbCommonBattlePointEvent : TableBase<CCommonBattlePointEvent>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommonBattlePointEvent, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCommonBattlePointEvent x)
			{
				return new ValueDropdownItem(((CCommonBattlePointEvent)(x)).EvtId + " " + ((CCommonBattlePointEvent)(x)).DisplayName(), ((CCommonBattlePointEvent)(x)).EvtId);
			}
		}

		private readonly Dictionary<int, CCommonBattlePointEvent> _dataMap;

		private readonly List<CCommonBattlePointEvent> _dataList;

		public override string NameSpace => "battle_point_event";

		public Dictionary<int, CCommonBattlePointEvent> DataMap => _dataMap;

		public List<CCommonBattlePointEvent> DataList => _dataList;

		public CCommonBattlePointEvent this[int key] => _dataMap[key];

		public TbCommonBattlePointEvent(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CCommonBattlePointEvent cCommonBattlePointEvent = CCommonBattlePointEvent.DeserializeCCommonBattlePointEvent((ByteBuf)(_buf));
					_dataList.Add(cCommonBattlePointEvent);
					_dataMap.Add(((CCommonBattlePointEvent)(cCommonBattlePointEvent)).EvtId, cCommonBattlePointEvent);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCommonBattlePointEvent>();
					_dataList = new List<CCommonBattlePointEvent>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CCommonBattlePointEvent cCommonBattlePointEvent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0030;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCommonBattlePointEvent = CCommonBattlePointEvent.DeserializeCCommonBattlePointEvent((ByteBuf)(_buf));
					if (!((TableBase<CCommonBattlePointEvent>)(this)).AddItem((CCommonBattlePointEvent)(cCommonBattlePointEvent)))
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0030;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CCommonBattlePointEvent)(_dataMap[((CCommonBattlePointEvent)(cCommonBattlePointEvent)).EvtId])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					{
						if (num2 > 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_0030:
					num = 3;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CCommonBattlePointEvent item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = (_dataMap.TryAdd(((CCommonBattlePointEvent)(item)).EvtId, item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommonBattlePointEvent item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CCommonBattlePointEvent)(item)).EvtId);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCommonBattlePointEvent, ValueDropdownItem> func = default;
			List<CCommonBattlePointEvent> list = default;
			while (true)
			{
				List<CCommonBattlePointEvent> list2;
				Func<CCommonBattlePointEvent, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCommonBattlePointEvent x) => new ValueDropdownItem(((CCommonBattlePointEvent)(x)).EvtId + " " + ((CCommonBattlePointEvent)(x)).DisplayName(), ((CCommonBattlePointEvent)(x)).EvtId));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCommonBattlePointEvent>)(list)).Select((Func<CCommonBattlePointEvent, ValueDropdownItem>)(func));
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

		public CCommonBattlePointEvent GetOrDefault(int key)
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

		public CCommonBattlePointEvent Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCommonBattlePointEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonBattlePointEvent)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommonBattlePointEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonBattlePointEvent)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
