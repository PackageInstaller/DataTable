namespace cfg.PresetTeam
{
	public class TBTeamsNameConf : TableBase<CTeamsNameConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CTeamsNameConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CTeamsNameConf x)
			{
				return new ValueDropdownItem(((cfg.PresetTeam.CTeamsNameConf)(x)).Id.ToString() + " " + ((cfg.PresetTeam.CTeamsNameConf)(x)).DisplayName(), ((cfg.PresetTeam.CTeamsNameConf)(x)).Id);
			}
		}

		private readonly Dictionary<cfg.TeamName.TeamID, CTeamsNameConf> _dataMap;

		private readonly List<CTeamsNameConf> _dataList;

		public override string NameSpace => "PresetTeam";

		public Dictionary<cfg.TeamName.TeamID, CTeamsNameConf> DataMap => _dataMap;

		public List<CTeamsNameConf> DataList => _dataList;

		public CTeamsNameConf this[cfg.TeamName.TeamID key] => _dataMap[key];

		public TBTeamsNameConf(ByteBuf _buf)
		{
			int num2 = default;
						goto __obf_state_1587_default;
			__obf_state_1587_default:
				base..ctor();
				_dataMap = new Dictionary<cfg.TeamName.TeamID, CTeamsNameConf>();
				_dataList = new List<CTeamsNameConf>();
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_0022;
			__obf_state_1587_1:
				if (num2 > 0)
				{
					goto __obf_state_1587_0;
				}
				return;
			__obf_state_1587_0:
				{
					CTeamsNameConf cTeamsNameConf = cfg.PresetTeam.CTeamsNameConf.DeserializeCTeamsNameConf((ByteBuf)(_buf));
					_dataList.Add(cTeamsNameConf);
					_dataMap.Add(((cfg.PresetTeam.CTeamsNameConf)(cTeamsNameConf)).Id, cTeamsNameConf);
					num2 -= 1;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1587_1;


		}

		public void ReloadData(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			CTeamsNameConf cTeamsNameConf = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					num3 = ((ByteBuf)(_buf)).ReaderIndex;
					cTeamsNameConf = cfg.PresetTeam.CTeamsNameConf.DeserializeCTeamsNameConf((ByteBuf)(_buf));
					if (!((TableBase<cfg.PresetTeam.CTeamsNameConf>)(this)).AddItem((cfg.PresetTeam.CTeamsNameConf)(cTeamsNameConf)))
					{
						num = 0;
						continue;
					}
					goto IL_00c4;
				case 0:
					((ByteBuf)(_buf)).ReaderIndex = (num3);
					((cfg.PresetTeam.CTeamsNameConf)(_dataMap[((cfg.PresetTeam.CTeamsNameConf)(cTeamsNameConf)).Id])).ReDeserialize((ByteBuf)(_buf));
					goto IL_00c4;
				case 3:
					{
						num2 -= 1;
						break;
					}
					IL_00c4:
					num = 3;
					continue;
				}
				num = 1;
			}
		}

		public override bool AddItem(CTeamsNameConf item)
		{
			int num = ((item == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 2:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (_dataMap.TryAdd(((cfg.PresetTeam.CTeamsNameConf)(item)).Id, item) ? 2 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CTeamsNameConf item)
		{
			int num = ((item == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					_dataMap.Remove(((cfg.PresetTeam.CTeamsNameConf)(item)).Id);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = (_dataList.Remove(item) ? 3 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 0;
			List<CTeamsNameConf> list = default;
			Func<CTeamsNameConf, ValueDropdownItem> func = default;
			while (true)
			{
				List<CTeamsNameConf> list2;
				Func<CTeamsNameConf, ValueDropdownItem> func2;
				switch (num)
				{
				case 2:
					list2 = list;
					func2 = (<>c.<>9__8_0 = (CTeamsNameConf x) => new ValueDropdownItem(((cfg.PresetTeam.CTeamsNameConf)(x)).Id.ToString() + " " + ((cfg.PresetTeam.CTeamsNameConf)(x)).DisplayName(), ((cfg.PresetTeam.CTeamsNameConf)(x)).Id));
					goto IL_0057;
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
				case 1:
					{
						return ((IEnumerable<cfg.PresetTeam.CTeamsNameConf>)(list)).Select((Func<cfg.PresetTeam.CTeamsNameConf, ValueDropdownItem>)(func));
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

		public CTeamsNameConf GetOrDefault(cfg.TeamName.TeamID key)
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

		public CTeamsNameConf Get(cfg.TeamName.TeamID key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CTeamsNameConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CTeamsNameConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CTeamsNameConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CTeamsNameConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
