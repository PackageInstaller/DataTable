namespace StoryFlowSequencer
{
	public readonly struct StoryFlowAnimationGraphBuildContext(PlayableGraph graph, Animator animator, StoryFlowCharacterPerformConfig performConfig)
	{
		public readonly PlayableGraph graph = graph;

		public readonly Animator animator = animator;

		public readonly StoryFlowCharacterPerformConfig performConfig = performConfig;

		public unsafe bool isValid
		{
			get
			{
				PlayableGraph playableGraph = graph;
				return ((PlayableGraph*)((nint)(&playableGraph)))->IsValid();
			}
		}
	}
}
