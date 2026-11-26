namespace Lens.Gameplay.UI;

public class GameEventData_NDays : GameEventData
{
	public override bool IsShow()
	{
		if (IsFinishClose())
		{
			return false;
		}
		return base.IsShow();
	}

	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		return StoreManager.GetStore<NDaysActivityStore>().HasAllComplete();
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		NDaysActivityStore store = StoreManager.GetStore<NDaysActivityStore>();
		if (!store.HasRewardAnyDay())
		{
			return store.GetTotalState() == ETotalRewardState.Gaining;
		}
		return true;
	}
}
