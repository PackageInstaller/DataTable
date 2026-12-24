namespace cfg.battle_point_event
{
	public class TbBattlePointEvent : TableBase<CBattlePointEvent>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattlePointEvent, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CBattlePointEvent x)
			{
				return new ValueDropdownItem((((CBattlePointEvent)(x)).CharacterId, ((CBattlePointEvent)(x)).EvtId).ToString() + " " + ((CBattlePointEvent)(x)).DisplayName(), (((CBattlePointEvent)(x)).CharacterId, ((CBattlePointEvent)(x)).EvtId));
			}
		}

		private readonly List<CBattlePointEvent> _dataList;

		private Dictionary<(int, int), CBattlePointEvent> _dataMapUnion;

		public override string NameSpace => "battle_point_event";

		public List<CBattlePointEvent> DataList => _dataList;

		public TbBattlePointEvent(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CBattlePointEvent item = CBattlePointEvent.DeserializeCBattlePointEvent((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_0073;
				}
				case 2:
					num = ((num2 <= 0) ? 3 : 0);
					break;
				default:
					base..ctor();
					_dataList = new List<CBattlePointEvent>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0073;
				case 3:
					{
						_dataMapUnion = new Dictionary<(int, int), CBattlePointEvent>();
						List<CBattlePointEvent>.Enumerator enumerator = _dataList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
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
								CBattlePointEvent current = enumerator.Current;
								_dataMapUnion.Add((((CBattlePointEvent)(current)).CharacterId, ((CBattlePointEvent)(current)).EvtId), current);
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
					IL_0073:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CBattlePointEvent cBattlePointEvent = default;
			int num2 = default;
						goto __obf_state_1705_default;
			__obf_state_1705_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBattlePointEvent = CBattlePointEvent.DeserializeCBattlePointEvent((ByteBuf)(_buf));
				if (!((TableBase<CBattlePointEvent>)(this)).AddItem((CBattlePointEvent)(cBattlePointEvent)))
				{
					goto __obf_state_1705_2;
				}
				goto IL_0078;
			__obf_state_1705_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1705_0;
			__obf_state_1705_2:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBattlePointEvent)(_dataMapUnion[(((CBattlePointEvent)(cBattlePointEvent)).CharacterId, ((CBattlePointEvent)(cBattlePointEvent)).EvtId)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0078;
			__obf_state_1705_1:
				num2 -= 1;
				goto IL_0060;
			__obf_state_1705_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_1705_4;
			IL_0078:
				goto __obf_state_1705_1;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CBattlePointEvent> list = default;
			Func<CBattlePointEvent, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBattlePointEvent> list2;
				Func<CBattlePointEvent, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CBattlePointEvent x) => new ValueDropdownItem((((CBattlePointEvent)(x)).CharacterId, ((CBattlePointEvent)(x)).EvtId).ToString() + " " + ((CBattlePointEvent)(x)).DisplayName(), (((CBattlePointEvent)(x)).CharacterId, ((CBattlePointEvent)(x)).EvtId)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 2;
						break;
					}
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBattlePointEvent>)(list)).Select((Func<CBattlePointEvent, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		public override bool AddItem(CBattlePointEvent item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMapUnion.TryAdd((((CBattlePointEvent)(item)).CharacterId, ((CBattlePointEvent)(item)).EvtId), item) ? 1 : 2);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattlePointEvent item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMapUnion.Remove((((CBattlePointEvent)(item)).CharacterId, ((CBattlePointEvent)(item)).EvtId));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable GetDataList()
		{
			return _dataList;
		}

		public CBattlePointEvent Get(int character_id, int evt_id)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((character_id, evt_id), out var value))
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
				List<CBattlePointEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattlePointEvent)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattlePointEvent>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattlePointEvent)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
