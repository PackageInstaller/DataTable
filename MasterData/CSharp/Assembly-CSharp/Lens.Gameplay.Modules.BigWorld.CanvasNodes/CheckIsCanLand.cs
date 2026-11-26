using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("判断当前跟随者是否需要着陆", 0)]
[Category("Entity/LSA/Follow")]
public class CheckIsCanLand : ConditionTask
{
	protected override bool OnCheck()
	{
		if (entity.GetEntity<AliveEntity>().data.aiProperty.LandType != CheckEntityIsChangeMoveType.MoveTypeTransition.None && entity.GetEntity<AliveEntity>().data.aiProperty.LandPos != Vector3.zero)
		{
			Vector3 landPos = entity.GetEntity<AliveEntity>().data.aiProperty.LandPos;
			landPos.y -= 2f;
			if ((entity.GetEntity<AliveEntity>().data.transform.position - landPos).sqrMagnitude < 30f)
			{
				return true;
			}
		}
		return false;
	}
}
