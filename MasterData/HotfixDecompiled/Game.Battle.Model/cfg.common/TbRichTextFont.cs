namespace cfg.common
{
	public class TbRichTextFont : TableBase<RichTextFont>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<RichTextFont, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(RichTextFont x)
			{
				return new ValueDropdownItem(((RichTextFont)(x)).FontTag + " " + ((RichTextFont)(x)).DisplayName(), ((RichTextFont)(x)).FontTag);
			}
		}

		private readonly Dictionary<string, RichTextFont> _dataMap;

		private readonly List<RichTextFont> _dataList;

		public override string NameSpace => "common";

		public Dictionary<string, RichTextFont> DataMap => _dataMap;

		public List<RichTextFont> DataList => _dataList;

		public RichTextFont this[string key] => _dataMap[key];

		public TbRichTextFont(ByteBuf _buf)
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
				default:
					base..ctor();
					_dataMap = new Dictionary<string, RichTextFont>();
					_dataList = new List<RichTextFont>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
				{
					RichTextFont richTextFont = RichTextFont.DeserializeRichTextFont((ByteBuf)(_buf));
					_dataList.Add(richTextFont);
					_dataMap.Add(((RichTextFont)(richTextFont)).FontTag, richTextFont);
					num2 -= 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			RichTextFont richTextFont = default;
						goto __obf_state_1929_default;
			__obf_state_1929_4:
				num2 -= 1;
				goto IL_00b2;
			__obf_state_1929_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((RichTextFont)(_dataMap[((RichTextFont)(richTextFont)).FontTag])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002a;
			__obf_state_1929_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				richTextFont = RichTextFont.DeserializeRichTextFont((ByteBuf)(_buf));
				if (!((TableBase<RichTextFont>)(this)).AddItem((RichTextFont)(richTextFont)))
				{
					goto __obf_state_1929_0;
				}
				goto IL_002a;
			__obf_state_1929_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00b2;
			__obf_state_1929_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1929_3;
					}
					return;
				}
			IL_00b2:
				goto __obf_state_1929_1;
			IL_002a:
				goto __obf_state_1929_4;


		}

		public override bool AddItem(RichTextFont item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((RichTextFont)(item)).FontTag, item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(RichTextFont item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((RichTextFont)(item)).FontTag);
					return (byte)(1) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<RichTextFont> list = default;
			Func<RichTextFont, ValueDropdownItem> func = default;
			while (true)
			{
				List<RichTextFont> list2;
				Func<RichTextFont, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (RichTextFont x) => new ValueDropdownItem(((RichTextFont)(x)).FontTag + " " + ((RichTextFont)(x)).DisplayName(), ((RichTextFont)(x)).FontTag));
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
						return ((IEnumerable<RichTextFont>)(list)).Select((Func<RichTextFont, ValueDropdownItem>)(func));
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

		public RichTextFont GetOrDefault(string key)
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

		public RichTextFont Get(string key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<RichTextFont>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((RichTextFont)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<RichTextFont>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((RichTextFont)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
