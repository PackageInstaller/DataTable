namespace StoryFlowSequencer
{
	public static class StoryFlowProceduralEyesBsAccessorProvider
	{
		public static IStoryFlowProceduralEyesBsAccessor AccessorOverwrite { get; set; }

		public static IStoryFlowProceduralEyesBsAccessor Accessor => StoryFlowProceduralEyesBsAccessorProvider.AccessorOverwrite;
	}
}
