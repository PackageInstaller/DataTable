#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class ClientResPawnProcessReliableSystem : ClientProcessReliableMsgBaseSystem<RespawnNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(RespawnNotifyReliable msg)
	{
		Entity entity = GetWorld().GetEntity(msg.RespawnData.EntityId);
		if (entity != null && !PawnUtil.IsAlive(entity) && entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole)
		{
			PendingRespawnComponent pendingRespawnComp = new PendingRespawnComponent
			{
				KilledCommandFrame = msg.RespawnData.KilledCommandFrame,
				RespawnAtFrame = msg.RespawnData.RespawnAtFrame,
				DeadCameraAtFrame = msg.RespawnData.DeadCameraAtFrame,
				RespawnHp = msg.RespawnData.RespawnHp,
				RespawnArmor = msg.RespawnData.RespawnArmor,
				InvincibleBuffId = msg.RespawnData.InvincibleBuffId,
				SkillID = msg.RespawnData.SkillID,
				Position = msg.RespawnData.Position,
				Rotation = msg.RespawnData.Rotation
			};
			combatActorRole.PawnRespawn(pendingRespawnComp);
			uint dF = GetWorld().GetSingletonComponent<ReplicatedDeterminedFrameBaseComponent>().DF;
			Log.Publish($"[LevelProcess][Respawn] ClientResPawnProcessReliableSystem {msg.RespawnData.EntityId}RespawnOK!! commandFrame：{GetWorld().CommandFrame} RespawnAtFrame：{msg.RespawnData.RespawnAtFrame} _applyFrame:{dF}  ReSpawnPos:{msg.RespawnData.Position},ReSpawnRot:{msg.RespawnData.Rotation}");
		}
		return true;
	}
}
