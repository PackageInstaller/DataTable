namespace cfg.common
{
	public class TbText : TableBase<Text>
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

		public TbText(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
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
					num2 -= 1;
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			Text text = default;
			int num2 = default;
						goto __obf_state_1930_default;
			__obf_state_1930_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((Text)(_dataMap[((Text)(text)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002d;
			__obf_state_1930_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1930_0;
				}
				return;
			__obf_state_1930_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				text = Text.DeserializeText((ByteBuf)(_buf));
				if (!((TableBase<Text>)(this)).AddItem((Text)(text)))
				{
					goto __obf_state_1930_3;
				}
				goto IL_002d;
			__obf_state_1930_2:
				num2 -= 1;
				goto IL_0025;
			__obf_state_1930_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0025;
				}
			IL_0025:
				goto __obf_state_1930_1;
			IL_002d:
				goto __obf_state_1930_2;


		}

		public override bool AddItem(Text item)
		{
			int num = ((item != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((!_dataMap.TryAdd(((Text)(item)).Id, item)) ? 3 : 2);
					break;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(Text item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 0:
					_dataMap.Remove(((Text)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<Text> list = default;
			Func<Text, ValueDropdownItem> func = default;
			while (true)
			{
				List<Text> list2;
				Func<Text, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (Text x) => new ValueDropdownItem(((Text)(x)).Id + " " + ((Text)(x)).DisplayName(), ((Text)(x)).Id));
					goto IL_0057;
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
