namespace VGame.UniScript.Impl
{
	public class AT_TriggerNewbieGuideHandler : ASimpleTaskHandler<AT_TriggerNewbieGuide>
	{
		protected override void OnExecute(AT_TriggerNewbieGuide task)
		{
			int num = 3;
			Scene scene4 = default;
			Scene scene2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
				{
					Scene scene3 = BattleViewActor.Scene;
					if (scene3 == null)
					{
						scene4 = scene3;
						num = 1;
					}
					else
					{
						scene4 = scene3;
						num = 5;
					}
					break;
				}
				case 5:
					obj2 = ((Entity)(scene4)).ClientScene();
					goto IL_0096;
				case 1:
					obj2 = null;
					goto IL_0096;
				default:
					if (task.GuideID > 0)
					{
						num = 2;
						break;
					}
					return;
				case 4:
					scene2 = (Scene)obj;
					if (scene2 == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = scene2;
						Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
						{
							GuideID = task.GuideID
						};
						TraceRt.ViewEnter((444103772));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_NewbieGuide));
						TraceRt.ViewExit();
						return;
					}
					IL_0096:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}
	}
}
