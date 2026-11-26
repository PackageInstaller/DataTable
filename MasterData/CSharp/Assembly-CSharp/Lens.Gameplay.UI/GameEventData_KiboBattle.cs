using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class GameEventData_KiboBattle : GameEventData
{
	private const int KiboBattleRed1 = 106010;

	private const int KiboBattleRed2 = 100000;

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
		bool flag = !AzurWorld.RedDotMgr.HaveNew($"GameAct_Events_Kibo_Battle_{106010}");
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(ID);
		bool flag2 = false;
		if (data.guideTaskId > 0)
		{
			flag2 = AzurWorld.TaskMgr.IsTaskFinish(data.guideTaskId);
		}
		bool flag3 = flag2 && !AzurWorld.RedDotMgr.HaveNew($"GameAct_Events_Kibo_Battle_{100000}");
		return flag | flag3;
	}
}
