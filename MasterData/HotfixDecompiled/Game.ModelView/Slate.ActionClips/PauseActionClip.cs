namespace Slate.ActionClips
{
	[Category("Control")]
	public class PauseActionClip : DirectorActionClip
	{
		protected override void OnEnter()
		{
			((Slate.ActionClip)(this)).OnEnter();
			((Slate.IDirector)(((Slate.ActionClip)(this)).root)).Pause();
			Log.LogInfo((string)("PauseActionClip OnEnter"));
		}
	}
}
