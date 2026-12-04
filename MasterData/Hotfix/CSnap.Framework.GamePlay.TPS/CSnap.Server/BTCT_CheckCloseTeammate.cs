using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("检测附近友方玩家", 0)]
[Category("行为树/实用节点")]
public class BTCT_CheckCloseTeammate : BT_ConditionTask
{
	[Name("靠近距离", 0)]
	public BBParameter<float> CloseDistance = 5f;

	protected override bool OnCheck()
	{
		List<Entity> allPlayerEntity = CollectionPool<List<Entity>, Entity>.Get();
		bool result = false;
		GamePlayStaticUtils.ServerGetAllPlayerEntity(Context.AttachedEntityWorld, ref allPlayerEntity);
		foreach (Entity item in allPlayerEntity)
		{
			if (item == null)
			{
				continue;
			}
			uint currentRoleEntityId = item.GetComponent<PlayerCurrentRoleComponent>().CurrentRoleEntityId;
			Entity entity = Context.AttachedEntityWorld.GetEntity(currentRoleEntityId);
			if (entity == null)
			{
				break;
			}
			GenericTeamId genericTeamId = TeamUtils.GetGenericTeamId(Context.AttachedEntityWorld, Context.OwnerEntity);
			GenericTeamId genericTeamId2 = TeamUtils.GetGenericTeamId(Context.AttachedEntityWorld, entity);
			if (GenericTeamId.GetAttitudeDefault(Context.AttachedEntityWorld, genericTeamId, genericTeamId2) == TeamAttitude.Friendly)
			{
				float3 foot = AIViewUtility.GetFoot(entity);
				if (Vector3.Distance(b: Context.CharacterControllerProxy.GetPosition().ToVector3(), a: foot.ToVector3()) <= CloseDistance.value)
				{
					result = true;
				}
			}
			break;
		}
		allPlayerEntity.Clear();
		CollectionPool<List<Entity>, Entity>.Release(allPlayerEntity);
		return result;
	}
}
