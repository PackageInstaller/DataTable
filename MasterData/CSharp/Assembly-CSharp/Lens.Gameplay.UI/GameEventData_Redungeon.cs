using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_Redungeon : GameEventData
{
	public override void InitEvent(int id, ActivityType eType)
	{
		base.InitEvent(id, eType);
	}

	public override void Populate(ActivityConf data)
	{
		base.Populate(data);
		StoreManager.GetStore<GameActReDungeonStore>().InitActivityData(ID);
	}

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		if (GameUtil.GetLocalIntVal($"IsShowEvent_{ID}") == 0)
		{
			return true;
		}
		if (StoreManager.GetStore<GameActReDungeonStore>().IsHaveTaskReward(null))
		{
			return true;
		}
		return false;
	}
}
