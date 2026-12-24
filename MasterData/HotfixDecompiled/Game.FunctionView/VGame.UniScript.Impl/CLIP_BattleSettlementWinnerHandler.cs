namespace VGame.UniScript.Impl
{
	public class CLIP_BattleSettlementWinnerHandler : AActionClipHandler<CLIP_BattleSettlementWinner>
	{
		public override void OnEnter(CLIP_BattleSettlementWinner clip)
		{
			int num = 6;
			Scene scene2 = default;
			Scene scene3 = default;
			int num3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			int num2 = default;
			CCharacter cCharacter = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 9:
				{
					Scene scene = ((Entity)(scene2)).ClientScene();
					if (scene == null)
					{
						scene3 = scene;
						num = 5;
					}
					else
					{
						scene3 = scene;
						num = 8;
					}
					break;
				}
				default:
					num3 = BattleViewActor.ParentIdOf((IActor)(((Game.Base.UniScript.TL.ActionClip)(clip)).actor));
					if (num3 != 0)
					{
						num = 3;
						break;
					}
					return;
				case 8:
					obj = ((Entity)(scene3)).GetComponent<EventDispatcherComponent>();
					goto IL_0151;
				case 1:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					num2 = CLIP_BattleSettlementWinnerHandler.ConfigIdOf((num3));
					if (num2 == 0)
					{
						return;
					}
					num = 0;
					break;
				case 7:
					obj = null;
					goto IL_0151;
				case 4:
				{
					Scene scene4 = BattleViewActor.Scene;
					if (scene4 == null)
					{
						scene2 = scene4;
						num = 7;
					}
					else
					{
						scene2 = scene4;
						num = 9;
					}
					break;
				}
				case 0:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((num2)) as CCharacter;
					if (cCharacter == null)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					obj = null;
					goto IL_0151;
				case 2:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new Evt_UI_OpenBattleSettlementWinner
						{
							IPCharacterEnum = ((CCharacter)(cCharacter)).IpId
						}));
						return;
					}
					IL_0151:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static int ConfigIdOf(int logicId)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			UnitView unitView = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num2 = num3;
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 5 : 1);
					break;
				case 5:
					return 0;
				case 0:
				{
					Scene scene = BattleViewActor.Scene;
					TraceRt.ViewEnter((62789618));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 7;
						break;
					}
					num4 = -1;
					goto IL_011d;
				}
				case 7:
					num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitIndexOf((logicId));
					goto IL_011d;
				default:
					unitView = UnitViewRegistry.ViewOf((logicId));
					if (unitView != null)
					{
						num = 3;
						break;
					}
					goto IL_0112;
				case 3:
					if (((UnitView)(unitView)).ConfigId != 0)
					{
						num = 6;
						break;
					}
					goto IL_0112;
				case 6:
					return ((UnitView)(unitView)).ConfigId;
				case 1:
					{
						return result = ref ((BattleWorldSnapshot)(battleWorldSnapshot)).UnitAt((num2)).ConfigId;
					}
					IL_011d:
					num3 = num4;
					num = 4;
					break;
					IL_0112:
					num = 0;
					break;
				}
			}
		}

		public override void OnExit(CLIP_BattleSettlementWinner clip)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("BattleSettlementWinnerPanel"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).Coroutine();
		}

		public override void OnRootDestroyed(CLIP_BattleSettlementWinner clip)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("BattleSettlementWinnerPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}
	}
}
