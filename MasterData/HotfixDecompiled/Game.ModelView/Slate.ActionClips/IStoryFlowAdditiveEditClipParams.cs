namespace Slate.ActionClips
{
	public interface IStoryFlowAdditiveEditClipParams
	{
		List<StoryFlowAdditiveAnimEditData> AnimEditDataLs { get; }

		float BlendHalfWindow { get; }
	}
}
