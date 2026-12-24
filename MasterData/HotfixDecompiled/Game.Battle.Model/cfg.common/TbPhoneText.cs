namespace cfg.common
{
	public class TbPhoneText : TableBase<Text>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Text, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Text x)
			{
				return new ValueDropdownItem(((Text)(x)).Id + " " + ((Text)(x)).DisplayName(), ((Text)(x)).Id);
			}
		}

		private readonly Dictionary<int, Text> _dataMap;

		private readonly List<Text> _dataList;

		public override string NameSpace => "common";

		public Dictionary<int, Text> DataMap => _dataMap;

		public List<Text> DataList => _dataList;

		public Text this[int key] => _dataMap[key];

		public TbPhoneText(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<int, Text>();
					_dataList = new List<Text>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					Text text = Text.DeserializeText((ByteBuf)(_buf));
					_dataList.Add(text);
					_dataMap.Add(((Text)(text)).Id, text);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				case 2:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			Text text = default;
						goto __obf_state_1928_default;
			__obf_state_1928_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0097;
			__obf_state_1928_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((Text)(_dataMap[((Text)(text)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00c6;
			__obf_state_1928_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				text = Text.DeserializeText((ByteBuf)(_buf));
				if (!((TableBase<Text>)(this)).AddItem((Text)(text)))
				{
					goto __obf_state_1928_3;
				}
				goto IL_00c6;
			__obf_state_1928_4:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0097;
			__obf_state_1928_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1928_0;
					}
					return;
				}
			IL_0097:
				goto __obf_state_1928_1;
			IL_00c6:
				goto __obf_state_1928_4;


		}

		public override bool AddItem(Text item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((Text)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(Text item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((Text)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<Text, ValueDropdownItem> func = default;
			List<Text> list = default;
			while (true)
			{
				List<Text> list2;
				Func<Text, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (Text x) => new ValueDropdownItem(((Text)(x)).Id + " " + ((Text)(x)).DisplayName(), ((Text)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<Text>)(list)).Select((Func<Text, ValueDropdownItem>)(func));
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

		public Text GetOrDefault(int key)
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

		public Text Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Text>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Text)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Text>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((Text)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
