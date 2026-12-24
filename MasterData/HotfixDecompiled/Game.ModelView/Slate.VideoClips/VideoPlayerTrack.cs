namespace Slate.VideoClips
{
	public class VideoPlayerTrack : CutsceneTrack
	{
		protected override void OnEnter()
		{
			((VideoPlayerTrack)(this)).Enable();
		}

		protected override void OnReverseEnter()
		{
			((VideoPlayerTrack)(this)).Enable();
		}

		protected override void OnReverse()
		{
			((VideoPlayerTrack)(this)).Disable();
		}

		protected override void OnExit()
		{
			((VideoPlayerTrack)(this)).Disable();
		}

		protected override bool OnInitialize()
		{
			return (byte)(1) != 0;
		}

		private void Enable()
		{
		}

		private void Disable()
		{
		}
	}
}
