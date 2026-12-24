namespace StoryFlowSequencer
{
	public interface IStoryFlowProceduralMouthConfigResolver
	{
		bool TryResolveConfig(GameObject actor, in StoryFlowProceduralMouthConfigClaim claim, out StoryFlowProceduralMouthVowelConfig config);
	}
}
