namespace cfg.passiveSkill
{
	public class TBNumericSkill : TableBase<CNumericSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CNumericSkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CNumericSkill x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.CNumericSkill)(x)).Id + " " + ((cfg.passiveSkill.CNumericSkill)(x)).DisplayName(), ((cfg.passiveSkill.CNumericSkill)(x)).Id);
			}
		}

		private readonly Dictionary<int, CNumericSkill> _dataMap;

		private readonly List<CNumericSkill> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<int, CNumericSkill> DataMap => _dataMap;

		public List<CNumericSkill> DataList => _dataList;

		public CNumericSkill this[int key] => _dataMap[key];

		public TBNumericSkill(ByteBuf _buf)
		{
			int num = 0;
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
					num = 2;
					continue;
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CNumericSkill>();
					_dataList = new List<CNumericSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 2:
				{
					CNumericSkill cNumericSkill = cfg.passiveSkill.CNumericSkill.DeserializeCNumericSkill((ByteBuf)(_buf));
					_dataList.Add(cNumericSkill);
					_dataMap.Add(((cfg.passiveSkill.CNumericSkill)(cNumericSkill)).Id, cNumericSkill);
					num2 -= 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			CNumericSkill cNumericSkill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cNumericSkill = cfg.passiveSkill.CNumericSkill.DeserializeCNumericSkill((ByteBuf)(_buf));
					if (!((TableBase<cfg.passiveSkill.CNumericSkill>)(this)).AddItem((cfg.passiveSkill.CNumericSkill)(cNumericSkill)))
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.passiveSkill.CNumericSkill)(_dataMap[((cfg.passiveSkill.CNumericSkill)(cNumericSkill)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0052;
				case 4:
					if (num2 > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						goto IL_0052;
					}
					IL_0052:
					num = 4;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CNumericSkill item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.passiveSkill.CNumericSkill)(item)).Id, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CNumericSkill item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((cfg.passiveSkill.CNumericSkill)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CNumericSkill, ValueDropdownItem> func = default;
			List<CNumericSkill> list = default;
			while (true)
			{
				List<CNumericSkill> list2;
				Func<CNumericSkill, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CNumericSkill x) => new ValueDropdownItem(((cfg.passiveSkill.CNumericSkill)(x)).Id + " " + ((cfg.passiveSkill.CNumericSkill)(x)).DisplayName(), ((cfg.passiveSkill.CNumericSkill)(x)).Id));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.passiveSkill.CNumericSkill>)(list)).Select((Func<cfg.passiveSkill.CNumericSkill, ValueDropdownItem>)(func));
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

		public CNumericSkill GetOrDefault(int key)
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

		public CNumericSkill Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CNumericSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CNumericSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CNumericSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CNumericSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
