using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_DailySign : GameEventData
{
	public int count;

	public int rewardCount;

	public uint lastSignTime;

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		DailySign dailySign = protoData.data.dailySign;
		count = (int)dailySign.count;
		rewardCount = (int)dailySign.rewardCount;
		lastSignTime = dailySign.time;
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		return count > rewardCount;
	}
}
