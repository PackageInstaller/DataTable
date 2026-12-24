namespace cfg.passiveSkill
{
	public class TBGloryNumericSkill : TableBase<CGloryNumericSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CGloryNumericSkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CGloryNumericSkill x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.CGloryNumericSkill)(x)).Id + " " + ((cfg.passiveSkill.CGloryNumericSkill)(x)).DisplayName(), ((cfg.passiveSkill.CGloryNumericSkill)(x)).Id);
			}
		}

		private readonly Dictionary<int, CGloryNumericSkill> _dataMap;

		private readonly List<CGloryNumericSkill> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<int, CGloryNumericSkill> DataMap => _dataMap;

		public List<CGloryNumericSkill> DataList => _dataList;

		public CGloryNumericSkill this[int key] => _dataMap[key];

		public TBGloryNumericSkill(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CGloryNumericSkill cGloryNumericSkill = cfg.passiveSkill.CGloryNumericSkill.DeserializeCGloryNumericSkill((ByteBuf)(_buf));
					_dataList.Add(cGloryNumericSkill);
					_dataMap.Add(((cfg.passiveSkill.CGloryNumericSkill)(cGloryNumericSkill)).Id, cGloryNumericSkill);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CGloryNumericSkill>();
					_dataList = new List<CGloryNumericSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CGloryNumericSkill cGloryNumericSkill = default;
			int num2 = default;
						goto __obf_state_1974_default;
			__obf_state_1974_4:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.passiveSkill.CGloryNumericSkill)(_dataMap[((cfg.passiveSkill.CGloryNumericSkill)(cGloryNumericSkill)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_006d;
			__obf_state_1974_3:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0075;
			__obf_state_1974_1:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cGloryNumericSkill = cfg.passiveSkill.CGloryNumericSkill.DeserializeCGloryNumericSkill((ByteBuf)(_buf));
				if (!((TableBase<cfg.passiveSkill.CGloryNumericSkill>)(this)).AddItem((cfg.passiveSkill.CGloryNumericSkill)(cGloryNumericSkill)))
				{
					goto __obf_state_1974_4;
				}
				goto IL_006d;
			__obf_state_1974_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0075;
			__obf_state_1974_2:
				{
					if (num2 > 0)
					{
						goto __obf_state_1974_1;
					}
					return;
				}
			IL_006d:
				goto __obf_state_1974_3;
			IL_0075:
				goto __obf_state_1974_2;


		}

		public override bool AddItem(CGloryNumericSkill item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.passiveSkill.CGloryNumericSkill)(item)).Id, item) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CGloryNumericSkill item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataMap.Remove(((cfg.passiveSkill.CGloryNumericSkill)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CGloryNumericSkill> list = default;
			Func<CGloryNumericSkill, ValueDropdownItem> func = default;
			while (true)
			{
				List<CGloryNumericSkill> list2;
				Func<CGloryNumericSkill, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CGloryNumericSkill x) => new ValueDropdownItem(((cfg.passiveSkill.CGloryNumericSkill)(x)).Id + " " + ((cfg.passiveSkill.CGloryNumericSkill)(x)).DisplayName(), ((cfg.passiveSkill.CGloryNumericSkill)(x)).Id));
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
						return ((IEnumerable<cfg.passiveSkill.CGloryNumericSkill>)(list)).Select((Func<cfg.passiveSkill.CGloryNumericSkill, ValueDropdownItem>)(func));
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

		public CGloryNumericSkill GetOrDefault(int key)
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

		public CGloryNumericSkill Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CGloryNumericSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CGloryNumericSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CGloryNumericSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CGloryNumericSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
