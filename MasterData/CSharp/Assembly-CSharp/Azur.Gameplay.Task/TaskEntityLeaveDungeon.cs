using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityLeaveDungeon : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		TaskCondLeaveDungeonData contentData = GetContentData<TaskCondLeaveDungeonData>();
		if (contentData.gotoDungeon)
		{
			TransferToDungeon(contentData);
		}
		StepOver();
	}

	private void TransferToDungeon(TaskCondLeaveDungeonData data)
	{
		TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(data.dungeonId);
		if (!(data2 != null))
		{
			return;
		}
		int condId = AzurWorld.ConditionMgr.CreateCond(new List<int> { 70001 }, null);
		if (!AzurWorld.ConditionMgr.CheckCond(condId))
		{
			IWorldCond cond = AzurWorld.ConditionMgr.GetCond(condId);
			if (cond != null)
			{
				string data3 = cond.ShowMsg();
				AzurWorld.FlymsgManager.ShowNormalMsg(data3);
			}
		}
		else if (AzurWorld.DungeonMgr.DungeonID != data.dungeonId)
		{
			AzurWorld.DungeonMgr.CreateDungeon(data2.doorId, data2.dungeonGroupOrder);
		}
	}
}
