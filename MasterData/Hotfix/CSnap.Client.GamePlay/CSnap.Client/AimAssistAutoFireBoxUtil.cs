using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AimAssistAutoFireBoxUtil
{
	public static void PostBindAimAssistAutoFireBox(World world, Collider collider, Entity entity)
	{
		if (collider != null)
		{
			bool flag = false;
			flag = (world.IsStandalone ? entity.IsLocalRoleEntity() : entity.IsAutonomousEntity(world));
			if (TeamUtils.IsLocalTeamMate(world, entity) | flag)
			{
				collider.enabled = false;
			}
			else
			{
				collider.enabled = true;
			}
		}
	}
}
