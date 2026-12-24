namespace cfg.func
{
	public class TbFunc : TableBase<CFunc>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CFunc, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CFunc x)
			{
				return new ValueDropdownItem(((CFunc)(x)).Id.ToString() + " " + ((CFunc)(x)).DisplayName(), ((CFunc)(x)).Id);
			}
		}

		private readonly Dictionary<EFuncId, CFunc> _dataMap;

		private readonly List<CFunc> _dataList;

		public override string NameSpace => "func";

		public Dictionary<EFuncId, CFunc> DataMap => _dataMap;

		public List<CFunc> DataList => _dataList;

		public CFunc this[EFuncId key] => _dataMap[key];

		public TbFunc(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1632_default;
			__obf_state_1632_default:
				base..ctor();
				_dataMap = new Dictionary<EFuncId, CFunc>();
				_dataList = new List<CFunc>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1632_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1632_2;
			__obf_state_1632_2:
				{
					CFunc cFunc = CFunc.DeserializeCFunc((ByteBuf)(_buf));
					_dataList.Add(cFunc);
					_dataMap.Add(((CFunc)(cFunc)).Id, cFunc);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1632_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CFunc cFunc = default;
			int num2 = default;
						goto __obf_state_1633_default;
			__obf_state_1633_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cFunc = CFunc.DeserializeCFunc((ByteBuf)(_buf));
				if (!((TableBase<CFunc>)(this)).AddItem((CFunc)(cFunc)))
				{
					goto __obf_state_1633_0;
				}
				goto IL_0065;
			__obf_state_1633_1:
				num2 -= 1;
				goto IL_005d;
			__obf_state_1633_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CFunc)(_dataMap[((CFunc)(cFunc)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0065;
			__obf_state_1633_4:
				if (num2 > 0)
				{
					goto __obf_state_1633_2;
				}
				return;
			__obf_state_1633_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_005d;
				}
			IL_0065:
				goto __obf_state_1633_1;
			IL_005d:
				goto __obf_state_1633_4;


		}

		public override bool AddItem(CFunc item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CFunc)(item)).Id, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CFunc item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				case 3:
					_dataMap.Remove(((CFunc)(item)).Id);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CFunc, ValueDropdownItem> func = default;
			List<CFunc> list = default;
			while (true)
			{
				List<CFunc> list2;
				Func<CFunc, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CFunc x) => new ValueDropdownItem(((CFunc)(x)).Id.ToString() + " " + ((CFunc)(x)).DisplayName(), ((CFunc)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CFunc>)(list)).Select((Func<CFunc, ValueDropdownItem>)(func));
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

		public CFunc GetOrDefault(EFuncId key)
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

		public CFunc Get(EFuncId key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CFunc>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFunc)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CFunc>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CFunc)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
