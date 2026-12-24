namespace Slate.ActionClips
{
	[Category("Utility")]
	[Description("Pauses the Cutscene (PlayMode Only). It's up to other scripts to resume it.")]
	public class PauseCutscene : DirectorActionClip
	{
		protected override void OnEnter()
		{
						goto __obf_state_532_default;
			__obf_state_532_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_532_0;
			__obf_state_532_2:
				((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
				((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Sample((((Slate.ActionClip)(this)).startTime));
				return;
			__obf_state_532_0:
				if (((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime - ((Slate.ActionClip)(this)).startTime < Time.deltaTime * ((Slate.IDirector)(((Slate.ActionClip)(this)).root)).playbackSpeed)
				{
					goto __obf_state_532_2;
				}
				return;


		}
	}
}
