namespace Azur.Gameplay.UI;

public class PageGachaInfoOptions : UIOptions
{
	public int poolId;

	public override void OnReset()
	{
		base.OnReset();
		poolId = 0;
	}
}
