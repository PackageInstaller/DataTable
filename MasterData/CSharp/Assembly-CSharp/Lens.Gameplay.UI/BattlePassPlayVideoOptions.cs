using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BattlePassPlayVideoOptions : UIOptions
{
	public int soulEssenceId;

	public override void OnReset()
	{
		soulEssenceId = 0;
	}
}
