#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class PendingTeleportSystem : PreExecuteSystemBase<Game>
{
	private uint _applyFrame;

	private const uint TELEPORTINTERVALUI = 10u;

	private const uint TELEPORTINTERVALLOGIC = 20u;

	public PendingTeleportSystem()
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, PendingTeleportComponent>.value).AnyOfTags(1001))
	{
	}

	protected override void PreExecute(Entity roleEntity)
	{
		World world = GetWorld();
		if (world.IsRunningClient())
		{
			return;
		}
		_applyFrame = world.CommandFrame;
		PendingTeleportComponent component = roleEntity.GetComponent<PendingTeleportComponent, Game>();
		if (!component.TeleportUITriggered && component.TeleportLogicPosStartCommandFrame != 0 && _applyFrame >= component.TeleportLogicPosStartCommandFrame)
		{
			if (!(roleEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole))
			{
				Log.Error($"[Teleport]: {roleEntity.ID}PawnTeleport PreSend Fail!! commandFrame：{world.CommandFrame} TeleportStartCommandFrame：{component.TeleportLogicPosStartCommandFrame} _applyFrame:{_applyFrame}  TeleportPos:{component.Position},TeleportRot:{component.Rotation}");
				component.OnReset();
				roleEntity.RemoveComponent<PendingTeleportComponent, Game>(1);
				return;
			}
			if (ReliableMsgManager.Alloc(ReliableEventIndex<TeleportStartNotifyReliable>.Index) is TeleportStartNotifyReliable teleportStartNotifyReliable)
			{
				teleportStartNotifyReliable.RoleEntityId = roleEntity.ID;
				teleportStartNotifyReliable.Position = component.Position;
				teleportStartNotifyReliable.Rotation = component.Rotation;
				teleportStartNotifyReliable.IsNoUIType = component.IsNoUIType;
				teleportStartNotifyReliable.RequestFrame = world.CommandFrame;
				ReliableEventUtil.ServerSendReliableEvent(world, teleportStartNotifyReliable);
			}
			component.TeleportLogicPosStartCommandFrame = _applyFrame + 10;
			component.TeleportUITriggered = true;
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3102u, roleEntity.ID);
		}
		if (component.TeleportUITriggered && !component.TeleportLogicTriggered && component.TeleportLogicPosStartCommandFrame != 0 && _applyFrame >= component.TeleportLogicPosStartCommandFrame)
		{
			if (!(roleEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor is CombatActorRole combatActorRole))
			{
				Log.Error($"[Teleport]: {roleEntity.ID}PawnTeleport Fail!! commandFrame：{world.CommandFrame} TeleportStartCommandFrame：{component.TeleportLogicPosStartCommandFrame} _applyFrame:{_applyFrame}  TeleportPos:{component.Position},TeleportRot:{component.Rotation}");
				component.OnReset();
				roleEntity.RemoveComponent<PendingTeleportComponent, Game>(1);
				return;
			}
			combatActorRole.PawnTeleport(component.Position, component.Rotation);
			Log.Publish($"[Teleport]: {roleEntity.ID}PawnTeleport OK!! commandFrame：{world.CommandFrame} TeleportStartCommandFrame：{component.TeleportLogicPosStartCommandFrame} _applyFrame:{_applyFrame}  TeleportPos:{component.Position},TeleportRot:{component.Rotation}");
			if (roleEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor is CombatBasePawnActor combatBasePawnActor)
			{
				(combatBasePawnActor as CombatActorRole)?.RefreshOnPositionForceChange(component.Position, component.Rotation);
			}
			component.TeleportEndCommandFrame = _applyFrame + 20;
			component.TeleportLogicTriggered = true;
		}
		if (!component.TeleportLogicTriggered)
		{
			return;
		}
		if (component.TeleportEndCommandFrame == 0)
		{
			component.TeleportEndCommandFrame = _applyFrame + 20;
			Log.Error("[Teleport]:TeleportTriggered but TeleportEndCommandFrame == 0");
		}
		if (component.TeleportEndCommandFrame != 0 && _applyFrame >= component.TeleportEndCommandFrame)
		{
			if (ReliableMsgManager.Alloc(ReliableEventIndex<TeleportEndNotifyReliable>.Index) is TeleportEndNotifyReliable teleportEndNotifyReliable)
			{
				teleportEndNotifyReliable.RoleEntityId = roleEntity.ID;
				teleportEndNotifyReliable.RequestFrame = world.CommandFrame;
				ReliableEventUtil.ServerSendReliableEvent(world, teleportEndNotifyReliable);
			}
			component.TeleportLogicTriggered = false;
			component.TeleportUITriggered = false;
			component.OnReset();
			roleEntity.RemoveComponent<PendingTeleportComponent, Game>(1);
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3103u, roleEntity.ID);
		}
	}
}
