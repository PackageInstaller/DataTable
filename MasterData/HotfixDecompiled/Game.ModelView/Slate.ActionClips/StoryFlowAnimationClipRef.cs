namespace Slate.ActionClips
{
	[Serializable]
	public abstract class StoryFlowAnimationClipRef : StoryFlowConfigurableAssetRef<AnimationClip>
	{
		protected override string ConfigIdFieldLabel => "动画配表ID";
	}
}
