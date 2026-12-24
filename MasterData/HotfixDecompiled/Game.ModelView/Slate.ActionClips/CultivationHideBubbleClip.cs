namespace Slate.ActionClips
{
	[Name("UI/隐藏养成系统气泡")]
	public class CultivationHideBubbleClip : ActorActionClip
	{
		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}
	}
}
