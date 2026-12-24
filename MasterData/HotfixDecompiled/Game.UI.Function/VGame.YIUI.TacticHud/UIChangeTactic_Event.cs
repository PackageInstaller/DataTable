namespace VGame.YIUI.TacticHud
{
	[Event(SceneType.Client)]
	public class UIChangeTactic_Event : AEvent<Evt_UIChangeTactic>
	{
		protected override void Run(Scene scene, Evt_UIChangeTactic evt)
		{
			((YIUI_TacticHudComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_TacticHudComponent>())).ChangeTactic();
		}
	}
}
