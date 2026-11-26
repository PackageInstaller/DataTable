namespace Lens.Gameplay.UI;

public class GameEventData_Sunset : GameEventData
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
		if (IsGetAllReward())
		{
			return true;
		}
		return false;
	}
}
