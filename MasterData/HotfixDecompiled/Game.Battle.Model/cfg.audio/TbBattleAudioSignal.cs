namespace cfg.audio
{
	public class TbBattleAudioSignal : TableBase<CBattleAudioSignal>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattleAudioSignal, ValueDropdownItem> <>9__6_0;

			internal ValueDropdownItem <RefTbDropDown>b__6_0(CBattleAudioSignal x)
			{
				return new ValueDropdownItem((((CBattleAudioSignal)(x)).Name, ((CBattleAudioSignal)(x)).State).ToString() + " " + ((CBattleAudioSignal)(x)).DisplayName(), (((CBattleAudioSignal)(x)).Name, ((CBattleAudioSignal)(x)).State));
			}
		}

		private readonly List<CBattleAudioSignal> _dataList;

		private Dictionary<(cfg.battle_point_event.EBPTag, SignalStateType), CBattleAudioSignal> _dataMapUnion;

		public override string NameSpace => "audio";

		public List<CBattleAudioSignal> DataList => _dataList;

		public TbBattleAudioSignal(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 <= 0) ? 0 : 3);
					break;
				case 3:
				{
					CBattleAudioSignal item = CBattleAudioSignal.DeserializeCBattleAudioSignal((ByteBuf)(_buf));
					_dataList.Add(item);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009e;
				}
				default:
					base..ctor();
					_dataList = new List<CBattleAudioSignal>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009e;
				case 0:
					{
						_dataMapUnion = new Dictionary<(cfg.battle_point_event.EBPTag, SignalStateType), CBattleAudioSignal>();
						List<CBattleAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
								CBattleAudioSignal current = enumerator.Current;
								_dataMapUnion.Add((((CBattleAudioSignal)(current)).Name, ((CBattleAudioSignal)(current)).State), current);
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
					IL_009e:
					num = 2;
					break;
				}
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CBattleAudioSignal cBattleAudioSignal = default;
			int num2 = default;
						goto __obf_state_1720_default;
			__obf_state_1720_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBattleAudioSignal = CBattleAudioSignal.DeserializeCBattleAudioSignal((ByteBuf)(_buf));
				if (!((TableBase<CBattleAudioSignal>)(this)).AddItem((CBattleAudioSignal)(cBattleAudioSignal)))
				{
					goto __obf_state_1720_3;
				}
				goto IL_00b8;
			__obf_state_1720_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005b;
			__obf_state_1720_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBattleAudioSignal)(_dataMapUnion[(((CBattleAudioSignal)(cBattleAudioSignal)).Name, ((CBattleAudioSignal)(cBattleAudioSignal)).State)])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b8;
			__obf_state_1720_2:
				if (num2 > 0)
				{
					goto __obf_state_1720_0;
				}
				return;
			__obf_state_1720_4:
				{
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_005b;
				}
			IL_00b8:
				goto __obf_state_1720_4;
			IL_005b:
				goto __obf_state_1720_2;


		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CBattleAudioSignal> list = default;
			Func<CBattleAudioSignal, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBattleAudioSignal> list2;
				Func<CBattleAudioSignal, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__6_0 = (CBattleAudioSignal x) => new ValueDropdownItem((((CBattleAudioSignal)(x)).Name, ((CBattleAudioSignal)(x)).State).ToString() + " " + ((CBattleAudioSignal)(x)).DisplayName(), (((CBattleAudioSignal)(x)).Name, ((CBattleAudioSignal)(x)).State)));
					goto IL_0057;
				default:
					list2 = _dataList;
					func2 = <>c.<>9__6_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CBattleAudioSignal>)(list)).Select((Func<CBattleAudioSignal, ValueDropdownItem>)(func));
					}
					IL_0057:
					func = func2;
					list = list2;
					num = 2;
					break;
				}
			}
		}

		public override bool AddItem(CBattleAudioSignal item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataMapUnion.TryAdd((((CBattleAudioSignal)(item)).Name, ((CBattleAudioSignal)(item)).State), item) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattleAudioSignal item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMapUnion.Remove((((CBattleAudioSignal)(item)).Name, ((CBattleAudioSignal)(item)).State));
					return (byte)(1) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 0 : 1);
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

		public CBattleAudioSignal Get(cfg.battle_point_event.EBPTag Name, SignalStateType State)
		{
			switch (0)
			{
			default:
			{
				if (!_dataMapUnion.TryGetValue((Name, State), out var value))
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
				List<CBattleAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleAudioSignal)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattleAudioSignal>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleAudioSignal)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
