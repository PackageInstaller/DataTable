namespace cfg.common
{
	public class TbTextStyle : TableBase<TextStyle>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<TextStyle, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(TextStyle x)
			{
				return new ValueDropdownItem(((TextStyle)(x)).StyleType.ToString() + " " + ((TextStyle)(x)).DisplayName(), ((TextStyle)(x)).StyleType);
			}
		}

		private readonly Dictionary<ETextStyle, TextStyle> _dataMap;

		private readonly List<TextStyle> _dataList;

		public override string NameSpace => "common";

		public Dictionary<ETextStyle, TextStyle> DataMap => _dataMap;

		public List<TextStyle> DataList => _dataList;

		public TextStyle this[ETextStyle key] => _dataMap[key];

		public TbTextStyle(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1931_default;
			__obf_state_1931_0:
				{
					TextStyle textStyle = TextStyle.DeserializeTextStyle((ByteBuf)(_buf));
					_dataList.Add(textStyle);
					_dataMap.Add(((TextStyle)(textStyle)).StyleType, textStyle);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1931_default:
				base..ctor();
				_dataMap = new Dictionary<ETextStyle, TextStyle>();
				_dataList = new List<TextStyle>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1931_2:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1931_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1931_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			TextStyle textStyle = default;
			int num2 = default;
						goto __obf_state_1932_default;
			__obf_state_1932_3:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				textStyle = TextStyle.DeserializeTextStyle((ByteBuf)(_buf));
				if (!((TableBase<TextStyle>)(this)).AddItem((TextStyle)(textStyle)))
				{
					goto __obf_state_1932_1;
				}
				goto IL_00b3;
			__obf_state_1932_4:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_004d;
			__obf_state_1932_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((TextStyle)(_dataMap[((TextStyle)(textStyle)).StyleType])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00b3;
			__obf_state_1932_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_004d;
			__obf_state_1932_2:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1932_3;
				}
			IL_00b3:
				goto __obf_state_1932_4;
			IL_004d:
				goto __obf_state_1932_2;


		}

		public override bool AddItem(TextStyle item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = (_dataMap.TryAdd(((TextStyle)(item)).StyleType, item) ? 0 : 3);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(TextStyle item)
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
					_dataMap.Remove(((TextStyle)(item)).StyleType);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<TextStyle> list = default;
			Func<TextStyle, ValueDropdownItem> func = default;
			while (true)
			{
				List<TextStyle> list2;
				Func<TextStyle, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (TextStyle x) => new ValueDropdownItem(((TextStyle)(x)).StyleType.ToString() + " " + ((TextStyle)(x)).DisplayName(), ((TextStyle)(x)).StyleType));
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
				case 1:
					{
						return ((IEnumerable<TextStyle>)(list)).Select((Func<TextStyle, ValueDropdownItem>)(func));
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

		public TextStyle GetOrDefault(ETextStyle key)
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

		public TextStyle Get(ETextStyle key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<TextStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((TextStyle)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<TextStyle>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((TextStyle)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
