namespace StoryFlowSequencer
{
	public static class StoryFlowProceduralMouthConfigResolverProvider
	{
		public static IStoryFlowProceduralMouthConfigResolver ResolverOverwrite { get; set; }

		public static IStoryFlowProceduralMouthConfigResolver Resolver => StoryFlowProceduralMouthConfigResolverProvider.ResolverOverwrite;
	}
}
