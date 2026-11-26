using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查已进站怪物组是否都完成进入战斗", 0)]
[Category("Battle/MonsterBattle/Condition")]
public class CheckAllMonsterToBattle : ConditionTask
{
	protected override string info => "检查已进站怪物组是否都完成进入战斗";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		List<MonsterGroupBattleInfo> nowBattleInfoList = BattleManager.battleNormalCenter.GetNowBattleInfoList();
		for (int i = 0; i < nowBattleInfoList.Count; i++)
		{
			if (nowBattleInfoList.get_Item(i).enemyGroup.UUID == 0L || nowBattleInfoList.get_Item(i).enemyGroup.CurrentEnemyState != EWorldEnemyState.Battle)
			{
				return false;
			}
		}
		return true;
	}
}
