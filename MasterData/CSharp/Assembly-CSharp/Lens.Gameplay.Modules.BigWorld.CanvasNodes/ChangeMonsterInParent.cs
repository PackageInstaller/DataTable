using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("怪物节点设置（仅单人大世界模式支持此功能）")]
[Name("怪物节点设置（仅单人大世界模式支持此功能）", 0)]
public class ChangeMonsterInParent : ActionTask
{
	[Name("是否退出战斗", 0)]
	public bool isOutBattle;

	protected override string info => "（仅单人大世界模式支持此功能）" + (isOutBattle ? "怪物节点设置在enemy下" : "物节点设置在battleMonster下");

	protected override void OnExecute()
	{
		if (AzurWorld.Instance.OnlineMode != SceneMode.SceneModeSingleWorld)
		{
			EndAction();
			return;
		}
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			EnemyGroupUnit enemyGroup = nowBattleInfoList.get_Item(i).enemyGroup;
			if (TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroup.GroupID).battleFsmType == 0)
			{
				continue;
			}
			for (int j = 0; j < enemyGroup.MaxEnemyCount; j++)
			{
				int entityIDByEnemyIndex = enemyGroup.GetEntityIDByEnemyIndex(j);
				if (entityIDByEnemyIndex == -1)
				{
					continue;
				}
				MonsterEntity monsterEntity = EntityManager.GetMonsterEntity(entityIDByEnemyIndex)?.GetEntity<MonsterEntity>();
				if (monsterEntity != null)
				{
					if (!string.IsNullOrEmpty(monsterEntity.data.relatedWorldNode))
					{
						AzurWorld.Instance.SetEntityDeattach(monsterEntity.data.entityId, monsterEntity.data.relatedWorldNode);
					}
					AzurWorld.Instance.SetEntityAttachToNode(EntityManager.GetMonsterEntity(entityIDByEnemyIndex), isOutBattle ? "[Node-Enemy]" : "[Node-BattleMonster]");
				}
			}
		}
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
