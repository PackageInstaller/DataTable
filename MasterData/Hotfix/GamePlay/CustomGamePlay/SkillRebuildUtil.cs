#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public static class SkillRebuildUtil
{
	public static void ServerMarkPlayerEntitySkillRebuild(World world, Entity playerEntity)
	{
		if (world.IsRunningDedicatedServer() && playerEntity != null && !playerEntity.HasTag(35))
		{
			playerEntity.AddTag(43);
		}
	}

	public static void ServerMarkRoleEntitySkillRebuild(World world, Entity roleEntity)
	{
		if (world.IsRunningDedicatedServer() && roleEntity != null && !roleEntity.HasTag(35))
		{
			ServerMarkPlayerEntitySkillRebuild(world, world.GetEntity(roleEntity.GetComponent<RoleAvatarInfoComponent>().PlayerEntityId));
		}
	}

	public static void ClientAskSkillRebuild(World world)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			return;
		}
		ClientSkillRebuildMonitorSingletonComponent singletonComponent = world.GetSingletonComponent<ClientSkillRebuildMonitorSingletonComponent>();
		if (singletonComponent.LastAskRebuildFrame + 100 <= world.CommandFrame)
		{
			if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SAskSkillRebuildReliableMsg>.Index) is C2SAskSkillRebuildReliableMsg eventObj)
			{
				ReliableEventUtil.ClientSendReliableEvent(world, eventObj);
				Log.Publish("[ClientAskSkillRebuild] Ask Skill Rebuild");
			}
			singletonComponent.LastAskRebuildFrame = world.CommandFrame;
		}
	}
}
