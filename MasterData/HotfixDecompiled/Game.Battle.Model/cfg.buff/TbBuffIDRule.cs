namespace cfg.buff
{
	public class TbBuffIDRule : TableBase<CBuffIDRule>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CBuffIDRule, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CBuffIDRule x)
			{
				return new ValueDropdownItem(((CBuffIDRule)(x)).Id + " " + ((CBuffIDRule)(x)).DisplayName(), ((CBuffIDRule)(x)).Id);
			}
		}

		private readonly Dictionary<int, CBuffIDRule> _dataMap;

		private readonly List<CBuffIDRule> _dataList;

		public override string NameSpace => "buff";

		public Dictionary<int, CBuffIDRule> DataMap => _dataMap;

		public List<CBuffIDRule> DataList => _dataList;

		public CBuffIDRule this[int key] => _dataMap[key];

		public TbBuffIDRule(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1702_default;
			__obf_state_1702_0:
				{
					CBuffIDRule cBuffIDRule = CBuffIDRule.DeserializeCBuffIDRule((ByteBuf)(_buf));
					_dataList.Add(cBuffIDRule);
					_dataMap.Add(((CBuffIDRule)(cBuffIDRule)).Id, cBuffIDRule);
					num2 -= 1;
					goto IL_0061;
				}
			__obf_state_1702_default:
				base..ctor();
				_dataMap = new Dictionary<int, CBuffIDRule>();
				_dataList = new List<CBuffIDRule>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0061;
			__obf_state_1702_1:
				{
					if (num2 > 0)
					{
						goto __obf_state_1702_0;
					}
					return;
				}
			IL_0061:
				goto __obf_state_1702_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			CBuffIDRule cBuffIDRule = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cBuffIDRule = CBuffIDRule.DeserializeCBuffIDRule((ByteBuf)(_buf));
					if (!((TableBase<CBuffIDRule>)(this)).AddItem((CBuffIDRule)(cBuffIDRule)))
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CBuffIDRule)(_dataMap[((CBuffIDRule)(cBuffIDRule)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_009a;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_009a;
					}
					IL_009a:
					num = 2;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CBuffIDRule item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CBuffIDRule)(item)).Id, item) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CBuffIDRule item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((CBuffIDRule)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CBuffIDRule> list = default;
			Func<CBuffIDRule, ValueDropdownItem> func = default;
			while (true)
			{
				List<CBuffIDRule> list2;
				Func<CBuffIDRule, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CBuffIDRule x) => new ValueDropdownItem(((CBuffIDRule)(x)).Id + " " + ((CBuffIDRule)(x)).DisplayName(), ((CBuffIDRule)(x)).Id));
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
						return ((IEnumerable<CBuffIDRule>)(list)).Select((Func<CBuffIDRule, ValueDropdownItem>)(func));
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

		public CBuffIDRule GetOrDefault(int key)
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

		public CBuffIDRule Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CBuffIDRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffIDRule)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CBuffIDRule>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CBuffIDRule)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
