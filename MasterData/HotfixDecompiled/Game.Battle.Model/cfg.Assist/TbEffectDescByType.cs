namespace cfg.Assist
{
	public class TbEffectDescByType : TableBase<CEffectDescByType>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEffectDescByType, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CEffectDescByType x)
			{
				return new ValueDropdownItem(((CEffectDescByType)(x)).Id + " " + ((CEffectDescByType)(x)).DisplayName(), ((CEffectDescByType)(x)).Id);
			}
		}

		private readonly Dictionary<int, CEffectDescByType> _dataMap;

		private readonly List<CEffectDescByType> _dataList;

		public override string NameSpace => "Assist";

		public Dictionary<int, CEffectDescByType> DataMap => _dataMap;

		public List<CEffectDescByType> DataList => _dataList;

		public CEffectDescByType this[int key] => _dataMap[key];

		public TbEffectDescByType(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1747_default;
			__obf_state_1747_1:
				{
					CEffectDescByType cEffectDescByType = CEffectDescByType.DeserializeCEffectDescByType((ByteBuf)(_buf));
					_dataList.Add(cEffectDescByType);
					_dataMap.Add(((CEffectDescByType)(cEffectDescByType)).Id, cEffectDescByType);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009c;
				}
			__obf_state_1747_default:
				base..ctor();
				_dataMap = new Dictionary<int, CEffectDescByType>();
				_dataList = new List<CEffectDescByType>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009c;
			__obf_state_1747_2:
				{
					if (num2 <= 0)
					{
						return;
					}
					goto __obf_state_1747_1;
				}
			IL_009c:
				goto __obf_state_1747_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			CEffectDescByType cEffectDescByType = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 <= 0)
					{
						return;
					}
					num = 4;
					continue;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0053;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CEffectDescByType)(_dataMap[((CEffectDescByType)(cEffectDescByType)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cEffectDescByType = CEffectDescByType.DeserializeCEffectDescByType((ByteBuf)(_buf));
					if (!((TableBase<CEffectDescByType>)(this)).AddItem((CEffectDescByType)(cEffectDescByType)))
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0053;
					}
					IL_0053:
					num = 0;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CEffectDescByType item)
		{
			int num = ((item != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataMap.TryAdd(((CEffectDescByType)(item)).Id, item) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CEffectDescByType item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((CEffectDescByType)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 3 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CEffectDescByType, ValueDropdownItem> func = default;
			List<CEffectDescByType> list = default;
			while (true)
			{
				List<CEffectDescByType> list2;
				Func<CEffectDescByType, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CEffectDescByType x) => new ValueDropdownItem(((CEffectDescByType)(x)).Id + " " + ((CEffectDescByType)(x)).DisplayName(), ((CEffectDescByType)(x)).Id));
					goto IL_0057;
				case 0:
					{
						return ((IEnumerable<CEffectDescByType>)(list)).Select((Func<CEffectDescByType, ValueDropdownItem>)(func));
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

		public CEffectDescByType GetOrDefault(int key)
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

		public CEffectDescByType Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CEffectDescByType>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEffectDescByType)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CEffectDescByType>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CEffectDescByType)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
