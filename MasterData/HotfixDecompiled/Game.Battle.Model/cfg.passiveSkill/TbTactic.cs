namespace cfg.passiveSkill
{
	public class TbTactic : TableBase<CTactic>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTactic, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTactic x)
			{
				return new ValueDropdownItem(((CTactic)(x)).Type.ToString() + " " + ((CTactic)(x)).DisplayName(), ((CTactic)(x)).Type);
			}
		}

		private readonly Dictionary<cfg.passive.EAgainstTag, CTactic> _dataMap;

		private readonly List<CTactic> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<cfg.passive.EAgainstTag, CTactic> DataMap => _dataMap;

		public List<CTactic> DataList => _dataList;

		public CTactic this[cfg.passive.EAgainstTag key] => _dataMap[key];

		public TbTactic(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1977_default;
			__obf_state_1977_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.passive.EAgainstTag, CTactic>();
				_dataList = new List<CTactic>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1977_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1977_1;
			__obf_state_1977_1:
				{
					CTactic cTactic = CTactic.DeserializeCTactic((ByteBuf)(_buf));
					_dataList.Add(cTactic);
					_dataMap.Add(((CTactic)(cTactic)).Type, cTactic);
					num2 = ExprUtility.Subtract((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1977_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			CTactic cTactic = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTactic = CTactic.DeserializeCTactic((ByteBuf)(_buf));
					if (!((TableBase<CTactic>)(this)).AddItem((CTactic)(cTactic)))
					{
						num = 4;
						continue;
					}
					goto IL_0025;
				case 4:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((CTactic)(_dataMap[((CTactic)(cTactic)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				case 2:
					num2 -= 1;
					break;
				default:
					{
						num2 = ((ByteBuf)(_buf)).ReadSize();
						break;
					}
					IL_0025:
					num = 2;
					continue;
				}
				num = 3;
			}
		}

		public override bool AddItem(CTactic item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!_dataMap.TryAdd(((CTactic)(item)).Type, item)) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					_dataList.Add(item);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CTactic item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((CTactic)(item)).Type);
					return (byte)(1) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 2;
			Func<CTactic, ValueDropdownItem> func = default;
			List<CTactic> list = default;
			while (true)
			{
				List<CTactic> list2;
				Func<CTactic, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CTactic x) => new ValueDropdownItem(((CTactic)(x)).Type.ToString() + " " + ((CTactic)(x)).DisplayName(), ((CTactic)(x)).Type));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<CTactic>)(list)).Select((Func<CTactic, ValueDropdownItem>)(func));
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

		public CTactic GetOrDefault(cfg.passive.EAgainstTag key)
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

		public CTactic Get(cfg.passive.EAgainstTag key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTactic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTactic)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTactic>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((CTactic)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
