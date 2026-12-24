namespace VGame.YIUI.TacticHud
{
	[Event(SceneType.Client)]
	public class SetGlobalTacticChangeStatusEvent : AEvent<Evt_SetGlobalTacticChangeStatus>
	{
		protected override void Run(Scene scene, Evt_SetGlobalTacticChangeStatus evt)
		{
			((YIUI_TacticHudComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>())).SetGlobalTacticChangeStatus((EGlobalTacticChangeStatus)((int)evt.Status), ((evt.Timeout ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
