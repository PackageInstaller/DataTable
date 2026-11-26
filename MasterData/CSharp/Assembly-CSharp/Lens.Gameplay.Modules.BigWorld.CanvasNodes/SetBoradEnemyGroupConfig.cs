using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("获取进战怪物组的配置数据")]
[Name("获取进战怪物组的配置数据", 0)]
public class SetBoradEnemyGroupConfig : ActionTask
{
	[Name("(set)进战坐骑状态", 0)]
	public BBParameter<int> boardMountStatus;

	[Name("(set)进战离场状态", 0)]
	public BBParameter<bool> boardLeaveWall;

	[Name("(Set)是否存在进战timeline", 0)]
	public BBParameter<bool> existEnterTimeline;

	protected override string info => "获取进战怪物组的配置数据";

	protected override void OnExecute()
	{
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		int num = 0;
		int num2 = 0;
		foreach (MonsterGroupBattleInfo item in nowBattleInfoList)
		{
			EnemyGroupUnit enemyGroup = item.enemyGroup;
			if (enemyGroup != null)
			{
				TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroup.GroupID);
				if (num2 < data.canRiding)
				{
					num2 = data.canRiding;
				}
				if (data.noEscape == 1)
				{
					num = 1;
				}
			}
		}
		TDWorldEnemyGroup data2 = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(StoreManager.GetStore<BattleStore>().GetEnterBattleInfo().enemyGroupConfigId);
		if (num2 < data2.canRiding)
		{
			num2 = data2.canRiding;
		}
		if (data2.noEscape == 1)
		{
			num = 1;
		}
		boardMountStatus.value = num2;
		boardLeaveWall.value = num == 0;
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
