namespace Slate
{
	[Icon("PlayIcon")]
	public abstract class StoryFlowSequencerPlaybackConfigTrackBase : ActionTrack
	{
		public abstract string trackDisplayName { get; }

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			StoryFlowTrackPresentationUtility.EnsureDisplayName((Slate.ActionTrack)(this), (string)(((StoryFlowSequencerPlaybackConfigTrackBase)(this)).trackDisplayName));
		}

		protected override bool OnInitialize()
		{
			StoryFlowTrackPresentationUtility.EnsureDisplayName((Slate.ActionTrack)(this), (string)(((StoryFlowSequencerPlaybackConfigTrackBase)(this)).trackDisplayName));
			return ((CutsceneTrack)(this)).OnInitialize();
		}

		protected virtual string GetIconResourceName()
		{
			return "PlayIcon";
		}
	}
}
