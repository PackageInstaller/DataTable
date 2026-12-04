#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;

namespace CSnap.Client;

public class ClientKillStreakWindowSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, ICleanupSystem
{
	public ClientKillStreakWindowSystem()
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, PlayerKillStreakComponent>.value).AnyOfTags(3).NoneOfTags(4))
	{
	}

	public void Initialize()
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		if (service == null)
		{
			Log.Error("messageService==null when ClientKillStreakWindowSystem AddListener return");
			return;
		}
		service.AddListenerCB<uint>(9003u, OnRoleEntityRespawn);
		Signals.Get<InGameKillBroadCastSignal>().AddListener(OnKillBroadcastSignal);
	}

	public void Cleanup()
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		if (service != null)
		{
			service.RemoveListenerCB<uint>(9003u, OnRoleEntityRespawn);
			Signals.Get<InGameKillBroadCastSignal>().RemoveListener(OnKillBroadcastSignal);
		}
	}

	protected override void Execute(Entity entity)
	{
		PlayerKillStreakComponent component = entity.GetComponent<PlayerKillStreakComponent>();
		if (component.EndFrame != 0)
		{
			World world = GetWorld();
			if (world.CommandFrame > component.EndFrame)
			{
				DispatchRunningKillSignals(world, entity.ID, 0u);
			}
		}
	}

	private void OnRoleEntityRespawn(uint roleEntityId)
	{
		World world = GetWorld();
		Entity entity = world.GetEntity(roleEntityId);
		if (entity != null)
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				DispatchRunningKillSignals(world, component.PlayerEntityId, 0u);
			}
		}
	}

	private void OnKillBroadcastSignal(DeathInfoReliableMsg notify)
	{
		if (notify.KillerPlayerEntity != 0)
		{
			DispatchRunningKillSignals(GetWorld(), notify.KillerPlayerEntity, notify.KillerStreak, notify.RequestFrame);
		}
	}

	public void DispatchRunningKillSignals(World world, uint playerEntityId, uint num, uint frame = 0u)
	{
		PawnUtil.FreshKillStreakInfo(world, playerEntityId, num, frame);
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent != null && singletonComponent.LocalPlayerEntityId == playerEntityId)
		{
			Signals.Get<RunningKillNotifySignal>().Dispatch(playerEntityId);
		}
	}
}
