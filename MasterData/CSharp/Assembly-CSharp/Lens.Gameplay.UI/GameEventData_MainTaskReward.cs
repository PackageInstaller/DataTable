namespace Lens.Gameplay.UI;

public class GameEventData_MainTaskReward : GameEventData
{
	public override bool IsActivityCompleted()
	{
		return IsGetAllReward();
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		return HasGetAnyReward();
	}
}
