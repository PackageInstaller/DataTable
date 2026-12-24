namespace VGame.Battle.Model
{
	public class CultivationDayDungeonData : ICultivationDungeonData, ISystemAdditionalDungeonData
	{
		public int MatchScheduleID;

		public cfg.Cultivation.EScheduleType MatchScheduleType;

		public int MatchLeftDay;

		public int RetryTimesUsed;

		public int RetryTimesLimit;

		public cfg.DungeonConf.EBattleIntelType EnemyInfoUnlockStatus;

		public List<CultivationScoreMatchDungeonData> ScoreMatches;

		public int MatchRegionTextID
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						cfg.Cultivation.CCultivationSchedule cCultivationSchedule2 = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((MatchScheduleID));
						if (cCultivationSchedule2 == null)
						{
							cCultivationSchedule = cCultivationSchedule2;
							num = 3;
						}
						else
						{
							cCultivationSchedule = cCultivationSchedule2;
							num = 2;
						}
						continue;
					}
					case 3:
						return ExprUtility.Multiply((-1691519837), (0));
					case 2:
						return ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).BattleAreaName;
					}
					break;
				}
				TraceRt.E0((187849866));
				goto IL_0020;
			}
		}

		public int MatchNameTextID
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 3;
				goto IL_0008;
				IL_0008:
				cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return 0;
					case 3:
					{
						cfg.Cultivation.CCultivationSchedule cCultivationSchedule2 = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((MatchScheduleID));
						if (cCultivationSchedule2 == null)
						{
							cCultivationSchedule = cCultivationSchedule2;
							num = 0;
						}
						else
						{
							cCultivationSchedule = cCultivationSchedule2;
							num = 1;
						}
						continue;
					}
					case 1:
						return ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Name;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-687161013), (-1623810717))));
				goto IL_0020;
			}
		}

		public bool IsAllMatchConditionAchieved
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				CultivationDayDungeonData cultivationDayDungeonData = default;
				while (true)
				{
					CultivationDayDungeonData cultivationDayDungeonData2;
					int num3;
					switch (num)
					{
					default:
						cultivationDayDungeonData2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							cultivationDayDungeonData = cultivationDayDungeonData2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						cultivationDayDungeonData2 = cultivationDayDungeonData;
						num3 = TraceRt.WI((num2), (0x14D0EE61 ^ 443806703));
						goto IL_0050;
					case 2:
						{
							cultivationDayDungeonData.<IsAllMatchConditionAchieved>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						cultivationDayDungeonData = cultivationDayDungeonData2;
						num = 2;
						break;
					}
				}
			}
		}

		public Dictionary<int, CultivationCharacterDungeonData> Characters
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
				CultivationDayDungeonData cultivationDayDungeonData = default;
				while (true)
				{
					CultivationDayDungeonData cultivationDayDungeonData2;
					Dictionary<int, CultivationCharacterDungeonData> dictionary2;
					switch (num)
					{
					default:
						cultivationDayDungeonData2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							cultivationDayDungeonData = cultivationDayDungeonData2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 1:
						cultivationDayDungeonData2 = cultivationDayDungeonData;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (319955055));
						goto IL_004b;
					case 2:
						{
							cultivationDayDungeonData.<Characters>k__BackingField = dictionary;
							return;
						}
						IL_004b:
						dictionary = dictionary2;
						cultivationDayDungeonData = cultivationDayDungeonData2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
