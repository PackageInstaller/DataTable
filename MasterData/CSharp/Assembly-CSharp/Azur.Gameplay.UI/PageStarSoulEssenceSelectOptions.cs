namespace Azur.Gameplay.UI;

public class PageStarSoulEssenceSelectOptions : UIOptions
{
	public int itemId;

	public bool preview;

	public override void OnReset()
	{
		base.OnReset();
		itemId = 0;
		preview = false;
	}
}
