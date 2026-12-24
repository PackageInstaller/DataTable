namespace VGame.Function.Coach
{
	public static class CoachUtil
	{
		public const int FormalSlotMax = 4;

		public static bool IsFormalSlotLocked(int unlockedSlotCount, int showPosition)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((showPosition < 4) ? 1 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((unlockedSlotCount <= 0) ? 0 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				case 4:
					return showPosition + (1) > unlockedSlotCount;
				}
			}
		}

		public static bool IsSlotSelectableForCoach(int unlockedSlotCount, int showPosition)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (CoachUtil.IsFormalSlotLocked((unlockedSlotCount), (showPosition)) ? 1 : 0) == 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((showPosition >= 4) ? 0 : 2);
			}
		}

		public static int GetMaxCoachLevel()
		{
			List<cfg.Coach.CCoachLevel> list = default;
			cfg.Coach.CCoachLevel cCoachLevel = default;
						goto __obf_state_228_default;
			__obf_state_228_3:
				{
					List<cfg.Coach.CCoachLevel> list2 = list;
					cCoachLevel = list2[list2.Count - (1)];
					if (cCoachLevel != null)
					{
						goto __obf_state_228_0;
					}
					return -1;
				}
			__obf_state_228_1:
				if (list.Count != 0)
				{
					goto __obf_state_228_3;
				}
				goto IL_006c;
			__obf_state_228_default:
				list = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).DataList;
				if (list != null)
				{
					goto __obf_state_228_1;
				}
				goto IL_006c;
			__obf_state_228_0:
				{
					return ((cfg.Coach.CCoachLevel)(cCoachLevel)).Level;
				}
			IL_006c:
				return -1;


		}

		public static bool IsChallengeLevel(global::cfg.Coach.CCoachLevel cfg)
		{
			return ((cfg == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((cfg.Coach.CCoachLevel)(cfg)).BattleID > 0, 
			};
		}

		public static int GetDisplayCoachLevel(int coachLevel)
		{
			int num = 1;
			List<cfg.Coach.CCoachLevel> list = default;
			cfg.Coach.CCoachLevel current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (list.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_001c;
				default:
					list = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).DataList;
					if (list != null)
					{
						num = 2;
						break;
					}
					goto IL_001c;
				case 0:
					{
						int result = coachLevel;
						int num2 = -2147483648;
						List<cfg.Coach.CCoachLevel>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										num2 = ((cfg.Coach.CCoachLevel)(current)).Level;
										result = ((cfg.Coach.CCoachLevel)(current)).Level;
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return result;
									case 3:
										if (((cfg.Coach.CCoachLevel)(current)).Level <= coachLevel)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										if (((cfg.Coach.CCoachLevel)(current)).Level > num2)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (CoachUtil.IsChallengeLevel((cfg.Coach.CCoachLevel)(current)))
										{
											num = 3;
											continue;
										}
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
					IL_001c:
					return coachLevel;
				}
			}
		}

		public static cfg.Coach.ECoachGrade GetCoachGrade(int coachLevel)
		{
			int num = 2;
			cfg.Coach.CCoachLevel cCoachLevel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.Coach.ECoachGrade)(0);
				case 0:
					return ((cfg.Coach.CCoachLevel)(cCoachLevel)).Grade;
				}
				cfg.Coach.CCoachLevel cCoachLevel2 = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((coachLevel));
				if (cCoachLevel2 == null)
				{
					cCoachLevel = cCoachLevel2;
					num = 1;
				}
				else
				{
					cCoachLevel = cCoachLevel2;
					num = 0;
				}
			}
		}
	}
}
