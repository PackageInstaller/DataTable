namespace cfg.PresetTeam
{
	public class TBPlayerTeamConf : TableBase<CPlayerTeamConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CPlayerTeamConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CPlayerTeamConf x)
			{
				return new ValueDropdownItem(((cfg.PresetTeam.CPresetTeamConf)(x)).Id + " " + ((cfg.PresetTeam.CPlayerTeamConf)(x)).DisplayName(), ((cfg.PresetTeam.CPresetTeamConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CPlayerTeamConf> _dataMap;

		private readonly List<CPlayerTeamConf> _dataList;

		public override string NameSpace => "PresetTeam";

		public Dictionary<int, CPlayerTeamConf> DataMap => _dataMap;

		public List<CPlayerTeamConf> DataList => _dataList;

		public CPlayerTeamConf this[int key] => _dataMap[key];

		public TBPlayerTeamConf(ByteBuf _buf)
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
				case 2:
				{
					CPlayerTeamConf cPlayerTeamConf = cfg.PresetTeam.CPlayerTeamConf.DeserializeCPlayerTeamConf((ByteBuf)(_buf));
					_dataList.Add(cPlayerTeamConf);
					_dataMap.Add(((cfg.PresetTeam.CPresetTeamConf)(cPlayerTeamConf)).Id, cPlayerTeamConf);
					num2 -= 1;
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CPlayerTeamConf>();
					_dataList = new List<CPlayerTeamConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				}
				num = 1;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CPlayerTeamConf cPlayerTeamConf = default;
			int num2 = default;
						goto __obf_state_1584_default;
			__obf_state_1584_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cPlayerTeamConf = cfg.PresetTeam.CPlayerTeamConf.DeserializeCPlayerTeamConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.PresetTeam.CPlayerTeamConf>)(this)).AddItem((cfg.PresetTeam.CPlayerTeamConf)(cPlayerTeamConf)))
				{
					goto __obf_state_1584_0;
				}
				goto IL_0098;
			__obf_state_1584_1:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00a3;
			__obf_state_1584_default:
				num2 = ((ByteBuf)(_buf)).ReadSize();
				goto IL_00a3;
			__obf_state_1584_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.PresetTeam.CPlayerTeamConf)(_dataMap[((cfg.PresetTeam.CPresetTeamConf)(cPlayerTeamConf)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0098;
			__obf_state_1584_4:
				{
					if (num2 > 0)
					{
						goto __obf_state_1584_2;
					}
					return;
				}
			IL_0098:
				goto __obf_state_1584_1;
			IL_00a3:
				goto __obf_state_1584_4;


		}

		public override bool AddItem(CPlayerTeamConf item)
		{
			int num = ((item == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
					_dataList.Add(item);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((!_dataMap.TryAdd(((cfg.PresetTeam.CPresetTeamConf)(item)).Id, item)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				}
			}
		}

		public override bool RemoveItem(CPlayerTeamConf item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					_dataMap.Remove(((cfg.PresetTeam.CPresetTeamConf)(item)).Id);
					return (byte)(1) != 0;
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
			int num = 1;
			Func<CPlayerTeamConf, ValueDropdownItem> func = default;
			List<CPlayerTeamConf> list = default;
			while (true)
			{
				List<CPlayerTeamConf> list2;
				Func<CPlayerTeamConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CPlayerTeamConf x) => new ValueDropdownItem(((cfg.PresetTeam.CPresetTeamConf)(x)).Id + " " + ((cfg.PresetTeam.CPlayerTeamConf)(x)).DisplayName(), ((cfg.PresetTeam.CPresetTeamConf)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.PresetTeam.CPlayerTeamConf>)(list)).Select((Func<cfg.PresetTeam.CPlayerTeamConf, ValueDropdownItem>)(func));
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

		public CPlayerTeamConf GetOrDefault(int key)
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

		public CPlayerTeamConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPlayerTeamConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CPresetTeamConf)(enumerator.Current)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CPlayerTeamConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
						((cfg.PresetTeam.CPresetTeamConf)(enumerator.Current)).TranslateText((Func<string, string, string>)(translator));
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
