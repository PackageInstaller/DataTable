namespace Slate.ActionClips
{
	[Name("UI/跳过剧情（无确认）")]
	public class AT_SkipWithOutConfirm : ActorActionClip
	{
		private float _length = -950000248;

		public bool _skipSummary;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
			}
		}

		protected override void OnEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				default:
					((Slate.ActionClip)(this)).OnEnter();
					num = ((!_skipSummary) ? 1 : 2);
					break;
				case 1:
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
			}
		}
	}
}
