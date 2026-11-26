using Lens.Gameplay.Managers;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_DoubleDrop : GameEventData
{
	public override void InitEvent(int id, ActivityType eType)
	{
		base.InitEvent(id, eType);
	}

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		if (protoData != null && protoData.data != null)
		{
			StoreManager.GetStore<GameActDispatchSetStore>().SetData(protoData.data.doubleDrop);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		StoreManager.GetStore<GameActDispatchSetStore>().GetDoubleDropCountAndMaxCount(ID, out var count, out var _);
		return count <= 0;
	}

	public override bool GetRedState()
	{
		StoreManager.GetStore<GameEventStore>();
		if (LuaShitManager.L_ReddotManager.DoFunc<string, int, bool>("haveDailyNew", "GameAct_EventsInCenter_{0}", ID))
		{
			return !IsUnlock();
		}
		return false;
	}
}
