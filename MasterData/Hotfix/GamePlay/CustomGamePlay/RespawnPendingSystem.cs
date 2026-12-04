#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class RespawnPendingSystem : PreExecuteSystemBase<Game>
{
	private uint _applyFrame;

	public RespawnPendingSystem()
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, PendingRespawnComponent>.value).AnyOfTags(1001))
	{
	}

	protected override void PreExecute(Entity roleEntity)
	{
		World world = GetWorld();
		if (LevelUtils.CheckGameEnd(GetWorld()))
		{
			return;
		}
		if (GetWorld().IsRunningClient())
		{
			_applyFrame = GetSingletonComponent<ReplicatedDeterminedFrameBaseComponent>().DF;
		}
		else
		{
			_applyFrame = GetWorld().CommandFrame;
		}
		PendingRespawnComponent component = roleEntity.GetComponent<PendingRespawnComponent, Game>();
		if (component.RespawnAtFrame != 0 && _applyFrame >= component.RespawnAtFrame)
		{
			PawnUtil.GetRespawnPoint(world, roleEntity, component);
			if (roleEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole)
			{
				combatActorRole.PawnRespawn(component);
				Log.Publish($"[Respawn]: {roleEntity.ID}RespawnOK!! commandFrame：{GetWorld().CommandFrame} RespawnAtFrame：{component.RespawnAtFrame} _applyFrame:{_applyFrame}  ReSpawnPos:{component.Position},ReSpawnRot:{component.Rotation},HP:{component.RespawnHp}");
			}
			if (roleEntity.GetComponent<PendingTeleportComponent, Game>() != null)
			{
				roleEntity.GetComponent<PendingTeleportComponent, Game>().OnReset();
				roleEntity.RemoveComponent<PendingTeleportComponent, Game>(1);
			}
			if (ReliableMsgManager.Alloc(ReliableEventIndex<RespawnNotifyReliable>.Index) is RespawnNotifyReliable respawnNotifyReliable)
			{
				respawnNotifyReliable.CheckEntityID = roleEntity.ID;
				respawnNotifyReliable.WaitCheckEntity = true;
				respawnNotifyReliable.RespawnData.KilledCommandFrame = component.KilledCommandFrame;
				respawnNotifyReliable.RespawnData.RespawnAtFrame = component.RespawnAtFrame;
				respawnNotifyReliable.RespawnData.DeadCameraAtFrame = component.DeadCameraAtFrame;
				respawnNotifyReliable.RespawnData.RespawnHp = component.RespawnHp;
				respawnNotifyReliable.RespawnData.RespawnArmor = component.RespawnArmor;
				respawnNotifyReliable.RespawnData.InvincibleBuffId = component.InvincibleBuffId;
				respawnNotifyReliable.RespawnData.SkillID = component.SkillID;
				respawnNotifyReliable.RespawnData.Position = component.Position;
				respawnNotifyReliable.RespawnData.Rotation = component.Rotation;
				respawnNotifyReliable.RespawnData.EntityId = roleEntity.ID;
				respawnNotifyReliable.RequestFrame = GetWorld().CommandFrame;
				ReliableEventUtil.ServerSendReliableEvent(GetWorld(), respawnNotifyReliable);
			}
			RoleUtil.RecordRoleSpawn(roleEntity, component.Position, component.Rotation);
			component.RespawnCheckPosAtFrame = _applyFrame + GetWorld().CalcFrameAfterSecs(0.5f);
			component.RespawnAtFrame = 0u;
			roleEntity.RemoveComponent<PlayerWaitRespawnComponent, Game>(1);
			Log.Publish($"[Respawn]: {roleEntity.ID} RespawnPendingSystem remove PendingRespawnComponent!! ");
		}
		else if (component.RespawnCheckPosAtFrame != 0 && _applyFrame >= component.RespawnCheckPosAtFrame)
		{
			roleEntity.AddTag(16);
			roleEntity.RemoveComponent<PendingRespawnComponent, Game>(1);
		}
	}
}
