using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BattlePassMainOptions : UIOptions
{
	public bool jumpFromPlayAnim;

	public int jumpIndex = 1;

	public override void OnReset()
	{
		jumpFromPlayAnim = false;
		jumpIndex = 1;
	}
}
