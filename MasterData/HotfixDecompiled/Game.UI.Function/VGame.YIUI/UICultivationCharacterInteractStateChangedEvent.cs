namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class UICultivationCharacterInteractStateChangedEvent : AEvent<Evt_UI_CultivationCharacterInteractStateChanged>
	{
		protected override void Run(Scene scene, Evt_UI_CultivationCharacterInteractStateChanged evt)
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj2 = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					cultivationScheduleComponent = (CultivationScheduleComponent)obj2;
					if (cultivationScheduleComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					obj = null;
					goto IL_006e;
				case 1:
					obj = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					goto IL_006e;
				case 2:
					{
						((CultivationScheduleComponent)(cultivationScheduleComponent)).SetCharacterInteractState((evt));
						return;
					}
					IL_006e:
					obj2 = obj;
					num = 4;
					continue;
				}
				CultivationComponent cultivationComponent2 = ((Entity)(scene)).CultivationComp();
				if (cultivationComponent2 == null)
				{
					cultivationComponent = cultivationComponent2;
					num = 3;
				}
				else
				{
					cultivationComponent = cultivationComponent2;
					num = 1;
				}
			}
		}
	}
}
