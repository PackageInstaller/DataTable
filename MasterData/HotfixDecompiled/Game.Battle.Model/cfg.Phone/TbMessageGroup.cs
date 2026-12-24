namespace cfg.Phone
{
	public class TbMessageGroup : TableBase<MessageGroup>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<MessageGroup, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(MessageGroup x)
			{
				return new ValueDropdownItem(((MessageGroup)(x)).GroupID + " " + ((MessageGroup)(x)).DisplayName(), ((MessageGroup)(x)).GroupID);
			}
		}

		private readonly Dictionary<int, MessageGroup> _dataMap;

		private readonly List<MessageGroup> _dataList;

		public override string NameSpace => "Phone";

		public Dictionary<int, MessageGroup> DataMap => _dataMap;

		public List<MessageGroup> DataList => _dataList;

		public MessageGroup this[int key] => _dataMap[key];

		public TbMessageGroup(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					MessageGroup messageGroup = MessageGroup.DeserializeMessageGroup((ByteBuf)(_buf));
					_dataList.Add(messageGroup);
					_dataMap.Add(((MessageGroup)(messageGroup)).GroupID, messageGroup);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, MessageGroup>();
					_dataList = new List<MessageGroup>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			MessageGroup messageGroup = default;
						goto __obf_state_1589_default;
			__obf_state_1589_4:
				num2 -= 1;
				goto IL_008f;
			__obf_state_1589_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((MessageGroup)(_dataMap[((MessageGroup)(messageGroup)).GroupID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0032;
			__obf_state_1589_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008f;
			__obf_state_1589_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				messageGroup = MessageGroup.DeserializeMessageGroup((ByteBuf)(_buf));
				if (!((TableBase<MessageGroup>)(this)).AddItem((MessageGroup)(messageGroup)))
				{
					goto __obf_state_1589_3;
				}
				goto IL_0032;
			__obf_state_1589_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1589_0;
					}
					return;
				}
			IL_008f:
				goto __obf_state_1589_2;
			IL_0032:
				goto __obf_state_1589_4;


		}

		public override bool AddItem(MessageGroup item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((MessageGroup)(item)).GroupID, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(MessageGroup item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				case 0:
					_dataMap.Remove(((MessageGroup)(item)).GroupID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<MessageGroup, ValueDropdownItem> func = default;
			List<MessageGroup> list = default;
			while (true)
			{
				List<MessageGroup> list2;
				Func<MessageGroup, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (MessageGroup x) => new ValueDropdownItem(((MessageGroup)(x)).GroupID + " " + ((MessageGroup)(x)).DisplayName(), ((MessageGroup)(x)).GroupID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<MessageGroup>)(list)).Select((Func<MessageGroup, ValueDropdownItem>)(func));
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

		public MessageGroup GetOrDefault(int key)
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

		public MessageGroup Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<MessageGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((MessageGroup)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<MessageGroup>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((MessageGroup)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
