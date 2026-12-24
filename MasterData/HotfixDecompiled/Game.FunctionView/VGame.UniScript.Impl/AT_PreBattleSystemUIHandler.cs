namespace VGame.UniScript.Impl
{
	public class AT_PreBattleSystemUIHandler : ASimpleTaskHandler<AT_PreBattleSystemUI>
	{
		protected override void OnExecute(AT_PreBattleSystemUI task)
		{
			int num = 10;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			Scene scene3 = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene4 = scene;
					Evt_ShowUIPanel<int, int> evt_ShowUIPanel = new Evt_ShowUIPanel<int, int>
					{
						PanelName = "PreBattleSystemProgressPanel",
						p1 = -1,
						p2 = -1
					};
					TraceRt.ViewEnter((84332190));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene4), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				case 9:
					eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					num = (task.Close ? 13 : 5);
					break;
				case 1:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene5 = scene;
					Evt_ShowUIPanel<int, int> evt_ShowUIPanel2 = new Evt_ShowUIPanel<int, int>
					{
						PanelName = "PreBattleSystemProgressPanel",
						p1 = task.LoadType,
						p2 = task.LoadStatus
					};
					TraceRt.ViewEnter((11895587));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene5), (evt_ShowUIPanel2));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					num = ((!task.Open) ? 11 : 3);
					break;
				case 13:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				case 8:
					obj = null;
					goto IL_02b0;
				case 7:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PreBattleSystemProgressPanelChange
					{
						type = task.ChangeType,
						status = task.ChangeStatus
					}));
					return;
				case 12:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PreBattleSystemProgressPanelLoad
					{
						type = task.LoadType,
						status = task.LoadStatus
					}));
					goto IL_016d;
				case 0:
					obj = ((Entity)(scene3)).ClientScene();
					goto IL_02b0;
				default:
				{
					Scene scene2 = BattleViewActor.Scene;
					if (scene2 == null)
					{
						scene3 = scene2;
						num = 8;
					}
					else
					{
						scene3 = scene2;
						num = 0;
					}
					break;
				}
				case 3:
					num = ((!task.Load) ? 2 : 1);
					break;
				case 6:
					if (task.Change)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					scene = (Scene)obj2;
					if (scene != null)
					{
						num = 9;
						break;
					}
					return;
				case 11:
					{
						if (task.Load)
						{
							num = 12;
							break;
						}
						goto IL_016d;
					}
					IL_02b0:
					obj2 = obj;
					num = 4;
					break;
					IL_016d:
					num = 6;
					break;
				}
			}
		}
	}
}
