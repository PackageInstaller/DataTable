namespace cfg.RedDot
{
	public class TbRedDot : TableBase<CRedDot>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CRedDot, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CRedDot x)
			{
				return new ValueDropdownItem(((cfg.RedDot.CRedDot)(x)).Id.ToString() + " " + ((cfg.RedDot.CRedDot)(x)).DisplayName(), ((cfg.RedDot.CRedDot)(x)).Id);
			}
		}

		private readonly Dictionary<ERedDot, CRedDot> _dataMap;

		private readonly List<CRedDot> _dataList;

		public override string NameSpace => "RedDot";

		public Dictionary<ERedDot, CRedDot> DataMap => _dataMap;

		public List<CRedDot> DataList => _dataList;

		public CRedDot this[ERedDot key] => _dataMap[key];

		public TbRedDot(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1559_default;
			__obf_state_1559_2:
				{
					CRedDot cRedDot = cfg.RedDot.CRedDot.DeserializeCRedDot((ByteBuf)(_buf));
					_dataList.Add(cRedDot);
					_dataMap.Add(((cfg.RedDot.CRedDot)(cRedDot)).Id, cRedDot);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_00ad;
				}
			__obf_state_1559_default:
				base..ctor();
				_dataMap = new Dictionary<ERedDot, CRedDot>();
				_dataList = new List<CRedDot>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00ad;
			__obf_state_1559_1:
				{
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					goto __obf_state_1559_2;
				}
			IL_00ad:
				goto __obf_state_1559_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			CRedDot cRedDot = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num2);
					((cfg.RedDot.CRedDot)(_dataMap[((cfg.RedDot.CRedDot)(cRedDot)).Id])).ReDeserialize((ByteBuf)(_buf));
					break;
				case 4:
					num3 -= 1;
					goto IL_0022;
				case 1:
					if (num3 > 0)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num3 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0022;
				case 2:
					{
						num2 = ((ByteBuf)(_buf)).ReaderIndex;
						cRedDot = cfg.RedDot.CRedDot.DeserializeCRedDot((ByteBuf)(_buf));
						if (!((TableBase<cfg.RedDot.CRedDot>)(this)).AddItem((cfg.RedDot.CRedDot)(cRedDot)))
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0022:
					num = 1;
					continue;
				}
				num = 4;
			}
		}

		public override bool AddItem(CRedDot item)
		{
			int num = ((item != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.RedDot.CRedDot)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CRedDot item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (_dataList.Remove(item) ? 3 : 0);
					break;
				case 3:
					_dataMap.Remove(((cfg.RedDot.CRedDot)(item)).Id);
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			List<CRedDot> list = default;
			Func<CRedDot, ValueDropdownItem> func = default;
			while (true)
			{
				List<CRedDot> list2;
				Func<CRedDot, ValueDropdownItem> func2;
				switch (num)
				{
				case 0:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CRedDot x) => new ValueDropdownItem(((cfg.RedDot.CRedDot)(x)).Id.ToString() + " " + ((cfg.RedDot.CRedDot)(x)).DisplayName(), ((cfg.RedDot.CRedDot)(x)).Id));
					goto IL_0057;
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
				case 2:
					{
						return ((IEnumerable<cfg.RedDot.CRedDot>)(list)).Select((Func<cfg.RedDot.CRedDot, ValueDropdownItem>)(func));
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

		public CRedDot GetOrDefault(ERedDot key)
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

		public CRedDot Get(ERedDot key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CRedDot>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.RedDot.CRedDot)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CRedDot>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.RedDot.CRedDot)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
