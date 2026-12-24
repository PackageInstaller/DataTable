namespace StoryFlowSequencer
{
	public interface IStoryFlowSourceRangeTimelineClip
	{
		float sourceStartTime { get; set; }

		float sourceEndTime { get; set; }

		UnityEngine.Object storyFlowSourceAsset { get; }

		float storyFlowSourceAssetLength { get; }

		bool hasStoryFlowSourceAsset { get; }
	}
}
