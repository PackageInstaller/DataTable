using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot 是否越塔", 0)]
[Category("行为树/Bot")]
public class BTCT_IsAcrossTurret : BT_ConditionTask
{
	[Name("终点坐标", 0)]
	public BBParameter<Vector3> Position;

	protected override bool OnCheck()
	{
		if (!BotUtility.SearchForEnemyTurret(Context.AttachedEntityWorld, Context.OwnerEntity, out var _, out var center, out var radius))
		{
			return false;
		}
		List<float3> paths = CollectionPool<List<float3>, float3>.Get();
		float3 logicPosition = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		Context.AttachedEntityWorld.GetService<INavMeshService>(EServiceType.ServiceExtend7).CalculatePath(logicPosition, Position.value.ToFloat3(), ref paths);
		bool result = BotUtility.CheckAcrossCircle(paths, center, radius);
		CollectionPool<List<float3>, float3>.Release(paths);
		return result;
	}
}
