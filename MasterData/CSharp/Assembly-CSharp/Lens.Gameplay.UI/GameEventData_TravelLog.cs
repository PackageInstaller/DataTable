using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class GameEventData_TravelLog : GameEventData
{
	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		return AzurWorld.JourneyMgr.AllRewardComplete();
	}
}
