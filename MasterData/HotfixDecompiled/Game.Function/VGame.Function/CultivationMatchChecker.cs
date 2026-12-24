namespace VGame.Function
{
	[CultivationTeamCheckerBinding(ECultivationTeamPropertyType.Match)]
	public class CultivationMatchChecker : CultivationTeamPropertyChecker<CultivationMatchChangeInfo, Evt_CultivationMatchChanged>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>> <>9__0_0;

			public static Func<ZoneCultivateCompetitionInfo, int> <>9__0_1;

			internal List<CultivationMatchConditionData> <CheckAndApply>b__0_0(ZoneCultivateCompetitionInfo x)
			{
				return ServerDataConverter.ToList((IEnumerable<ZoneCultivateCompetitionTaskInfo>)(((ZoneCultivateCompetitionInfo)(x)).TaskList), (Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>)(new Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>(CultivationArchiveComponentSystem.GetMatchConditionDataFromServer)));
			}

			internal int <CheckAndApply>b__0_1(ZoneCultivateCompetitionInfo x)
			{
				return ((ZoneCultivateCompetitionInfo)(x)).ScheduleId;
			}
		}

		public override void CheckAndApply(ZoneCultivatInfoMsg nextTeamInfo, int notifyCmdID)
		{
			int num = 0;
			ZoneCultivateNotifyCompetitionInfo zoneCultivateNotifyCompetitionInfo = default;
			Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>> func6 = default;
			RepeatedField<ZoneCultivateCompetitionInfo> repeatedField4 = default;
			CultivationArchiveComponent cultivationArchiveComponent5 = default;
			Func<ZoneCultivateCompetitionInfo, int> func2 = default;
			Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>> func = default;
			RepeatedField<ZoneCultivateCompetitionInfo> repeatedField = default;
			CultivationArchiveComponent cultivationArchiveComponent2 = default;
			while (true)
			{
				CultivationArchiveComponent cultivationArchiveComponent4;
				RepeatedField<ZoneCultivateCompetitionInfo> repeatedField3;
				Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>> func5;
				CultivationArchiveComponent cultivationArchiveComponent3;
				RepeatedField<ZoneCultivateCompetitionInfo> repeatedField2;
				Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>> func3;
				Func<ZoneCultivateCompetitionInfo, int> func4;
				switch (num)
				{
				default:
					zoneCultivateNotifyCompetitionInfo = ((ZoneCultivatInfoMsg)(nextTeamInfo)).CompetitionInfo;
					if (zoneCultivateNotifyCompetitionInfo == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					cultivationArchiveComponent4 = ((CultivationCheckerComponent)(((CultivationTeamPropertyChecker<CultivationMatchChangeInfo, Evt_CultivationMatchChanged>)(this)).Owner)).ArchiveComp();
					repeatedField3 = ((ZoneCultivateNotifyCompetitionInfo)(zoneCultivateNotifyCompetitionInfo)).ScheduleCompetitionList;
					func5 = <>c.<>9__0_0;
					if (func5 == null)
					{
						func6 = func5;
						repeatedField4 = repeatedField3;
						cultivationArchiveComponent5 = cultivationArchiveComponent4;
						num = 3;
						break;
					}
					goto IL_00d3;
				case 2:
					cultivationArchiveComponent3 = cultivationArchiveComponent5;
					repeatedField2 = repeatedField4;
					func3 = func6;
					func4 = <>c.<>9__0_1;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						cultivationArchiveComponent2 = cultivationArchiveComponent3;
						num = 5;
						break;
					}
					goto IL_00f7;
				case 3:
					cultivationArchiveComponent4 = cultivationArchiveComponent5;
					repeatedField3 = repeatedField4;
					func5 = (<>c.<>9__0_0 = (ZoneCultivateCompetitionInfo x) => ServerDataConverter.ToList((IEnumerable<ZoneCultivateCompetitionTaskInfo>)(((ZoneCultivateCompetitionInfo)(x)).TaskList), (Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>)(new Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>(CultivationArchiveComponentSystem.GetMatchConditionDataFromServer))));
					goto IL_00d3;
				case 5:
					cultivationArchiveComponent3 = cultivationArchiveComponent2;
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__0_1 = (ZoneCultivateCompetitionInfo x) => ((ZoneCultivateCompetitionInfo)(x)).ScheduleId);
					goto IL_00f7;
				case 1:
					{
						CultivationArchiveComponent cultivationArchiveComponent = cultivationArchiveComponent2;
						Dictionary<int, List<CultivationMatchConditionData>> dictionary = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateCompetitionInfo>)(repeatedField), (Func<ZoneCultivateCompetitionInfo, List<CultivationMatchConditionData>>)(func), (Func<ZoneCultivateCompetitionInfo, int>)(func2));
						((CultivationTeamPropertyChecker<CultivationMatchChangeInfo, Evt_CultivationMatchChanged>)(this)).Changed = (((byte)(1))) != 0;
						ChangeInfo = new CultivationMatchChangeInfo
						{
							NextMatchConditions = dictionary
						};
						((CultivationArchiveComponent)(cultivationArchiveComponent)).SetMatchData((Dictionary<int, List<CultivationMatchConditionData>>)(dictionary));
						return;
					}
					IL_00d3:
					func6 = func5;
					repeatedField4 = repeatedField3;
					cultivationArchiveComponent5 = cultivationArchiveComponent4;
					num = 2;
					break;
					IL_00f7:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					cultivationArchiveComponent2 = cultivationArchiveComponent3;
					num = 1;
					break;
				}
			}
		}
	}
}
