namespace Lens.Gameplay.UI;

public class GameEventData_HeroTrial : GameEventData
{
	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		return HasGetAnyReward();
	}

	public override bool IsActivityCompleted()
	{
		return IsGetAllReward();
	}
}
