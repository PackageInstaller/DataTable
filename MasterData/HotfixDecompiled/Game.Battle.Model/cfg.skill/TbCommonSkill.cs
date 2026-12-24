namespace cfg.skill
{
	public class TbCommonSkill : TableBase<CCommonSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCommonSkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCommonSkill x)
			{
				return new ValueDropdownItem(((CCommonSkill)(x)).Id + " " + ((CCommonSkill)(x)).DisplayName(), ((CCommonSkill)(x)).Id);
			}
		}

		private readonly Dictionary<int, CCommonSkill> _dataMap;

		private readonly List<CCommonSkill> _dataList;

		public override string NameSpace => "skill";

		public Dictionary<int, CCommonSkill> DataMap => _dataMap;

		public List<CCommonSkill> DataList => _dataList;

		public CCommonSkill this[int key] => _dataMap[key];

		public TbCommonSkill(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1840_default;
			__obf_state_1840_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCommonSkill>();
				_dataList = new List<CCommonSkill>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1840_2:
				{
					CCommonSkill cCommonSkill = CCommonSkill.DeserializeCCommonSkill((ByteBuf)(_buf));
					_dataList.Add(cCommonSkill);
					_dataMap.Add(((CCommonSkill)(cCommonSkill)).Id, cCommonSkill);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			__obf_state_1840_0:
				{
					if (num2 > 0)
					{
						goto __obf_state_1840_2;
					}
					return;
				}
			IL_001a:
				goto __obf_state_1840_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CCommonSkill cCommonSkill = default;
			int num2 = default;
						goto __obf_state_1841_default;
			__obf_state_1841_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CCommonSkill)(_dataMap[((CCommonSkill)(cCommonSkill)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_00c6;
			__obf_state_1841_3:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_0054;
			__obf_state_1841_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cCommonSkill = CCommonSkill.DeserializeCCommonSkill((ByteBuf)(_buf));
				if (!((TableBase<CCommonSkill>)(this)).AddItem((CCommonSkill)(cCommonSkill)))
				{
					goto __obf_state_1841_1;
				}
				goto IL_00c6;
			__obf_state_1841_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1841_2;
			__obf_state_1841_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0054;
				}
			IL_00c6:
				goto __obf_state_1841_3;
			IL_0054:
				goto __obf_state_1841_0;


		}

		public override bool AddItem(CCommonSkill item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((CCommonSkill)(item)).Id, item)) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCommonSkill item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CCommonSkill)(item)).Id);
					return (byte)(1) != 0;
				case 2:
					num = ((!_dataList.Remove(item)) ? 0 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CCommonSkill, ValueDropdownItem> func = default;
			List<CCommonSkill> list = default;
			while (true)
			{
				List<CCommonSkill> list2;
				Func<CCommonSkill, ValueDropdownItem> func2;
				switch (num)
				{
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
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCommonSkill x) => new ValueDropdownItem(((CCommonSkill)(x)).Id + " " + ((CCommonSkill)(x)).DisplayName(), ((CCommonSkill)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<CCommonSkill>)(list)).Select((Func<CCommonSkill, ValueDropdownItem>)(func));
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

		public CCommonSkill GetOrDefault(int key)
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

		public CCommonSkill Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCommonSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCommonSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CCommonSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
