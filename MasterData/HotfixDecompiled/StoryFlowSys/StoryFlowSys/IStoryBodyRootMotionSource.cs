namespace StoryFlowSys
{
	public interface IStoryBodyRootMotionSource
	{
		float Duration { get; }

		Vector3 StartPosition { get; }

		Quaternion StartRotation { get; }

		bool TrySamplePosition(float time, out Vector3 position);

		bool TrySampleRotation(float time, out Quaternion rotation);
	}
}
