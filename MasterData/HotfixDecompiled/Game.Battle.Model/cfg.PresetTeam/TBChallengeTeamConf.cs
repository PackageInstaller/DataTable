namespace cfg.PresetTeam
{
	public class TBChallengeTeamConf : TableBase<CChallengeTeamConf>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CChallengeTeamConf, ValueDropdownItem> <>9__8_0;

			internal ValueDropdownItem <RefTbDropDown>b__8_0(CChallengeTeamConf x)
			{
				return new ValueDropdownItem(((cfg.PresetTeam.CPresetTeamConf)(x)).Id + " " + ((cfg.PresetTeam.CChallengeTeamConf)(x)).DisplayName(), ((cfg.PresetTeam.CPresetTeamConf)(x)).Id);
			}
		}

		private readonly Dictionary<int, CChallengeTeamConf> _dataMap;

		private readonly List<CChallengeTeamConf> _dataList;

		public override string NameSpace => "PresetTeam";

		public Dictionary<int, CChallengeTeamConf> DataMap => _dataMap;

		public List<CChallengeTeamConf> DataList => _dataList;

		public CChallengeTeamConf this[int key] => _dataMap[key];

		public TBChallengeTeamConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					CChallengeTeamConf cChallengeTeamConf = cfg.PresetTeam.CChallengeTeamConf.DeserializeCChallengeTeamConf((ByteBuf)(_buf));
					_dataList.Add(cChallengeTeamConf);
					_dataMap.Add(((cfg.PresetTeam.CPresetTeamConf)(cChallengeTeamConf)).Id, cChallengeTeamConf);
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					_dataMap = new Dictionary<int, CChallengeTeamConf>();
					_dataList = new List<CChallengeTeamConf>();
					num2 = ((ByteBuf)(_buf)).ReadSize();
					break;
				case 0:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		public void ReloadData(ByteBuf _buf)
		{
			int num3 = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			int num2 = default;
						goto __obf_state_1583_default;
			__obf_state_1583_2:
				num3 = ((ByteBuf)(_buf)).ReaderIndex;
				cChallengeTeamConf = cfg.PresetTeam.CChallengeTeamConf.DeserializeCChallengeTeamConf((ByteBuf)(_buf));
				if (!((TableBase<cfg.PresetTeam.CChallengeTeamConf>)(this)).AddItem((cfg.PresetTeam.CChallengeTeamConf)(cChallengeTeamConf)))
				{
					goto __obf_state_1583_0;
				}
				goto IL_0050;
			__obf_state_1583_4:
				if (num2 <= 0)
				{
					return;
				}
				goto __obf_state_1583_2;
			__obf_state_1583_1:
				num2 = ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0073;
			__obf_state_1583_0:
				((ByteBuf)(_buf)).ReaderIndex = (num3);
				((cfg.PresetTeam.CChallengeTeamConf)(_dataMap[((cfg.PresetTeam.CPresetTeamConf)(cChallengeTeamConf)).Id])).ReDeserialize((ByteBuf)(_buf));
				goto IL_0050;
			__obf_state_1583_default:
				{
					num2 = ((ByteBuf)(_buf)).ReadSize();
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_1583_4;
			IL_0050:
				goto __obf_state_1583_1;


		}

		public override bool AddItem(CChallengeTeamConf item)
		{
			int num = ((item != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (_dataMap.TryAdd(((cfg.PresetTeam.CPresetTeamConf)(item)).Id, item) ? 3 : 1);
					break;
				case 3:
					_dataList.Add(item);
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public override bool RemoveItem(CChallengeTeamConf item)
		{
			int num = ((item != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!_dataList.Remove(item)) ? 3 : 0);
					break;
				case 0:
					_dataMap.Remove(((cfg.PresetTeam.CPresetTeamConf)(item)).Id);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public override IEnumerable RefTbDropDown()
		{
			int num = 1;
			Func<CChallengeTeamConf, ValueDropdownItem> func = default;
			List<CChallengeTeamConf> list = default;
			while (true)
			{
				List<CChallengeTeamConf> list2;
				Func<CChallengeTeamConf, ValueDropdownItem> func2;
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
					func2 = (<>c.<>9__8_0 = (CChallengeTeamConf x) => new ValueDropdownItem(((cfg.PresetTeam.CPresetTeamConf)(x)).Id + " " + ((cfg.PresetTeam.CChallengeTeamConf)(x)).DisplayName(), ((cfg.PresetTeam.CPresetTeamConf)(x)).Id));
					goto IL_0057;
				case 2:
					{
						return ((IEnumerable<cfg.PresetTeam.CChallengeTeamConf>)(list)).Select((Func<cfg.PresetTeam.CChallengeTeamConf, ValueDropdownItem>)(func));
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

		public CChallengeTeamConf GetOrDefault(int key)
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

		public CChallengeTeamConf Get(int key)
		{
			return _dataMap[key];
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CChallengeTeamConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
				List<CChallengeTeamConf>.Enumerator enumerator = _dataList.GetEnumerator();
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
