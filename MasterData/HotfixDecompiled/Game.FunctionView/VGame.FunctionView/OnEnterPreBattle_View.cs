namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	[FriendOf(typeof(BattleScriptViewComponent))]
	public class OnEnterPreBattle_View : AEvent<Evt_EnterPreBattle>
	{
		protected override void Run(Scene scene, Evt_EnterPreBattle argv)
		{
			SceneComponent sceneComponent = default;
			BattleScriptViewComponent battleScriptViewComponent2 = default;
			BattleScriptViewComponent battleScriptViewComponent = default;
						goto __obf_state_73_default;
			__obf_state_73_7:
				((ETTask)(BattleScriptComponentViewSystem.EnterPreBattle_View((Scene)(scene), (-1)))).Coroutine();
				goto IL_0031;
			__obf_state_73_4:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("TeamInfoDetailEntrancePanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).Coroutine();
				sceneComponent = ((Entity)(((Entity)(scene)).ClientScene())).GetComponent<SceneComponent>();
				if (sceneComponent != null)
				{
					goto __obf_state_73_5;
				}
				goto IL_00bc;
			__obf_state_73_0:
				((EventDispatcherComponent)(((Entity)(((Entity)(scene)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<EVT_HideLoading>)(battleScriptViewComponent2.onHideLoading), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0031;
			__obf_state_73_1:
				battleScriptViewComponent.onHideLoading = battleScriptViewComponent2.OnLoadinEnd;
				goto IL_011b;
			__obf_state_73_default:
				battleScriptViewComponent2 = ((Entity)(scene)).GetComponent<BattleScriptViewComponent>();
				if (battleScriptViewComponent2 != null)
				{
					goto __obf_state_73_4;
				}
				return;
			__obf_state_73_2:
				battleScriptViewComponent = battleScriptViewComponent2;
				if (battleScriptViewComponent.onHideLoading == null)
				{
					goto __obf_state_73_1;
				}
				goto IL_011b;
			__obf_state_73_5:
				if (((SceneComponent)(sceneComponent)).GetIsLoading())
				{
					goto __obf_state_73_2;
				}
				goto IL_00bc;
			__obf_state_73_3:
				{
					BattleScriptComponentViewSystem.SetBaseFaceLod((Scene)(scene), (0));
					return;
				}
			IL_0031:
				goto __obf_state_73_3;
			IL_00bc:
				goto __obf_state_73_7;
			IL_011b:
				goto __obf_state_73_0;


		}
	}
}
