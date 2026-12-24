namespace Slate
{
	public interface IStoryFlowBlendableTimelineClip : IStoryFlowTimelineClip
	{
		float length { get; }

		float blendIn { get; set; }

		float blendOut { get; set; }

		bool canCrossBlend { get; }

		AnimationCurve blendInCurve { get; }

		AnimationCurve blendOutCurve { get; }
	}
}
