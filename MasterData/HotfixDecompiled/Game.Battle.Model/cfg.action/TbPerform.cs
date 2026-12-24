namespace cfg.action
{
	public class TbPerform : TableBase<CPerform>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPerform, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPerform x)
			{
				return new ValueDropdownItem(((CPerform)(x)).Type.ToString() + " " + ((CPerform)(x)).DisplayName(), ((CPerform)(x)).Type);
			}
		}

		private readonly Dictionary<cfg.Perform.EPerformType, CPerform> _dataMap;

		private readonly List<CPerform> _dataList;

		public override string NameSpace => "action";

		public Dictionary<cfg.Perform.EPerformType, CPerform> DataMap => _dataMap;

		public List<CPerform> DataList => _dataList;

		public CPerform this[cfg.Perform.EPerformType key] => _dataMap[key];

		public TbPerform(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_dataMap = new Dictionary<cfg.Perform.EPerformType, CPerform>();
					_dataList = new List<CPerform>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					CPerform cPerform = CPerform.DeserializeCPerform((ByteBuf)(_buf));
					_dataList.Add(cPerform);
					_dataMap.Add(((CPerform)(cPerform)).Type, cPerform);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
			CPerform cPerform = default;
						goto __obf_state_1902_default;
			__obf_state_1902_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1902_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPerform = CPerform.DeserializeCPerform((ByteBuf)(_buf));
				if (!((TableBase<CPerform>)(this)).AddItem((CPerform)(cPerform)))
				{
					goto __obf_state_1902_1;
				}
				goto IL_002a;
			__obf_state_1902_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CPerform)(_dataMap[((CPerform)(cPerform)).Type])).ReDeserialize((ByteBuf)(_buf));
				goto IL_002a;
			__obf_state_1902_0:
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1902_2;
			__obf_state_1902_3:
				{
					num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1902_0;
			IL_002a:
				goto __obf_state_1902_3;


		}

		public override bool AddItem(CPerform item)
		{
			int num = ((item != null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CPerform)(item)).Type, item) ? 0 : 1);
					break;
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPerform item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataMap.Remove(((CPerform)(item)).Type);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CPerform, ValueDropdownItem> func = default;
			List<CPerform> list = default;
			while (true)
			{
				List<CPerform> list2;
				Func<CPerform, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPerform x) => new ValueDropdownItem(((CPerform)(x)).Type.ToString() + " " + ((CPerform)(x)).DisplayName(), ((CPerform)(x)).Type));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CPerform>)(list)).Select((Func<CPerform, ValueDropdownItem>)(func));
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

		public CPerform GetOrDefault(cfg.Perform.EPerformType key)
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

		public CPerform Get(cfg.Perform.EPerformType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPerform>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerform)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPerform>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CPerform)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
