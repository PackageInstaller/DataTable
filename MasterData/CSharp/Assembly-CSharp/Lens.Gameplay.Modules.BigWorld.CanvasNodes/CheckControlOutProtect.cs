using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("当前主控位置是否超出该怪物警戒边界", 0)]
[Category("Entity/位置检测")]
public class CheckControlOutProtect : ConditionTask
{
	private EntityHandle _monsterEntity;

	protected override string info => "当前主控位置是否超出该怪物警戒边界";

	protected override void OnEnable()
	{
		base.OnEnable();
		if (entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Monster)
		{
			MJLog.LogError("该节点不能配置在 非Monster上 因为没有追击圈数据，请检查");
		}
		_monsterEntity = entity;
	}

	protected override bool OnCheck()
	{
		if (_monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup == null)
		{
			return false;
		}
		EntityHandle behaviorTreeTarget = _monsterEntity.GetEntity<MonsterEntity>().data.aiProperty.behaviorTreeTarget;
		if (behaviorTreeTarget == null || !behaviorTreeTarget.IsValid())
		{
			return false;
		}
		Vector3 battleCenterPos = _monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.BattleContext.BattleCenterPos;
		float checkLeaveRadius = _monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.BattleContext.CheckLeaveRadius;
		if (checkLeaveRadius == 0f)
		{
			return false;
		}
		return Vector3.Distance(battleCenterPos, behaviorTreeTarget.GetEntity<MonsterEntity>().data.transform.position) > checkLeaveRadius;
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
