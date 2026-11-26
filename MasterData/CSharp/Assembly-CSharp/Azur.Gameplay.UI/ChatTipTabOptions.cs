namespace Azur.Gameplay.UI;

public class ChatTipTabOptions : UIOptions
{
	public int id;

	public string tabName;

	public override void OnReset()
	{
		base.OnReset();
		id = 0;
		tabName = "";
	}
}
