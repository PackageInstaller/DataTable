namespace cfg.MainInterface
{
	public class TbSpot : TableBase<CSpot>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CSpot, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CSpot x)
			{
				return new ValueDropdownItem(((CSpot)(x)).SpotId + " " + ((CSpot)(x)).DisplayName(), ((CSpot)(x)).SpotId);
			}
		}

		private readonly Dictionary<int, CSpot> _dataMap;

		private readonly List<CSpot> _dataList;

		public override string NameSpace => "MainInterface";

		public Dictionary<int, CSpot> DataMap => _dataMap;

		public List<CSpot> DataList => _dataList;

		public CSpot this[int key] => _dataMap[key];

		public TbSpot(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CSpot cSpot = CSpot.DeserializeCSpot((ByteBuf)(_buf));
					_dataList.Add(cSpot);
					_dataMap.Add(((CSpot)(cSpot)).SpotId, cSpot);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 2:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CSpot>();
					_dataList = new List<CSpot>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CSpot cSpot = default;
						goto __obf_state_1818_default;
			__obf_state_1818_4:
				num3 = ExprUtility.Subtract((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_005f;
			__obf_state_1818_2:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cSpot = CSpot.DeserializeCSpot((ByteBuf)(_buf));
				if (!((TableBase<CSpot>)(this)).AddItem((CSpot)(cSpot)))
				{
					goto __obf_state_1818_0;
				}
				goto IL_0035;
			__obf_state_1818_1:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1818_2;
				}
				return;
			__obf_state_1818_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_005f;
			__obf_state_1818_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CSpot)(_dataMap[((CSpot)(cSpot)).SpotId])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0035;
				}
			IL_005f:
				goto __obf_state_1818_1;
			IL_0035:
				goto __obf_state_1818_4;


		}

		public override bool AddItem(CSpot item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					num = (_dataMap.TryAdd(((CSpot)(item)).SpotId, item) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CSpot item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((CSpot)(item)).SpotId);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CSpot, ValueDropdownItem> func = default;
			List<CSpot> list = default;
			while (true)
			{
				List<CSpot> list2;
				Func<CSpot, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CSpot x) => new ValueDropdownItem(((CSpot)(x)).SpotId + " " + ((CSpot)(x)).DisplayName(), ((CSpot)(x)).SpotId));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CSpot>)(list)).Select((Func<CSpot, ValueDropdownItem>)(func));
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

		public CSpot GetOrDefault(int key)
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

		public CSpot Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CSpot>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpot)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CSpot>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CSpot)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
