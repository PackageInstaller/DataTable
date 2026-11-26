namespace Azur.Gameplay.UI;

public class PageWumiOneTouchDrawOptions : UIOptions
{
	public int playableId;

	public ModuleWumiOneTouchDrawMainOptions mainOptions;

	public override void OnReset()
	{
		playableId = 0;
		mainOptions = null;
		base.OnReset();
	}
}
