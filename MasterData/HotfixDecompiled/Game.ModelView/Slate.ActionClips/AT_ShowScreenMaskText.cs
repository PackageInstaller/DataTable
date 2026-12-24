namespace Slate.ActionClips
{
	[Name("设置过场对话文本")]
	public class AT_ShowScreenMaskText : ActionClip
	{
		public string chinese;

		public string english;

		public float duration;

		public override float length => duration;

		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
		}
	}
}
