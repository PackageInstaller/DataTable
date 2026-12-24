namespace VGame.FunctionView
{
	public class VGameTimeUtil
	{
		public const cfg.Cultivation.EScheduleMomentType DefaultMoment = cfg.Cultivation.EScheduleMomentType.Daytime;

		public static cfg.Cultivation.EScheduleMomentType GetCurrentMoment()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cfg.Cultivation.EScheduleMomentType eScheduleMomentType = VGameTimeUtil.GetCurrentMomentCultivation();
					if (eScheduleMomentType != cfg.Cultivation.EScheduleMomentType.None)
					{
						return eScheduleMomentType;
					}
					break;
				}
				case 0:
					return VGameTimeUtil.GetCurrentMomentRealtime();
				}
				num = 0;
			}
		}

		public static cfg.Cultivation.EActionStage GetCurrentMomentActionStage()
		{
			return CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleMomentType)((int)VGameTimeUtil.GetCurrentMoment()));
		}

		public static cfg.Cultivation.EScheduleMomentType GetCurrentMomentRealtime()
		{
			int num = 0;
			TimeSpan timeSpan = default;
			List<CMomentPeriod> list = default;
			CMomentPeriod current = default;
			while (true)
			{
				switch (num)
				{
				default:
					timeSpan = LocalTimeUtil.GetLocalTimeOfDay();
					list = ((TbMomentPeriod)(((Tables)(CfgManager.tables)).TbMomentPeriod)).DataList;
					if (list != null)
					{
						goto IL_0018;
					}
					break;
				case 1:
				{
					List<CMomentPeriod>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_008c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_006c;
								case 0:
									return ((CMomentPeriod)(current)).Moment;
								}
								current = enumerator.Current;
								if (LocalTimeUtil.IsInPeriod((timeSpan), (string)(((CMomentPeriod)(current)).StartTime), (string)(((CMomentPeriod)(current)).EndTime)))
								{
									num = 0;
									continue;
								}
								goto IL_008c;
								continue;
								end_IL_006c:
								break;
							}
							break;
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
					break;
				}
				}
				break;
				IL_0018:
				num = 1;
			}
			return (cfg.Cultivation.EScheduleMomentType)2;
		}

		public static cfg.Cultivation.EScheduleMomentType GetCurrentMomentCultivation()
		{
			int num = 2;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.Cultivation.EScheduleMomentType)(0);
				case 0:
					return CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)((IStoryDataProvider)(storyDataProvider)).GetScheduleStage()));
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				num = ((storyDataProvider != null) ? 0 : 1);
			}
		}
	}
}
