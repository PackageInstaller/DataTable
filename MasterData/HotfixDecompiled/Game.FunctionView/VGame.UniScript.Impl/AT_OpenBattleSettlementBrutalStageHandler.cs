namespace VGame.UniScript.Impl
{
	public class AT_OpenBattleSettlementBrutalStageHandler : ASimpleTaskHandler<AT_OpenBattleSettlementBrutalStage>
	{
		protected override void OnExecute(AT_OpenBattleSettlementBrutalStage task)
		{
			int num = 1;
			Evt_OnBattleSettlementBrutal evt_OnBattleSettlementBrutal = default;
			Scene scene = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					((BattleViewWorldComponent)(UnitViewRegistry.Current)).EndingAgainstStage = (evt_OnBattleSettlementBrutal);
					goto IL_00a3;
				case 2:
				{
					Scene scene4 = scene;
					TraceRt.ViewEnter((ExprUtility.Add((51649903), (468823933))));
					obj2 = BattleWorldView.Read((Scene)(scene4));
					TraceRt.ViewExit();
					goto IL_01d0;
				}
				case 5:
				{
					ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene3 = ((Entity)(scene)).ClientScene();
					Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
					{
						PanelName = "BattleAgainstOpeningPanel"
					};
					TraceRt.ViewEnter((ExprUtility.Xor((1638827777), (1674581039))));
					((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene3), (evt_ShowUIPanel));
					TraceRt.ViewExit();
					return;
				}
				case 0:
					evt_OnBattleSettlementBrutal = new Evt_OnBattleSettlementBrutal
					{
						IsOpening = ((((BattleWorldSnapshot)(battleWorldSnapshot)).BattleEnd ? 1 : 0) == 0),
						Stage = task.Stage,
						Duration = task.Duration
					};
					num = ((!evt_OnBattleSettlementBrutal.IsOpening) ? 4 : 3);
					break;
				default:
					scene = BattleViewActor.Scene;
					if (scene != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_01d0;
				case 3:
					((BattleViewWorldComponent)(UnitViewRegistry.Current)).OpeningAgainstStage = (evt_OnBattleSettlementBrutal);
					if (evt_OnBattleSettlementBrutal.Stage == (1))
					{
						num = 5;
						break;
					}
					goto IL_00a3;
				case 7:
					battleWorldSnapshot = (BattleWorldSnapshot)obj;
					if (battleWorldSnapshot == null)
					{
						return;
					}
					num = 0;
					break;
				case 6:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(scene)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((evt_OnBattleSettlementBrutal));
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene2 = scene;
						Evt_OnBattleSettlementBrutal evt_OnBattleSettlementBrutal2 = evt_OnBattleSettlementBrutal;
						TraceRt.ViewEnter((378434229));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene2), (evt_OnBattleSettlementBrutal2));
						TraceRt.ViewExit();
						return;
					}
					IL_00a3:
					num = 6;
					break;
					IL_01d0:
					obj = obj2;
					num = 7;
					break;
				}
			}
		}
	}
}
