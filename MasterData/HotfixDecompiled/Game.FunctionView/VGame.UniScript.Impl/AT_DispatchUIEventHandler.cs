namespace VGame.UniScript.Impl
{
	public class AT_DispatchUIEventHandler : ASimpleTaskHandler<AT_DispatchUIEvent>
	{
		protected override void OnExecute(AT_DispatchUIEvent task)
		{
			int num = 2;
			Scene scene3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					Scene scene4 = BattleViewActor.Scene;
					if (scene4 == null)
					{
						scene3 = scene4;
						num = 0;
					}
					else
					{
						scene3 = scene4;
						num = 4;
					}
					break;
				}
				case 1:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 4:
				{
					Scene scene2 = ((Entity)(scene3)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 3;
					}
					else
					{
						scene = scene2;
						num = 6;
					}
					break;
				}
				case 3:
					obj = null;
					goto IL_00aa;
				case 0:
					obj = null;
					goto IL_00aa;
				case 6:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_00aa;
				case 5:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_UIEvent
						{
							eventName = task.eventName
						}));
						return;
					}
					IL_00aa:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}
	}
}
