namespace cfg.Board
{
	public class TbRarityColor : TableBase<CRarityColor>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRarityColor, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRarityColor x)
			{
				return new ValueDropdownItem(((CRarityColor)(x)).Rarity.ToString() + " " + ((CRarityColor)(x)).DisplayName(), ((CRarityColor)(x)).Rarity);
			}
		}

		private readonly Dictionary<ERarityType, CRarityColor> _dataMap;

		private readonly List<CRarityColor> _dataList;

		public override string NameSpace => "Board";

		public Dictionary<ERarityType, CRarityColor> DataMap => _dataMap;

		public List<CRarityColor> DataList => _dataList;

		public CRarityColor this[ERarityType key] => _dataMap[key];

		public TbRarityColor(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1965_default;
			__obf_state_1965_default:
				base..ctor();
				_dataMap = new Dictionary<ERarityType, CRarityColor>();
				_dataList = new List<CRarityColor>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1965_0:
				if (num2 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1965_1;
				}
				return;
			__obf_state_1965_1:
				{
					CRarityColor cRarityColor = CRarityColor.DeserializeCRarityColor((ByteBuf)(_buf));
					_dataList.Add(cRarityColor);
					_dataMap.Add(((CRarityColor)(cRarityColor)).Rarity, cRarityColor);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1965_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CRarityColor cRarityColor = default;
						goto __obf_state_1966_default;
			__obf_state_1966_3:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1966_0;
			__obf_state_1966_1:
				num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_006c;
			__obf_state_1966_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_006c;
			__obf_state_1966_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cRarityColor = CRarityColor.DeserializeCRarityColor((ByteBuf)(_buf));
				if (!((TableBase<CRarityColor>)(this)).AddItem((CRarityColor)(cRarityColor)))
				{
					goto __obf_state_1966_4;
				}
				goto IL_0035;
			__obf_state_1966_4:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((CRarityColor)(_dataMap[((CRarityColor)(cRarityColor)).Rarity])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_1966_1;
			IL_006c:
				goto __obf_state_1966_3;


		}

		public override bool AddItem(CRarityColor item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CRarityColor)(item)).Rarity, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CRarityColor item)
		{
			int num = ((item == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!_dataList.Remove(item)) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((CRarityColor)(item)).Rarity);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CRarityColor, ValueDropdownItem> func = default;
			List<CRarityColor> list = default;
			while (true)
			{
				List<CRarityColor> list2;
				Func<CRarityColor, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CRarityColor x) => new ValueDropdownItem(((CRarityColor)(x)).Rarity.ToString() + " " + ((CRarityColor)(x)).DisplayName(), ((CRarityColor)(x)).Rarity));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CRarityColor>)(list)).Select((Func<CRarityColor, ValueDropdownItem>)(func));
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

		public CRarityColor GetOrDefault(ERarityType key)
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

		public CRarityColor Get(ERarityType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRarityColor>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRarityColor)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRarityColor>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CRarityColor)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
