namespace Slate.ActionClips
{
	[Name("播放UI动画事件")]
	[Category("UI")]
	[Description("发送事件播放UI动画，与程序沟通获得对应的UI面板名称和动画名称")]
	public class UIAnimationTrack : ActorActionClip
	{
		public string TargetPanelName;

		public string AnimationName;

		public override bool isValid => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PlayUIAnimation
			{
				panelName = TargetPanelName,
				animationName = AnimationName
			}));
		}
	}
}
