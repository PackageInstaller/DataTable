namespace Slate.ActionClips
{
	public static class StoryFlowPolymorphicActorActionClipExtensions
	{
		public static TParams GetCfg<TParams>(this IStoryFlowPolymorphicActorActionClip<TParams> clip) where TParams : class, new()
		{
			if (clip == null)
			{
				return new TParams();
			}
			if (clip.polymorphicConfig == null)
			{
				clip.polymorphicConfig = new StoryFlowActorPolymorphicConfig<TParams>();
			}
			return clip.polymorphicConfig.Resolve(clip.transform);
		}
	}
}
