namespace Slate.ActionClips
{
	public interface IStoryFlowPolymorphicActorActionClip<TParams> where TParams : class, new()
	{
		StoryFlowActorPolymorphicConfig<TParams> polymorphicConfig { get; set; }

		Transform transform { get; }
	}
}
