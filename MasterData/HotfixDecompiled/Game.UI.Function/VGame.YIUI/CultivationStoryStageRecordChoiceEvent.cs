namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationStoryStageRecordChoiceEvent : AEvent<Evt_CultivationStoryStageRecord>
	{
		protected override void Run(Scene scene, Evt_CultivationStoryStageRecord evt)
		{
			CultivationCommonStoryStage cultivationCommonStoryStage = default;
			CultivationComponent cultivationComponent = default;
						goto __obf_state_123_default;
			__obf_state_123_1:
				cultivationCommonStoryStage = ((CultivationComponent)(cultivationComponent)).GetCurrentScheduleStage() as CultivationCommonStoryStage;
				if (cultivationCommonStoryStage != null)
				{
					goto __obf_state_123_0;
				}
				return;
			__obf_state_123_default:
				cultivationComponent = ((Entity)(scene)).CultivationComp();
				if (((CultivationComponent)(cultivationComponent)).GetScheduleStage() == evt.CurrentStage)
				{
					goto __obf_state_123_1;
				}
				return;
			__obf_state_123_0:
				((CultivationCommonStoryStage)(cultivationCommonStoryStage)).RecordStory((ICultivationLogicStoryData)(evt.LogicData), (CultivationUnitStoryData)(evt.UnitData));
				return;


		}
	}
}
