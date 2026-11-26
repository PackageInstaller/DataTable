using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageFailureKiboDuelOptions : UIOptions
{
	public EKiboArenaResult Result = EKiboArenaResult.Lose;

	public PageFailureKiboDuelOptions(EKiboArenaResult result)
	{
		Result = result;
	}
}
