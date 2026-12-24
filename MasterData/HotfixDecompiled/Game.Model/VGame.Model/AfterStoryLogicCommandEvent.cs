namespace VGame.Model
{
	[Event(SceneType.Client)]
	public class AfterStoryLogicCommandEvent : AEvent<Evt_AfterStoryLogicCommand>
	{
		protected override void Run(Scene scene, Evt_AfterStoryLogicCommand evt)
		{
			cfg.story.CAfterStoryCommandOpenCultivationSchedule cAfterStoryCommandOpenCultivationSchedule = default;
						goto __obf_state_1208_default;
			__obf_state_1208_0:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Evt_UI_CultivationSelectEditingCharacter evt_UI_CultivationSelectEditingCharacter = new Evt_UI_CultivationSelectEditingCharacter
					{
						CharacterPosition = ((cfg.story.CAfterStoryCommandOpenCultivationSchedule)(cAfterStoryCommandOpenCultivationSchedule)).PositionID - (1),
						ValidateInteractState = ((byte)(1) != 0)
					};
					TraceRt.ViewEnter((502430233));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_CultivationSelectEditingCharacter));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_1208_default:
				cAfterStoryCommandOpenCultivationSchedule = evt.Command as cfg.story.CAfterStoryCommandOpenCultivationSchedule;
				if (cAfterStoryCommandOpenCultivationSchedule != null)
				{
					goto __obf_state_1208_0;
				}
				return;


		}
	}
}
