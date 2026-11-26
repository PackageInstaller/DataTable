using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("设置怪物组出生位置和朝向信息到黑板", 0)]
[Category("Entity")]
[Description("设置怪物组出生位置和朝向信息到黑板")]
public class SetBattlefieldBornLocation : ActionTask
{
	[Name("配置单位的偏移位置", 0)]
	public BBParameter<Vector3> battlefiedlOffset;

	[Name("根据怪物组出生位置、朝向与偏移位置，保存最终位置到黑板", 0)]
	public BBParameter<Vector3> battlefieldPosition;

	[Name("保存怪物组中的出生朝向到黑板", 0)]
	public BBParameter<Vector3> battlefieldForward;

	protected override void OnUpdate()
	{
		if (entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Monster)
		{
			EndAction(success: false);
			return;
		}
		MonsterEntity monsterEntity = entity.GetEntity<AliveEntity>() as MonsterEntity;
		battlefieldPosition.value = monsterEntity.data.battlefieldBornPosition + Quaternion.LookRotation(monsterEntity.data.battlefieldBornForward) * battlefiedlOffset.value;
		battlefieldForward.value = monsterEntity.data.battlefieldBornForward;
		EndAction();
	}
}
