namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class CultivationSelectRestEvent : AEvent<Evt_CultivationSelectRest>
	{
		protected unsafe override void Run(Scene scene, Evt_CultivationSelectRest evt)
		{
			CultivationComponent cultivationComponent = default;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationCharacterScheduleChangeInfo item = default;
						goto __obf_state_49_default;
			__obf_state_49_2:
				if (((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).ScheduleTarget((CultivationCharacterData)(cultivationCharacterData), (cfg.Cultivation.ECharacterScheduleType)(8), (evt.RestID), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
				{
					goto __obf_state_49_0;
				}
				return;
			__obf_state_49_default:
				cultivationComponent = ((Entity)(scene)).CultivationComp();
				cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)evt.CharacterIP));
				if (cultivationCharacterData != null)
				{
					goto __obf_state_49_2;
				}
				return;
			__obf_state_49_0:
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
