namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralEyesAssetRouteResolver : IStoryFlowProceduralEyesAssetRouteResolver
	{
		public bool TryResolveProfile(GameObject actor, out StoryFlowProceduralEyesAssetProfile profile)
		{
			profile = StoryFlowFaceAssetVersionRoute.ResolveProceduralEyesAssetProfile((GameObject)(actor));
			return (UnityEngine.Object)(profile) != (UnityEngine.Object)(null);
		}
	}
}
