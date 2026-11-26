using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Condition")]
[Description("")]
[Name("检查是否所有怪物离开战斗", 0)]
public class CheckAllMonsterLeaveBattle : ConditionTask
{
	private bool isAllLeave;

	[Name("需要战斗退出动效", 0)]
	public BBParameter<bool> needLeaveEffect;

	[Name("是否为怪物死亡的退出", 0)]
	public BBParameter<bool> isMonsterDead;

	protected override string info => "检查是否所有怪物离开战斗";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		isAllLeave = false;
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MonsterGroupFinalKill, OnAllLeave);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MonsterGroupFinalOut, OnAllOut);
		FightSetInfo fightSetInfo = new FightSetInfo
		{
			BattleRelationSetType = EBattleRelationSetType.Player,
			UUID = AzurWorld.playerMgr.myPlayerId
		};
		if (BattleManager.battleNormalCenter.dependentMonsterEnd)
		{
			List<FightSetInfo> enemyList = BattleManager.relationGraph.GetEnemyList(fightSetInfo);
			if (enemyList == null || enemyList.Count == 0)
			{
				isMonsterDead.value = false;
				needLeaveEffect.value = false;
				isAllLeave = true;
			}
		}
	}

	private void OnAllOut(EBattleEvents id, VarList args)
	{
		isMonsterDead.value = false;
		needLeaveEffect.value = false;
		isAllLeave = true;
	}

	private void OnAllLeave(EBattleEvents id, VarList args)
	{
		if (args.GetInt(0) != 0 && args.GetBool(1))
		{
			needLeaveEffect.value = true;
		}
		else
		{
			needLeaveEffect.value = false;
		}
		isMonsterDead.value = true;
		isAllLeave = true;
	}

	protected override void OnDisable()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MonsterGroupFinalKill, OnAllLeave);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MonsterGroupFinalOut, OnAllOut);
		isAllLeave = false;
		base.OnDisable();
	}

	protected override bool OnCheck()
	{
		return isAllLeave;
	}
}
