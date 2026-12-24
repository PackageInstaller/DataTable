namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationChangeNightScheduleEvent : AEvent<Evt_CultivationNightScheduleSelected>
	{
		protected override void Run(Scene scene, Evt_CultivationNightScheduleSelected evt)
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationScheduleComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp();
					if (cultivationScheduleComponent == null)
					{
						return;
					}
					break;
				case 1:
					((CultivationScheduleComponent)(cultivationScheduleComponent)).SetNightArrangeTarget((evt.ScheduleType), (evt.ScheduleID));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				num = 1;
			}
		}
	}
}
