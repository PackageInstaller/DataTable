namespace cfg.buff
{
	public class TbBuffRule : TableBase<BuffRule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<BuffRule, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(BuffRule x)
			{
				return new ValueDropdownItem(((BuffRule)(x)).Id.ToString() + " " + ((BuffRule)(x)).DisplayName(), ((BuffRule)(x)).Id);
			}
		}

		private readonly Dictionary<EBuffType, BuffRule> _dataMap;

		private readonly List<BuffRule> _dataList;

		public override string NameSpace => "buff";

		public Dictionary<EBuffType, BuffRule> DataMap => _dataMap;

		public List<BuffRule> DataList => _dataList;

		public BuffRule this[EBuffType key] => _dataMap[key];

		public TbBuffRule(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					BuffRule buffRule = BuffRule.DeserializeBuffRule((ByteBuf)(_buf));
					_dataList.Add(buffRule);
					_dataMap.Add(((BuffRule)(buffRule)).Id, buffRule);
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<EBuffType, BuffRule>();
					_dataList = new List<BuffRule>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			BuffRule buffRule = default;
			int num2 = default;
						goto __obf_state_1703_default;
			__obf_state_1703_0:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				buffRule = BuffRule.DeserializeBuffRule((ByteBuf)(_buf));
				if (!((TableBase<BuffRule>)(this)).AddItem((BuffRule)(buffRule)))
				{
					goto __obf_state_1703_4;
				}
				goto IL_004d;
			__obf_state_1703_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1703_0;
			__obf_state_1703_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((BuffRule)(_dataMap[((BuffRule)(buffRule)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_004d;
			__obf_state_1703_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005d;
			__obf_state_1703_2:
				{
					num2 -= 1;
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_1703_1;
			IL_004d:
				goto __obf_state_1703_2;


		}

		public override bool AddItem(BuffRule item)
		{
			int num = ((item == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataMap.TryAdd(((BuffRule)(item)).Id, item)) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(BuffRule item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataList.Remove(item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((BuffRule)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<BuffRule> list = default;
			Func<BuffRule, ValueDropdownItem> func = default;
			while (true)
			{
				List<BuffRule> list2;
				Func<BuffRule, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (BuffRule x) => new ValueDropdownItem(((BuffRule)(x)).Id.ToString() + " " + ((BuffRule)(x)).DisplayName(), ((BuffRule)(x)).Id));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<BuffRule>)(list)).Select((Func<BuffRule, ValueDropdownItem>)(func));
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

		public BuffRule GetOrDefault(EBuffType key)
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

		public BuffRule Get(EBuffType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<BuffRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BuffRule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<BuffRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((BuffRule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
