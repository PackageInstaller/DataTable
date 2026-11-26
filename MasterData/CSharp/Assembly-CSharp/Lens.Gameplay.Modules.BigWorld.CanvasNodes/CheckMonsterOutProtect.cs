using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("当前怪物位置是否超出警戒边界", 0)]
[Category("Entity/位置检测")]
public class CheckMonsterOutProtect : ConditionTask
{
	private EntityHandle _monsterEntity;

	protected override string info => "当前位置是否超出边界";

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
		Vector3 battleCenterPos = _monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.BattleContext.BattleCenterPos;
		float checkLeaveRadius = _monsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.BattleContext.CheckLeaveRadius;
		if (checkLeaveRadius == 0f)
		{
			return false;
		}
		return Vector3.Distance(battleCenterPos, entity.GetEntity<MonsterEntity>().transform.position) > checkLeaveRadius;
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
