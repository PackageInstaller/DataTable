namespace cfg.Cultivation
{
	public class TbCultivationStatus : TableBase<CCultivationStatus>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationStatus, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationStatus x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationStatus)(x)).ID + " " + ((cfg.Cultivation.CCultivationStatus)(x)).DisplayName(), ((cfg.Cultivation.CCultivationStatus)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationStatus> _dataMap;

		private readonly List<CCultivationStatus> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationStatus> DataMap => _dataMap;

		public List<CCultivationStatus> DataList => _dataList;

		public CCultivationStatus this[int key] => _dataMap[key];

		public TbCultivationStatus(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CCultivationStatus>();
					_dataList = new List<CCultivationStatus>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
				{
					CCultivationStatus cCultivationStatus = cfg.Cultivation.CCultivationStatus.DeserializeCCultivationStatus((ByteBuf)(_buf));
					_dataList.Add(cCultivationStatus);
					_dataMap.Add(((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).ID, cCultivationStatus);
					num2 = ExprUtility.Subtract((num2), (1));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCultivationStatus cCultivationStatus = default;
						goto __obf_state_1865_default;
			__obf_state_1865_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0050;
			__obf_state_1865_4:
				num3 -= 1;
				goto IL_0050;
			__obf_state_1865_2:
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1865_0;
				}
				return;
			__obf_state_1865_0:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCultivationStatus = cfg.Cultivation.CCultivationStatus.DeserializeCCultivationStatus((ByteBuf)(_buf));
				if (!((TableBase<cfg.Cultivation.CCultivationStatus>)(this)).AddItem((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)))
				{
					goto __obf_state_1865_3;
				}
				goto IL_0022;
			__obf_state_1865_3:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Cultivation.CCultivationStatus)(_dataMap[((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1865_4;
			IL_0050:
				goto __obf_state_1865_2;


		}

		public override bool AddItem(CCultivationStatus item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.Cultivation.CCultivationStatus)(item)).ID, item) ? 1 : 2);
					break;
				case 1:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationStatus item)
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
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationStatus)(item)).ID);
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CCultivationStatus, ValueDropdownItem> func = default;
			List<CCultivationStatus> list = default;
			while (true)
			{
				List<CCultivationStatus> list2;
				Func<CCultivationStatus, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CCultivationStatus x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationStatus)(x)).ID + " " + ((cfg.Cultivation.CCultivationStatus)(x)).DisplayName(), ((cfg.Cultivation.CCultivationStatus)(x)).ID));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationStatus>)(list)).Select((Func<cfg.Cultivation.CCultivationStatus, ValueDropdownItem>)(func));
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

		public CCultivationStatus GetOrDefault(int key)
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

		public CCultivationStatus Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationStatus>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationStatus)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationStatus>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationStatus)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
