namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowBreathingAnimationParams
	{
		[Tooltip("可叠加的呼吸循环动画；配表 ID 模式从呼吸动画配表下拉选择")]
		public StoryFlowBreathingAnimationClipRef animationClipRef = new StoryFlowBreathingAnimationClipRef();
	}
}
