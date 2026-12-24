namespace StoryFlowSequencer
{
	public static class StoryFlowProceduralEyesAssetRouteResolverProvider
	{
		public static IStoryFlowProceduralEyesAssetRouteResolver ResolverOverwrite { get; set; }

		public static IStoryFlowProceduralEyesAssetRouteResolver Resolver => StoryFlowProceduralEyesAssetRouteResolverProvider.ResolverOverwrite;
	}
}
