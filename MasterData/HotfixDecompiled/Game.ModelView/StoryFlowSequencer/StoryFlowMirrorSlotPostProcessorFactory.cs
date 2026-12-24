namespace StoryFlowSequencer
{
	public sealed class StoryFlowMirrorSlotPostProcessorFactory : IStoryFlowPoseSlotPostProcessorFactory
	{
		private readonly StoryFlowMirrorPoseCache _cache;

		public StoryFlowMirrorSlotPostProcessorFactory(StoryFlowMirrorPoseCache cache)
		{
			_cache = cache;
		}

		public IStoryFlowPoseSlotPostProcessor CreatePostProcessor()
		{
			return new StoryFlowMirrorSlotPostProcessor(_cache);
		}
	}
}
