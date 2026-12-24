namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowRootMotionAssetRef : StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>
	{
		protected override string ResolveConfigAssetKey(GameObject modelActor, int configId)
		{
			return null;
		}
	}
}
