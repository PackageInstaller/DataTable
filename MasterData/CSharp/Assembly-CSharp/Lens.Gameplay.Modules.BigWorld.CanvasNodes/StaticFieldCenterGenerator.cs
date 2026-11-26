using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("战场静态数据收集 特殊战斗专用")]
[Name("战场静态数据收集(中心点 特殊战斗专用)", 0)]
public class StaticFieldCenterGenerator : ActionTask
{
	private int pointCount;

	protected override string info => "战场静态数据收集(中心点 特殊战斗专用)";

	protected override void OnExecute()
	{
		base.OnExecute();
		BattleFieldEntity battleFieldEntity = ownerSystem.entity.GetEntity<BattleFieldEntity>();
		Vector3 initMainPos = StoreManager.GetStore<BattleStore>().GetInitMainPos();
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		if (nowBattleInfoList.Count <= 0)
		{
			EndAction(success: true);
			return;
		}
		MonsterGroupBattleInfo monsterGroupBattleInfo = nowBattleInfoList.get_Item(0);
		foreach (MonsterGroupBattleInfo nowBattleInfo in BattleManager.battleNormalCenter.GetNowBattleInfoList())
		{
			if (nowBattleInfo.enemyGroup.Config.battleFsmType != 0)
			{
				monsterGroupBattleInfo = nowBattleInfo;
				break;
			}
		}
		if (monsterGroupBattleInfo.enemyGroup.Config.GetIsStaticRadius())
		{
			Vector3 groupCenter = monsterGroupBattleInfo.enemyGroup.GroupCenter;
			battleFieldEntity.data.SetCenterPosAndRot(groupCenter, Vector3.zero);
			int battleRadius = monsterGroupBattleInfo.enemyGroup.Config.battleRadius;
			battleFieldEntity.data.SetFieldRadius(battleRadius);
		}
		else
		{
			Vector3 startBattleFieldCenter = BattleFieldUtility.GetStartBattleFieldCenter(initMainPos);
			battleFieldEntity.data.SetCenterPosAndRot(startBattleFieldCenter, Vector3.zero);
			float num = StoreManager.GetStore<BattleStore>().GetConfigRadius();
			if (num == 0f)
			{
				num = BattleFieldUtility.GetProtectBattleRadius(initMainPos);
			}
			battleFieldEntity.data.SetFieldRadius(num);
		}
		EndAction(success: true);
	}
}
