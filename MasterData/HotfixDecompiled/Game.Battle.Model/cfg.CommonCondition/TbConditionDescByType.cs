namespace cfg.CommonCondition
{
	public class TbConditionDescByType : TableBase<CConditionDescByType>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CConditionDescByType, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CConditionDescByType x)
			{
				return new ValueDropdownItem(((CConditionDescByType)(x)).Id + " " + ((CConditionDescByType)(x)).DisplayName(), ((CConditionDescByType)(x)).Id);
			}
		}

		private readonly Dictionary<int, CConditionDescByType> _dataMap;

		private readonly List<CConditionDescByType> _dataList;

		public override string NameSpace => "CommonCondition";

		public Dictionary<int, CConditionDescByType> DataMap => _dataMap;

		public List<CConditionDescByType> DataList => _dataList;

		public CConditionDescByType this[int key] => _dataMap[key];

		public TbConditionDescByType(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1669_default;
			__obf_state_1669_default:
				base..ctor();
				_dataMap = new Dictionary<int, CConditionDescByType>();
				_dataList = new List<CConditionDescByType>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1669_1:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1669_0;
				}
				return;
			__obf_state_1669_0:
				{
					CConditionDescByType cConditionDescByType = CConditionDescByType.DeserializeCConditionDescByType((ByteBuf)(_buf));
					_dataList.Add(cConditionDescByType);
					_dataMap.Add(((CConditionDescByType)(cConditionDescByType)).Id, cConditionDescByType);
					num2 -= 1;
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_1669_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			CConditionDescByType cConditionDescByType = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00c0;
				case 3:
					num3 -= 1;
					goto IL_00c0;
				case 2:
					if (num3 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CConditionDescByType)(_dataMap[((CConditionDescByType)(cConditionDescByType)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cConditionDescByType = CConditionDescByType.DeserializeCConditionDescByType((ByteBuf)(_buf));
						if (!((TableBase<CConditionDescByType>)(this)).AddItem((CConditionDescByType)(cConditionDescByType)))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00c0:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CConditionDescByType item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CConditionDescByType)(item)).Id, item) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CConditionDescByType item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CConditionDescByType)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CConditionDescByType> list = default;
			Func<CConditionDescByType, ValueDropdownItem> func = default;
			while (true)
			{
				List<CConditionDescByType> list2;
				Func<CConditionDescByType, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CConditionDescByType x) => new ValueDropdownItem(((CConditionDescByType)(x)).Id + " " + ((CConditionDescByType)(x)).DisplayName(), ((CConditionDescByType)(x)).Id));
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
						return ((IEnumerable<CConditionDescByType>)(list)).Select((Func<CConditionDescByType, ValueDropdownItem>)(func));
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

		public CConditionDescByType GetOrDefault(int key)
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

		public CConditionDescByType Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CConditionDescByType>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CConditionDescByType)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CConditionDescByType>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CConditionDescByType)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
