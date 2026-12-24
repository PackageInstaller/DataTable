namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowSceneObjectAnimationClipRef : StoryFlowAnimationClipRef
	{
		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return null;
		}
	}
}
