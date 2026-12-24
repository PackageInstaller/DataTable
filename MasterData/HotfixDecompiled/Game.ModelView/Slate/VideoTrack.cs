namespace Slate
{
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Icon(typeof(VideoPlayer))]
	[Description("Plays video clips on the render camera. Please note that scrubbing might be choppy, but playing is not.")]
	public class VideoTrack : CutsceneTrack
	{
		public RenderTexture renderTexture;

		protected override void OnEnter()
		{
			((VideoTrack)(this)).Enable();
		}

		protected override void OnReverseEnter()
		{
			((VideoTrack)(this)).Enable();
		}

		protected override void OnReverse()
		{
			((VideoTrack)(this)).Disable();
		}

		protected override void OnExit()
		{
			((VideoTrack)(this)).Disable();
		}

		private void Enable()
		{
		}

		private void Disable()
		{
			VideoSampler.ReleaseSourceForID((this));
		}
	}
}
