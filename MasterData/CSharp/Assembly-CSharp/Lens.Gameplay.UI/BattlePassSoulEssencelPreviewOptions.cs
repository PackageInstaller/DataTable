using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class BattlePassSoulEssencelPreviewOptions : UIOptions
{
	public int soulEssenceId;

	public override void OnReset()
	{
		soulEssenceId = 0;
	}
}
