namespace Slate
{
	[Name("Action Track")]
	[Description("Action Tracks are generic purpose tracks. Once an Action Clip has been placed, the Action Track will lock to accept only clips of the same category.")]
	[Icon(typeof(CircleCollider2D))]
	public abstract class ActionTrack : CutsceneTrack
	{
	}
}
