namespace Lens.Gameplay.UI;

public class GameEventData_LinkVehicle : GameEventData
{
	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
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
