namespace VGame.YIUI.BattleJumpText
{
	[Event(SceneType.Current)]
	public class BattlePointJumpTextEvent : AEvent<Evt_BattlePointJumpText>
	{
		protected override void Run(Scene scene, Evt_BattlePointJumpText evt)
		{
			((YIUI_BattleJumpTextComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleJumpTextComponent>())).SendHurtHitJumpText((evt));
		}
	}
}
