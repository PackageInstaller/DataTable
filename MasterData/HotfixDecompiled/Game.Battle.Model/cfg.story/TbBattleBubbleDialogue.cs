namespace cfg.story
{
	public class TbBattleBubbleDialogue : TableBase<CBattleBubbleDialogue>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBattleBubbleDialogue, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBattleBubbleDialogue x)
			{
				return new ValueDropdownItem(((CBattleBubbleDialogue)(x)).ID + " " + ((CBattleBubbleDialogue)(x)).DisplayName(), ((CBattleBubbleDialogue)(x)).ID);
			}
		}

		private readonly Dictionary<int, CBattleBubbleDialogue> _dataMap;

		private readonly List<CBattleBubbleDialogue> _dataList;

		public override string NameSpace => "story";

		public Dictionary<int, CBattleBubbleDialogue> DataMap => _dataMap;

		public List<CBattleBubbleDialogue> DataList => _dataList;

		public CBattleBubbleDialogue this[int key] => _dataMap[key];

		public TbBattleBubbleDialogue(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1779_default;
			__obf_state_1779_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBattleBubbleDialogue>();
				_dataList = new List<CBattleBubbleDialogue>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1779_1:
				if (num2 > 0)
				{
					goto __obf_state_1779_0;
				}
				return;
			__obf_state_1779_0:
				{
					CBattleBubbleDialogue cBattleBubbleDialogue = CBattleBubbleDialogue.DeserializeCBattleBubbleDialogue((ByteBuf)(_buf));
					_dataList.Add(cBattleBubbleDialogue);
					_dataMap.Add(((CBattleBubbleDialogue)(cBattleBubbleDialogue)).ID, cBattleBubbleDialogue);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1779_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CBattleBubbleDialogue cBattleBubbleDialogue = default;
			int num2 = default;
						goto __obf_state_1780_default;
			__obf_state_1780_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cBattleBubbleDialogue = CBattleBubbleDialogue.DeserializeCBattleBubbleDialogue((ByteBuf)(_buf));
				if (!((TableBase<CBattleBubbleDialogue>)(this)).AddItem((CBattleBubbleDialogue)(cBattleBubbleDialogue)))
				{
					goto __obf_state_1780_0;
				}
				goto IL_0065;
			__obf_state_1780_1:
				num2 -= 1;
				goto IL_004d;
			__obf_state_1780_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CBattleBubbleDialogue)(_dataMap[((CBattleBubbleDialogue)(cBattleBubbleDialogue)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0065;
			__obf_state_1780_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004d;
			__obf_state_1780_3:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1780_4;
				}
			IL_0065:
				goto __obf_state_1780_1;
			IL_004d:
				goto __obf_state_1780_3;


		}

		public override bool AddItem(CBattleBubbleDialogue item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CBattleBubbleDialogue)(item)).ID, item) ? 0 : 1);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBattleBubbleDialogue item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				case 2:
					_dataMap.Remove(((CBattleBubbleDialogue)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CBattleBubbleDialogue, ValueDropdownItem> func = default;
			List<CBattleBubbleDialogue> list = default;
			while (true)
			{
				List<CBattleBubbleDialogue> list2;
				Func<CBattleBubbleDialogue, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CBattleBubbleDialogue x) => new ValueDropdownItem(((CBattleBubbleDialogue)(x)).ID + " " + ((CBattleBubbleDialogue)(x)).DisplayName(), ((CBattleBubbleDialogue)(x)).ID));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CBattleBubbleDialogue>)(list)).Select((Func<CBattleBubbleDialogue, ValueDropdownItem>)(func));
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

		public CBattleBubbleDialogue GetOrDefault(int key)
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

		public CBattleBubbleDialogue Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBattleBubbleDialogue>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleBubbleDialogue)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBattleBubbleDialogue>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBattleBubbleDialogue)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
