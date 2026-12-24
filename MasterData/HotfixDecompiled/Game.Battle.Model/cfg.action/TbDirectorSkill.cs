namespace cfg.action
{
	public class TbDirectorSkill : TableBase<CDirectorSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDirectorSkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDirectorSkill x)
			{
				return new ValueDropdownItem(((CDirectorSkill)(x)).ID + " " + ((CDirectorSkill)(x)).DisplayName(), ((CDirectorSkill)(x)).ID);
			}
		}

		private readonly Dictionary<int, CDirectorSkill> _dataMap;

		private readonly List<CDirectorSkill> _dataList;

		public override string NameSpace => "action";

		public Dictionary<int, CDirectorSkill> DataMap => _dataMap;

		public List<CDirectorSkill> DataList => _dataList;

		public CDirectorSkill this[int key] => _dataMap[key];

		public TbDirectorSkill(ByteBuf _buf)
		{
			int num = 1;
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
					num = 0;
					continue;
				case 0:
				{
					CDirectorSkill cDirectorSkill = CDirectorSkill.DeserializeCDirectorSkill((ByteBuf)(_buf));
					_dataList.Add(cDirectorSkill);
					_dataMap.Add(((CDirectorSkill)(cDirectorSkill)).ID, cDirectorSkill);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CDirectorSkill>();
					_dataList = new List<CDirectorSkill>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 2;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CDirectorSkill cDirectorSkill = default;
			int num2 = default;
						goto __obf_state_1898_default;
			__obf_state_1898_1:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((CDirectorSkill)(_dataMap[((CDirectorSkill)(cDirectorSkill)).ID])).ReDeserialize((ByteBuf)(_buf));
				goto IL_009d;
			__obf_state_1898_3:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00a8;
			__obf_state_1898_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cDirectorSkill = CDirectorSkill.DeserializeCDirectorSkill((ByteBuf)(_buf));
				if (!((TableBase<CDirectorSkill>)(this)).AddItem((CDirectorSkill)(cDirectorSkill)))
				{
					goto __obf_state_1898_1;
				}
				goto IL_009d;
			__obf_state_1898_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1898_2;
			__obf_state_1898_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_00a8;
				}
			IL_009d:
				goto __obf_state_1898_3;
			IL_00a8:
				goto __obf_state_1898_0;


		}

		public override bool AddItem(CDirectorSkill item)
		{
			int num = ((item == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (_dataMap.TryAdd(((CDirectorSkill)(item)).ID, item) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CDirectorSkill item)
		{
			int num = ((item == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataMap.Remove(((CDirectorSkill)(item)).ID);
					return (byte)(1) != 0;
				case 0:
					num = ((!_dataList.Remove(item)) ? 1 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CDirectorSkill, ValueDropdownItem> func = default;
			List<CDirectorSkill> list = default;
			while (true)
			{
				List<CDirectorSkill> list2;
				Func<CDirectorSkill, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDirectorSkill x) => new ValueDropdownItem(((CDirectorSkill)(x)).ID + " " + ((CDirectorSkill)(x)).DisplayName(), ((CDirectorSkill)(x)).ID));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CDirectorSkill>)(list)).Select((Func<CDirectorSkill, ValueDropdownItem>)(func));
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

		public CDirectorSkill GetOrDefault(int key)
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

		public CDirectorSkill Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDirectorSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDirectorSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDirectorSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CDirectorSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
