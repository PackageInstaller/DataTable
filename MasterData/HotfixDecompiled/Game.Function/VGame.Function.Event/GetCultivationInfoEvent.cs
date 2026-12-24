namespace VGame.Function.Event
{
	[Event(SceneType.Client)]
	public class GetCultivationInfoEvent : AEvent<Evt_GetCultivationInfo>
	{
		protected override void Run(Scene scene, Evt_GetCultivationInfo args)
		{
			int num = 0;
			cfg.Cultivation.CWeather cWeather = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					args.WeatherType = (cfg.Cultivation.EWeatherType)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0049;
				case 1:
					args.WeatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
					goto IL_0049;
				case 3:
				{
					int num2 = ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
					cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((num2));
					num = ((cWeather != null) ? 1 : 4);
					continue;
				}
				case 2:
					{
						cfg.Cultivation.EScheduleStageType eScheduleStageType = ((IStoryDataProvider)(storyDataProvider)).GetScheduleStage();
						args.ScheduleMomentType = CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
						return;
					}
					IL_0049:
					num = 2;
					continue;
				}
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
