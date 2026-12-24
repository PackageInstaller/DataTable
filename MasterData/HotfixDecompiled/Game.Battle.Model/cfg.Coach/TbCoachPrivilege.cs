namespace cfg.Coach
{
	public class TbCoachPrivilege : TableBase<CCoachPrivilege>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CCoachPrivilege, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CCoachPrivilege x)
			{
				return new ValueDropdownItem(((cfg.Coach.CCoachPrivilege)(x)).ID + " " + ((cfg.Coach.CCoachPrivilege)(x)).DisplayName(), ((cfg.Coach.CCoachPrivilege)(x)).ID);
			}
		}

		private readonly Dictionary<int, CCoachPrivilege> _dataMap;

		private readonly List<CCoachPrivilege> _dataList;

		public override string NameSpace => "Coach";

		public Dictionary<int, CCoachPrivilege> DataMap => _dataMap;

		public List<CCoachPrivilege> DataList => _dataList;

		public CCoachPrivilege this[int key] => _dataMap[key];

		public TbCoachPrivilege(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1673_default;
			__obf_state_1673_default:
				base..ctor();
				_dataMap = new Dictionary<int, CCoachPrivilege>();
				_dataList = new List<CCoachPrivilege>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_009c;
			__obf_state_1673_2:
				{
					CCoachPrivilege cCoachPrivilege = cfg.Coach.CCoachPrivilege.DeserializeCCoachPrivilege((ByteBuf)(_buf));
					_dataList.Add(cCoachPrivilege);
					_dataMap.Add(((cfg.Coach.CCoachPrivilege)(cCoachPrivilege)).ID, cCoachPrivilege);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_009c;
				}
			__obf_state_1673_0:
				{
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_1673_2;
					}
					return;
				}
			IL_009c:
				goto __obf_state_1673_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
			CCoachPrivilege cCoachPrivilege = default;
						goto __obf_state_1674_default;
			__obf_state_1674_default:
				num3 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_008b;
			__obf_state_1674_1:
				if (num3 <= 0)
				{
					return;
				}
				goto __obf_state_1674_4;
			__obf_state_1674_3:
				num3 -= 1;
				goto IL_008b;
			__obf_state_1674_4:
				num2 = ((ByteBuf)(_buf)).ReaderIndex;
				cCoachPrivilege = cfg.Coach.CCoachPrivilege.DeserializeCCoachPrivilege((ByteBuf)(_buf));
				if (!((TableBase<cfg.Coach.CCoachPrivilege>)(this)).AddItem((cfg.Coach.CCoachPrivilege)(cCoachPrivilege)))
				{
					goto __obf_state_1674_0;
				}
				goto IL_0096;
			__obf_state_1674_0:
				{
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.Coach.CCoachPrivilege)(_dataMap[((cfg.Coach.CCoachPrivilege)(cCoachPrivilege)).ID])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0096;
				}
			IL_0096:
				goto __obf_state_1674_3;
			IL_008b:
				goto __obf_state_1674_1;


		}

		public override bool AddItem(CCoachPrivilege item)
		{
			int num = ((item != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((!_dataMap.TryAdd(((cfg.Coach.CCoachPrivilege)(item)).ID, item)) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CCoachPrivilege item)
		{
			int num = ((item != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					_dataMap.Remove(((cfg.Coach.CCoachPrivilege)(item)).ID);
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (_dataList.Remove(item) ? 1 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CCoachPrivilege> list = default;
			Func<CCoachPrivilege, ValueDropdownItem> func = default;
			while (true)
			{
				List<CCoachPrivilege> list2;
				Func<CCoachPrivilege, ValueDropdownItem> func2;
				switch (num)
				{
				case 1:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CCoachPrivilege x) => new ValueDropdownItem(((cfg.Coach.CCoachPrivilege)(x)).ID + " " + ((cfg.Coach.CCoachPrivilege)(x)).DisplayName(), ((cfg.Coach.CCoachPrivilege)(x)).ID));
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
						return ((IEnumerable<cfg.Coach.CCoachPrivilege>)(list)).Select((Func<cfg.Coach.CCoachPrivilege, ValueDropdownItem>)(func));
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

		public CCoachPrivilege GetOrDefault(int key)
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

		public CCoachPrivilege Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CCoachPrivilege>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Coach.CCoachPrivilege)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CCoachPrivilege>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.Coach.CCoachPrivilege)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
