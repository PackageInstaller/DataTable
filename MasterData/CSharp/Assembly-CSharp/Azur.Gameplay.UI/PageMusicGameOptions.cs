namespace Azur.Gameplay.UI;

public class PageMusicGameOptions : UIOptions
{
	public string trackName;

	public string musicName;

	public override void OnReset()
	{
		base.OnReset();
		trackName = null;
		musicName = null;
	}
}
