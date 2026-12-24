namespace cfg.Cultivation
{
	public class TbCultivationStatusTypeName : TableBase<CCultivationStatusTypeName>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationStatusTypeName, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationStatusTypeName x)
			{
				return new ValueDropdownItem(((CCultivationStatusTypeName)(x)).ID + " " + ((CCultivationStatusTypeName)(x)).DisplayName(), ((CCultivationStatusTypeName)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationStatusTypeName> _dataMap;

		private readonly List<CCultivationStatusTypeName> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationStatusTypeName> DataMap => _dataMap;

		public List<CCultivationStatusTypeName> DataList => _dataList;

		public CCultivationStatusTypeName this[int key] => _dataMap[key];

		public TbCultivationStatusTypeName(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1866_default;
			__obf_state_1866_0:
				{
					CCultivationStatusTypeName cCultivationStatusTypeName = CCultivationStatusTypeName.DeserializeCCultivationStatusTypeName((ByteBuf)(_buf));
					_dataList.Add(cCultivationStatusTypeName);
					_dataMap.Add(((CCultivationStatusTypeName)(cCultivationStatusTypeName)).ID, cCultivationStatusTypeName);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1866_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationStatusTypeName>();
				_dataList = new List<CCultivationStatusTypeName>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1866_1:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1866_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1866_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCultivationStatusTypeName cCultivationStatusTypeName = default;
			int num2 = default;
						goto __obf_state_1867_default;
			__obf_state_1867_4:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationStatusTypeName = CCultivationStatusTypeName.DeserializeCCultivationStatusTypeName((ByteBuf)(_buf));
				if (!((TableBase<CCultivationStatusTypeName>)(this)).AddItem((CCultivationStatusTypeName)(cCultivationStatusTypeName)))
				{
					goto __obf_state_1867_0;
				}
				goto IL_0035;
			__obf_state_1867_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCultivationStatusTypeName)(_dataMap[((CCultivationStatusTypeName)(cCultivationStatusTypeName)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0035;
			__obf_state_1867_3:
				num2 -= 1;
				goto IL_0065;
			__obf_state_1867_1:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1867_4;
			__obf_state_1867_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0065;
				}
			IL_0035:
				goto __obf_state_1867_3;
			IL_0065:
				goto __obf_state_1867_1;


		}

		public override bool AddItem(CCultivationStatusTypeName item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = (_dataMap.TryAdd(((CCultivationStatusTypeName)(item)).ID, item) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationStatusTypeName item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((CCultivationStatusTypeName)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationStatusTypeName> list = default;
			Func<CCultivationStatusTypeName, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationStatusTypeName> list2;
				Func<CCultivationStatusTypeName, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationStatusTypeName x) => new ValueDropdownItem(((CCultivationStatusTypeName)(x)).ID + " " + ((CCultivationStatusTypeName)(x)).DisplayName(), ((CCultivationStatusTypeName)(x)).ID));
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
						return ((IEnumerable<CCultivationStatusTypeName>)(list)).Select((Func<CCultivationStatusTypeName, ValueDropdownItem>)(func));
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

		public CCultivationStatusTypeName GetOrDefault(int key)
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

		public CCultivationStatusTypeName Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationStatusTypeName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationStatusTypeName)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationStatusTypeName>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationStatusTypeName)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
