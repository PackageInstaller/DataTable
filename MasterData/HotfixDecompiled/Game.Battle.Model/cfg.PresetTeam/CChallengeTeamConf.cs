namespace cfg.PresetTeam
{
	[Serializable]
	public sealed class CChallengeTeamConf : CPresetTeamConf
	{
		[fsSerializeAs("TeamNameId")]
		[LubanName("TeamNameId")]
		private int __TeamNameId;

		[fsSerializeAs("GloryTeamID")]
		[LubanName("GloryTeamID")]
		private cfg.TeamName.TeamID __GloryTeamID;

		[fsSerializeAs("tactic")]
		[LubanName("tactic")]
		private List<CSelectTacticConf> __tactic;

		public const int __ID__ = 1209381843;

		public int TeamNameId
		{
			get
			{
				return __TeamNameId;
			}
			set
			{
				__TeamNameId = value;
			}
		}

		public cfg.TeamName.TeamID GloryTeamID
		{
			get
			{
				return __GloryTeamID;
			}
			set
			{
				__GloryTeamID = value;
			}
		}

		public List<CSelectTacticConf> Tactic
		{
			get
			{
				return __tactic;
			}
			set
			{
				__tactic = value;
			}
		}

		public CChallengeTeamConf(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1578_default;
			__obf_state_1578_2:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1578_0;
			__obf_state_1578_default:
				base..ctor(_buf);
				((cfg.PresetTeam.CChallengeTeamConf)(this)).TeamNameId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.PresetTeam.CChallengeTeamConf)(this)).GloryTeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic = (List<cfg.PresetTeam.CSelectTacticConf>)(new List<CSelectTacticConf>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1578_0:
				{
					CSelectTacticConf item = cfg.PresetTeam.CSelectTacticConf.DeserializeCSelectTacticConf((ByteBuf)(_buf));
					((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1578_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CSelectTacticConf item = cfg.PresetTeam.CSelectTacticConf.DeserializeCSelectTacticConf((ByteBuf)(_buf));
					((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic.Add(item);
					num3 += 1;
					break;
				}
				case 2:
					if (num3 < num2)
					{
						num = 0;
						continue;
					}
					return;
				default:
					((cfg.PresetTeam.CChallengeTeamConf)(this)).TeamNameId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.PresetTeam.CChallengeTeamConf)(this)).GloryTeamID = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic = (List<cfg.PresetTeam.CSelectTacticConf>)(new List<CSelectTacticConf>(num2));
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public static CChallengeTeamConf DeserializeCChallengeTeamConf(ByteBuf _buf)
		{
			return new CChallengeTeamConf(_buf);
		}

		public override int GetTypeId()
		{
			return 1209381843;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				((cfg.PresetTeam.CPresetTeamConf)(this)).Resolve((Dictionary<string, object>)(_tables));
				List<CSelectTacticConf>.Enumerator enumerator = ((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic.GetEnumerator();
				try
				{
					CSelectTacticConf cSelectTacticConf = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								CSelectTacticConf current = enumerator.Current;
								if (current == null)
								{
									cSelectTacticConf = current;
									num = 2;
								}
								else
								{
									cSelectTacticConf = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.PresetTeam.CSelectTacticConf)(cSelectTacticConf)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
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

		public override void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				((cfg.PresetTeam.CPresetTeamConf)(this)).TranslateText((Func<string, string, string>)(translator));
				List<CSelectTacticConf>.Enumerator enumerator = ((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic.GetEnumerator();
				try
				{
					CSelectTacticConf cSelectTacticConf = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								CSelectTacticConf current = enumerator.Current;
								if (current == null)
								{
									cSelectTacticConf = current;
									num = 2;
								}
								else
								{
									cSelectTacticConf = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.PresetTeam.CSelectTacticConf)(cSelectTacticConf)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								break;
							}
							break;
						}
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

		public override string ToString()
		{
			string[] array = new string[19];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Name;
			array[4] = ",BoardFile:";
			array[5] = ((cfg.PresetTeam.CPresetTeamConf)(this)).BoardFile;
			array[6] = ",TeamName:";
			array[7] = ((cfg.PresetTeam.CPresetTeamConf)(this)).TeamName;
			array[8] = ",FanNum:";
			array[9] = ((cfg.PresetTeam.CPresetTeamConf)(this)).FanNum.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",WinRate:";
			array[11] = ((cfg.PresetTeam.CPresetTeamConf)(this)).WinRate.ToString();
			array[12] = ",TeamNameId:";
			array[13] = ((cfg.PresetTeam.CChallengeTeamConf)(this)).TeamNameId.ToString();
			array[14] = ",GloryTeamID:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.PresetTeam.CChallengeTeamConf)(this)).GloryTeamID.ToString();
			array[16] = ",Tactic:";
			array[17] = StringUtil.CollectionToString((IEnumerable<cfg.PresetTeam.CSelectTacticConf>)(((cfg.PresetTeam.CChallengeTeamConf)(this)).Tactic));
			array[18] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.PresetTeam.CPresetTeamConf)(this)).Name.ToString();
		}
	}
}
