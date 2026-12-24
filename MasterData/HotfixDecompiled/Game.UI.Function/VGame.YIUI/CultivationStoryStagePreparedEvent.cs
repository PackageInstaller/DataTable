namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationStoryStagePreparedEvent : AEvent<Evt_CultivationStoryStagePrepared>
	{
		protected override void Run(Scene scene, Evt_CultivationStoryStagePrepared evt)
		{
			CultivationComponent cultivationComponent = default;
			CultivationCommonStoryStage cultivationCommonStoryStage = default;
						goto __obf_state_121_default;
			__obf_state_121_default:
				cultivationComponent = ((Entity)(scene)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).GetScheduleStage() != evt.CurrentStage)
				{
					return;
				}
				goto __obf_state_121_0;
			__obf_state_121_0:
				cultivationCommonStoryStage = ((CultivationComponent)(cultivationComponent)).GetCurrentScheduleStage() as CultivationCommonStoryStage;
				if (cultivationCommonStoryStage != null)
				{
					goto __obf_state_121_2;
				}
				return;
			__obf_state_121_2:
				((CultivationCommonStoryStage)(cultivationCommonStoryStage)).StoryPrepared();
				return;


		}
	}
}
