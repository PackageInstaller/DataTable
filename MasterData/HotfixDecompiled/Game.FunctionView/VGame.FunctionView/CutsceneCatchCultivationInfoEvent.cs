namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class CutsceneCatchCultivationInfoEvent : AEvent<Evt_CutsceneCaptureCultivationInfo>
	{
		protected override void Run(Scene scene, Evt_CutsceneCaptureCultivationInfo args)
		{
			int num = 0;
			IStoryDataProvider storyDataProvider = default;
			cfg.Cultivation.CWeather cWeather = default;
			CutsceneCultivationDataCache data = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int num2 = ((IStoryDataProvider)(storyDataProvider)).GetWeatherID();
					cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((num2));
					num = ((cWeather == null) ? 2 : 4);
					continue;
				}
				case 2:
					data.WeatherType = (cfg.Cultivation.EWeatherType)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0024;
				case 4:
					data.WeatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
					goto IL_0024;
				case 3:
					{
						cfg.Cultivation.EScheduleStageType eScheduleStageType = ((IStoryDataProvider)(storyDataProvider)).GetScheduleStage();
						data.ScheduleMomentType = CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
						return;
					}
					IL_0024:
					num = 3;
					continue;
				}
				data = args.Data;
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
