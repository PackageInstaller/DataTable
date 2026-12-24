namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationStoryStageFinishedEvent : AEvent<Evt_CultivationStoryStageFinished>
	{
		protected override void Run(Scene scene, Evt_CultivationStoryStageFinished evt)
		{
			CultivationComponent cultivationComponent = default;
			CultivationCommonStoryStage cultivationCommonStoryStage = default;
						goto __obf_state_122_default;
			__obf_state_122_default:
				cultivationComponent = ((Entity)(scene)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).GetScheduleStage() != evt.CurrentStage)
				{
					return;
				}
				goto __obf_state_122_0;
			__obf_state_122_0:
				cultivationCommonStoryStage = ((CultivationComponent)(cultivationComponent)).GetCurrentScheduleStage() as CultivationCommonStoryStage;
				if (cultivationCommonStoryStage != null)
				{
					goto __obf_state_122_1;
				}
				return;
			__obf_state_122_1:
				((CultivationCommonStoryStage)(cultivationCommonStoryStage)).StoryFinished();
				return;


		}
	}
}
