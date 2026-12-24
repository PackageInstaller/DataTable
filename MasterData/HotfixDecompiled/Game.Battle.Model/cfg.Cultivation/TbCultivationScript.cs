namespace cfg.Cultivation
{
	public class TbCultivationScript : TableBase<CCultivationScript>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCultivationScript, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCultivationScript x)
			{
				return new ValueDropdownItem(((cfg.Cultivation.CCultivationScript)(x)).ID + " " + ((cfg.Cultivation.CCultivationScript)(x)).DisplayName(), ((cfg.Cultivation.CCultivationScript)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCultivationScript> _dataMap;

		private readonly List<CCultivationScript> _dataList;

		public override string NameSpace => "Cultivation";

		public Dictionary<int, CCultivationScript> DataMap => _dataMap;

		public List<CCultivationScript> DataList => _dataList;

		public CCultivationScript this[int key] => _dataMap[key];

		public TbCultivationScript(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1862_default;
			__obf_state_1862_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCultivationScript>();
				_dataList = new List<CCultivationScript>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0054;
			__obf_state_1862_0:
				{
					CCultivationScript cCultivationScript = cfg.Cultivation.CCultivationScript.DeserializeCCultivationScript((ByteBuf)(_buf));
					_dataList.Add(cCultivationScript);
					_dataMap.Add(((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ID, cCultivationScript);
					num2 -= 1;
					goto IL_0054;
				}
			__obf_state_1862_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1862_0;
					}
					return;
				}
			IL_0054:
				goto __obf_state_1862_2;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			CCultivationScript cCultivationScript = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cCultivationScript = cfg.Cultivation.CCultivationScript.DeserializeCCultivationScript((ByteBuf)(_buf));
					if (!((TableBase<cfg.Cultivation.CCultivationScript>)(this)).AddItem((cfg.Cultivation.CCultivationScript)(cCultivationScript)))
					{
						num = 2;
						continue;
					}
					goto IL_003b;
				case 2:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.Cultivation.CCultivationScript)(_dataMap[((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_003b;
				case 3:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 0:
					{
						if (num2 > 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_003b:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CCultivationScript item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.Cultivation.CCultivationScript)(item)).ID, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCultivationScript item)
		{
			int num = ((item != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.Cultivation.CCultivationScript)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCultivationScript> list = default;
			Func<CCultivationScript, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCultivationScript> list2;
				Func<CCultivationScript, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCultivationScript x) => new ValueDropdownItem(((cfg.Cultivation.CCultivationScript)(x)).ID + " " + ((cfg.Cultivation.CCultivationScript)(x)).DisplayName(), ((cfg.Cultivation.CCultivationScript)(x)).ID));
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
				case 2:
					{
						return ((IEnumerable<cfg.Cultivation.CCultivationScript>)(list)).Select((Func<cfg.Cultivation.CCultivationScript, ValueDropdownItem>)(func));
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

		public CCultivationScript GetOrDefault(int key)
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

		public CCultivationScript Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationScript>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScript)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCultivationScript>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Cultivation.CCultivationScript)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
