namespace cfg.passiveSkill
{
	public class TBDungeonSkill : TableBase<CDungeonSkill>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CDungeonSkill, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CDungeonSkill x)
			{
				return new ValueDropdownItem(((cfg.passiveSkill.CDungeonSkill)(x)).Type.ToString() + " " + ((cfg.passiveSkill.CDungeonSkill)(x)).DisplayName(), ((cfg.passiveSkill.CDungeonSkill)(x)).Type);
			}
		}

		private readonly Dictionary<cfg.DungeonConf.EDungeonType, CDungeonSkill> _dataMap;

		private readonly List<CDungeonSkill> _dataList;

		public override string NameSpace => "passiveSkill";

		public Dictionary<cfg.DungeonConf.EDungeonType, CDungeonSkill> DataMap => _dataMap;

		public List<CDungeonSkill> DataList => _dataList;

		public CDungeonSkill this[cfg.DungeonConf.EDungeonType key] => _dataMap[key];

		public TBDungeonSkill(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1973_default;
			__obf_state_1973_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.DungeonConf.EDungeonType, CDungeonSkill>();
				_dataList = new List<CDungeonSkill>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_001a;
			__obf_state_1973_0:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1973_2;
			__obf_state_1973_2:
				{
					CDungeonSkill cDungeonSkill = cfg.passiveSkill.CDungeonSkill.DeserializeCDungeonSkill((ByteBuf)(_buf));
					_dataList.Add(cDungeonSkill);
					_dataMap.Add(((cfg.passiveSkill.CDungeonSkill)(cDungeonSkill)).Type, cDungeonSkill);
					num2 -= 1;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1973_0;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 4;
			int num3 = default;
			CDungeonSkill cDungeonSkill = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.passiveSkill.CDungeonSkill)(_dataMap[((cfg.passiveSkill.CDungeonSkill)(cDungeonSkill)).Type])).ReDeserialize((ByteBuf)(_buf));
					goto IL_0025;
				case 0:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cDungeonSkill = cfg.passiveSkill.CDungeonSkill.DeserializeCDungeonSkill((ByteBuf)(_buf));
					if (!((TableBase<cfg.passiveSkill.CDungeonSkill>)(this)).AddItem((cfg.passiveSkill.CDungeonSkill)(cDungeonSkill)))
					{
						num = 1;
						continue;
					}
					goto IL_0025;
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 3:
					{
						num2 = ExprUtility.Subtract((num2), (1));
						break;
					}
					IL_0025:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		public override bool AddItem(CDungeonSkill item)
		{
			int num = ((item == null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!_dataMap.TryAdd(((cfg.passiveSkill.CDungeonSkill)(item)).Type, item)) ? 0 : 3);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CDungeonSkill item)
		{
			int num = ((item != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (_dataList.Remove(item) ? 1 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					_dataMap.Remove(((cfg.passiveSkill.CDungeonSkill)(item)).Type);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			Func<CDungeonSkill, ValueDropdownItem> func = default;
			List<CDungeonSkill> list = default;
			while (true)
			{
				List<CDungeonSkill> list2;
				Func<CDungeonSkill, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CDungeonSkill x) => new ValueDropdownItem(((cfg.passiveSkill.CDungeonSkill)(x)).Type.ToString() + " " + ((cfg.passiveSkill.CDungeonSkill)(x)).DisplayName(), ((cfg.passiveSkill.CDungeonSkill)(x)).Type));
					goto IL_0057;
				case 1:
					{
						return ((IEnumerable<cfg.passiveSkill.CDungeonSkill>)(list)).Select((Func<cfg.passiveSkill.CDungeonSkill, ValueDropdownItem>)(func));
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

		public CDungeonSkill GetOrDefault(cfg.DungeonConf.EDungeonType key)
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

		public CDungeonSkill Get(cfg.DungeonConf.EDungeonType key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CDungeonSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CDungeonSkill)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CDungeonSkill>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.passiveSkill.CDungeonSkill)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
