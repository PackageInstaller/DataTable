namespace Slate.ActionClips
{
	[Name("UI/显示养成系统气泡")]
	public class CultivationShowBubbleClip : ActorActionClip
	{
		public override bool isValid => (byte)(1) != 0;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}
	}
}
