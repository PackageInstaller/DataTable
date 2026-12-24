namespace StoryFlowSequencer
{
	public interface IStoryFlowProceduralEyesAssetRouteResolver
	{
		bool TryResolveProfile(GameObject actor, out StoryFlowProceduralEyesAssetProfile profile);
	}
}
