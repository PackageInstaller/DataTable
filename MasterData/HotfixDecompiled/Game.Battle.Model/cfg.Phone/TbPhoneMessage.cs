namespace cfg.Phone
{
	public class TbPhoneMessage : TableBase<PhoneMessage>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<PhoneMessage, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(PhoneMessage x)
			{
				return new ValueDropdownItem(((PhoneMessage)(x)).ID + " " + ((PhoneMessage)(x)).DisplayName(), ((PhoneMessage)(x)).ID);
			}
		}

		private readonly Dictionary<int, PhoneMessage> _dataMap;

		private readonly List<PhoneMessage> _dataList;

		public override string NameSpace => "Phone";

		public Dictionary<int, PhoneMessage> DataMap => _dataMap;

		public List<PhoneMessage> DataList => _dataList;

		public PhoneMessage this[int key] => _dataMap[key];

		public TbPhoneMessage(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					PhoneMessage phoneMessage = PhoneMessage.DeserializePhoneMessage((ByteBuf)(_buf));
					_dataList.Add(phoneMessage);
					_dataMap.Add(((PhoneMessage)(phoneMessage)).ID, phoneMessage);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, PhoneMessage>();
					_dataList = new List<PhoneMessage>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			PhoneMessage phoneMessage = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					phoneMessage = PhoneMessage.DeserializePhoneMessage((ByteBuf)(_buf));
					if (!((TableBase<PhoneMessage>)(this)).AddItem((PhoneMessage)(phoneMessage)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((PhoneMessage)(_dataMap[((PhoneMessage)(phoneMessage)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 3:
					num2 -= 1;
					goto IL_00ab;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						goto IL_00ab;
					}
					IL_00ab:
					num = 1;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(PhoneMessage item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((PhoneMessage)(item)).ID, item)) ? 2 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(PhoneMessage item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataList.Remove(item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataMap.Remove(((PhoneMessage)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<PhoneMessage> list = default;
			Func<PhoneMessage, ValueDropdownItem> func = default;
			while (true)
			{
				List<PhoneMessage> list2;
				Func<PhoneMessage, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (PhoneMessage x) => new ValueDropdownItem(((PhoneMessage)(x)).ID + " " + ((PhoneMessage)(x)).DisplayName(), ((PhoneMessage)(x)).ID));
					goto IL_0057;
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
				case 0:
					{
						return ((IEnumerable<PhoneMessage>)(list)).Select((Func<PhoneMessage, ValueDropdownItem>)(func));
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

		public PhoneMessage GetOrDefault(int key)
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

		public PhoneMessage Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<PhoneMessage>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PhoneMessage)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<PhoneMessage>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((PhoneMessage)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
