using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("获取进站怪物出生点", 0)]
[Description("获取进站怪物出生点")]
public class GetBattleCenter : EntityOneBaseAction
{
	[Name("输出到", 0)]
	public BBParameter<Vector3> centerVar;

	protected override string info => $"获取进站怪物出生点[{centerVar}]";

	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity { data: not null } monsterEntity && monsterEntity.data.BelongGroup != null)
		{
			Vector3 bornPos = monsterEntity.data.bornPos;
			centerVar.SetValue(bornPos);
		}
		return true;
	}
}
