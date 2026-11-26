using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePreUnlockConfirmParams : UIOptions
{
	public int activityId;

	public override void OnReset()
	{
		activityId = 0;
	}
}
