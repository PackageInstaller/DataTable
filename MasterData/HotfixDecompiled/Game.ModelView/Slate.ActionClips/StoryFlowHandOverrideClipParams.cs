namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowHandOverrideClipParams
	{
		[Tooltip("手部覆写动画；配表 ID 模式从 Body 动画配表下拉选择")]
		public StoryFlowBodyAnimationClipRef animationClipRef = new StoryFlowBodyAnimationClipRef();
	}
}
