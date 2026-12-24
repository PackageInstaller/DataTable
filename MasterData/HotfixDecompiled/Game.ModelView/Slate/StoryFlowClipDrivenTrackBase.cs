namespace Slate
{
	public abstract class StoryFlowClipDrivenTrackBase : StoryFlowSequencerTrackBase
	{
		protected sealed override bool evaluatesOnTrackEnter => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected sealed override void OnEvaluateTrack(float rootTime, float previousTime)
		{
		}

		protected sealed override void OnReleaseTrackOwner(bool fullRelease)
		{
		}
	}
}
