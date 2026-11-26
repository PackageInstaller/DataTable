using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_StarLevel : GameEventData
{
	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		bool result = true;
		for (int i = 0; i < m_rewardStateList.Count; i++)
		{
			if (m_rewardStateList.get_Item(i).reward_state != ActivityRewardState.ArsRewarded)
			{
				result = false;
				break;
			}
		}
		return result;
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
