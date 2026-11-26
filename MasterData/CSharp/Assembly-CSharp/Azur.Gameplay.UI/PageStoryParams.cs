namespace Azur.Gameplay.UI;

public class PageStoryParams : UIOptions
{
	public int id;

	public bool hideStoryUIButtons;

	public override void OnReset()
	{
		id = 0;
		hideStoryUIButtons = false;
	}
}
