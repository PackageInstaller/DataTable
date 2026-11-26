using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class GameEventData_BondsMission : GameEventData
{
	public override bool IsActivityCompleted()
	{
		if (base.IsActivityCompleted())
		{
			return true;
		}
		TDGameEventsCompanion data = TDBaseTable<TDGameEventsCompanionTable, TDGameEventsCompanion, int>.GetData(ID);
		if (data == null)
		{
			return false;
		}
		if (data.task_id > 0 && AzurWorld.TaskMgr != null && AzurWorld.TaskMgr.IsFinishTask(data.task_id))
		{
			return true;
		}
		return false;
	}
}
