namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class CultivationSelectTrainingEvent : AEvent<Evt_CultivationSelectTraining>
	{
		protected unsafe override void Run(Scene scene, Evt_CultivationSelectTraining evt)
		{
			CultivationComponent cultivationComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterScheduleChangeInfo item = default;
						goto __obf_state_48_default;
			__obf_state_48_default:
				cultivationComponent = ((Entity)(scene)).CultivationComp();
				cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIP));
				if (cultivationCharacterData != null)
				{
					goto __obf_state_48_1;
				}
				return;
			__obf_state_48_1:
				if (((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).ScheduleTarget((CultivationCharacterData)(cultivationCharacterData), (cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))), (evt.TrainingID), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
				{
					goto __obf_state_48_2;
				}
				return;
			__obf_state_48_2:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					Evt_CultivationCharacterScheduleChanged evt_CultivationCharacterScheduleChanged = default;
					((Evt_CultivationCharacterScheduleChanged*)((nint)(&evt_CultivationCharacterScheduleChanged)))->ChangeInfos = (List<CultivationCharacterScheduleChangeInfo>)(new List<CultivationCharacterScheduleChangeInfo> { item });
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((evt_CultivationCharacterScheduleChanged));
					((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_CultivationSchedule)(new Evt_CultivationSchedule
					{
						StoryCharacterID = cultivationCharacterData.StoryCharacterID,
						CharacterPosition = cultivationCharacterData.Position
					}));
					return;
				}


		}
	}
}
