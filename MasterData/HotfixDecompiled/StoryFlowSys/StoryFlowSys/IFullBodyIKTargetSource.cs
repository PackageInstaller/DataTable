namespace StoryFlowSys
{
	public interface IFullBodyIKTargetSource
	{
		bool TryGetChainTarget(RigIKChain chain, out FullBodyIKChainTarget target);
	}
}
