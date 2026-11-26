namespace Azur.Gameplay.UI;

public class UIDormProcessSubtitleWindowParams : UIOptions
{
	public int SubtitleId;

	public override void OnReset()
	{
		SubtitleId = 0;
		base.OnReset();
	}
}
