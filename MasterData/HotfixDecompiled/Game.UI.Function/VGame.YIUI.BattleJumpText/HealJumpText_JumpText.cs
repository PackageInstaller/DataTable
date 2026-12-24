namespace VGame.YIUI.BattleJumpText
{
	[Event(SceneType.Current)]
	public class HealJumpText_JumpText : AEvent<Evt_HealJumpText>
	{
		protected override void Run(Scene scene, Evt_HealJumpText args)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((args));
		}
	}
}
