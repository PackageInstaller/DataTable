namespace cfg.Cultivation
{
	public class TbCultivationStandby : TableBase<CCultivationStandby>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationStandby, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationStandby x)
			{
				return new ValueDropdownItem(((CCultivationStandby)(x)).ID + " " + ((CCultivationStandby)(x)).DisplayName(), ((CCultivationStandby)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationStandby> _dataMap;

		private readonly List<CCultivationStandby> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationStandby> DataMap => _dataMap;

		public List<CCultivationStandby> DataList => _dataList;

		public CCultivationStandby this[int key] => _dataMap[key];

		public TbCultivationStandby(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1864_default;
			__obf_state_1864_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationStandby>();
				_dataList = new List<CCultivationStandby>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009c;
			__obf_state_1864_2:
				{
					CCultivationStandby cCultivationStandby = CCultivationStandby.DeserializeCCultivationStandby((ByteBuf)(_buf));
					_dataList.Add(cCultivationStandby);
					_dataMap.Add(((CCultivationStandby)(cCultivationStandby)).ID, cCultivationStandby);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				}
			__obf_state_1864_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1864_2;
					}
					return;
				}
			IL_009c:
				goto __obf_state_1864_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			CCultivationStandby cCultivationStandby = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_007f;
				case 3:
					num3 -= 1;
					goto IL_007f;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CCultivationStandby)(_dataMap[((CCultivationStandby)(cCultivationStandby)).ID])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					if (num3 > 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cCultivationStandby = CCultivationStandby.DeserializeCCultivationStandby((ByteBuf)(_buf));
						if (!((TableBase<CCultivationStandby>)(this)).AddItem((CCultivationStandby)(cCultivationStandby)))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_007f:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CCultivationStandby item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataMap.TryAdd(((CCultivationStandby)(item)).ID, item)) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationStandby item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				case 1:
					_dataMap.Remove(((CCultivationStandby)(item)).ID);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			List<CCultivationStandby> list = default;
			Func<CCultivationStandby, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationStandby> list2;
				Func<CCultivationStandby, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationStandby x) => new ValueDropdownItem(((CCultivationStandby)(x)).ID + " " + ((CCultivationStandby)(x)).DisplayName(), ((CCultivationStandby)(x)).ID));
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
						return ((IEnumerable<CCultivationStandby>)(list)).Select((Func<CCultivationStandby, ValueDropdownItem>)(func));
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

		public CCultivationStandby GetOrDefault(int key)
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

		public CCultivationStandby Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationStandby>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationStandby)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationStandby>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCultivationStandby)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
