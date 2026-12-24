namespace cfg.numeric
{
	public class TbNumeric : TableBase<Numeric>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Numeric, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(Numeric x)
			{
				return new ValueDropdownItem(((cfg.numeric.Numeric)(x)).Id.ToString() + " " + ((cfg.numeric.Numeric)(x)).DisplayName(), ((cfg.numeric.Numeric)(x)).Id);
			}
		}

		private readonly Dictionary<ENumericId, Numeric> _dataMap;

		private readonly List<Numeric> _dataList;

		public override string NameSpace => "numeric";

		public Dictionary<ENumericId, Numeric> DataMap => _dataMap;

		public List<Numeric> DataList => _dataList;

		public Numeric this[ENumericId key] => _dataMap[key];

		public TbNumeric(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1593_default;
			__obf_state_1593_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1593_1;
			__obf_state_1593_default:
				base..ctor();
				_dataMap = new Dictionary<ENumericId, Numeric>();
				_dataList = new List<Numeric>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1593_1:
				{
					Numeric numeric = cfg.numeric.Numeric.DeserializeNumeric((ByteBuf)(_buf));
					_dataList.Add(numeric);
					_dataMap.Add(((cfg.numeric.Numeric)(numeric)).Id, numeric);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1593_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			Numeric numeric = default;
						goto __obf_state_1594_default;
			__obf_state_1594_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0038;
			__obf_state_1594_3:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.numeric.Numeric)(_dataMap[((cfg.numeric.Numeric)(numeric)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0022;
			__obf_state_1594_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				numeric = cfg.numeric.Numeric.DeserializeNumeric((ByteBuf)(_buf));
				if (!((TableBase<cfg.numeric.Numeric>)(this)).AddItem((cfg.numeric.Numeric)(numeric)))
				{
					goto __obf_state_1594_3;
				}
				goto IL_0022;
			__obf_state_1594_4:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0038;
			__obf_state_1594_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1594_2;
					}
					return;
				}
			IL_0038:
				goto __obf_state_1594_0;
			IL_0022:
				goto __obf_state_1594_4;


		}

		public override bool AddItem(Numeric item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (_dataMap.TryAdd(((cfg.numeric.Numeric)(item)).Id, item) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(Numeric item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				case 3:
					_dataMap.Remove(((cfg.numeric.Numeric)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<Numeric, ValueDropdownItem> func = default;
			List<Numeric> list = default;
			while (true)
			{
				List<Numeric> list2;
				Func<Numeric, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (Numeric x) => new ValueDropdownItem(((cfg.numeric.Numeric)(x)).Id.ToString() + " " + ((cfg.numeric.Numeric)(x)).DisplayName(), ((cfg.numeric.Numeric)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.numeric.Numeric>)(list)).Select((Func<cfg.numeric.Numeric, ValueDropdownItem>)(func));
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

		public Numeric GetOrDefault(ENumericId key)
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

		public Numeric Get(ENumericId key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Numeric>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.Numeric)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Numeric>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.numeric.Numeric)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
