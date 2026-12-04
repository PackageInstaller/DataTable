using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class BotHostingSystem : ExecuteSystemBase<Meta>, IInitializeSystem, ISystem, IEnterStateSystem
{
	private uint _startFrame;

	private readonly Dictionary<uint, bool> _lastHostedState = new Dictionary<uint, bool>();

	private readonly Dictionary<uint, EConnectionState> _lastConnState = new Dictionary<uint, EConnectionState>();

	public BotHostingSystem()
		: base((IMatcher)null)
	{
	}

	public void Initialize()
	{
		m_Matcher = Matcher<Meta>.AllOf<ReplicatedSessionComponent>();
		_startFrame = 0u;
		_lastHostedState.Clear();
		_lastConnState.Clear();
	}

	public override void Execute()
	{
		base.Execute();
		World world = GetWorld();
		BotHostingComponent singletonComponent = world.GetSingletonComponent<BotHostingComponent>();
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		for (int i = 0; i < entities.Length; i++)
		{
			ReplicatedSessionComponent component = entities[i].GetComponent<ReplicatedSessionComponent, Meta>();
			if (component != null && !component.IsAIPlayer)
			{
				MaybeLogConnState(component.PlayerId, component.ConnectionState);
				TickNormalPlayer(component, world, singletonComponent);
				TickPreCreatePlayer(component, world, singletonComponent);
			}
		}
	}

	private void TickPreCreatePlayer(ReplicatedSessionComponent sessionComponent, World world, BotHostingComponent hostingComponent)
	{
		uint playerId = sessionComponent.PlayerId;
		if (sessionComponent.IsPreCreatePlayerConnected)
		{
			if (hostingComponent.hosted.Contains(playerId))
			{
				sessionComponent.IsPreCreatePlayerConnected = false;
				sessionComponent.IsPreCreatePlayer = false;
				hostingComponent.hosted.Remove(playerId);
				if (BotUtility.GetRoleEntityByByRootPlayerId(world, playerId, out Entity roleEntity))
				{
					(world.GetEntityActor<IBasePawnActor>(roleEntity) as IHost)?.StopHosting();
				}
			}
		}
		else if (!hostingComponent.hosted.Contains(playerId) && world.GetSingletonComponent<DsaSyncBaseComponent>().UnConnectedNormalPlayer.Contains(playerId))
		{
			hostingComponent.hosted.Add(playerId);
			if (BotUtility.GetRoleEntityByByRootPlayerId(world, playerId, out Entity roleEntity2))
			{
				(world.GetEntityActor<IBasePawnActor>(roleEntity2) as IHost)?.StartHosting();
			}
		}
	}

	private void TickNormalPlayer(ReplicatedSessionComponent sessionComponent, World world, BotHostingComponent hostingComponent)
	{
		uint playerId = sessionComponent.PlayerId;
		uint num = math.max(sessionComponent.LastACKF, _startFrame);
		if (hostingComponent.lastFrame.TryGetValue(playerId, out var value))
		{
			num = math.max(num, value);
		}
		float num2 = world.CommandFrameTime - (float)num * world.ConstantCommandFrameInterval;
		hostingComponent.lastFrame[playerId] = num;
		hostingComponent.disconnectedTime[playerId] = num2;
		if (IsDisconnected(world, sessionComponent, num2) || IsKicked(world, playerId, num2))
		{
			hostingComponent.totalHostTime.TryGetValue(playerId, out var value2);
			value2 += world.ConstantCommandFrameInterval;
			hostingComponent.totalHostTime[playerId] = value2;
			if (!hostingComponent.hosted.Contains(playerId))
			{
				hostingComponent.hosted.Add(playerId);
				if (BotUtility.GetRoleEntityByByRootPlayerId(world, playerId, out Entity roleEntity))
				{
					HandleIgnoreAutonomousCompareTag(roleEntity, isAdd: true);
					(world.GetEntityActor<IBasePawnActor>(roleEntity) as IHost)?.StartHosting();
					MaybeLogHostState(world, playerId, hostedNow: true, roleEntity.ID);
				}
				else
				{
					MaybeLogHostState(world, playerId, hostedNow: true, 0u);
				}
			}
		}
		else
		{
			if ((sessionComponent.ConnectionState != EConnectionState.Connected && sessionComponent.ConnectionState != EConnectionState.Acknowledging_Loaded) || !hostingComponent.disconnectedTime.ContainsKey(playerId))
			{
				return;
			}
			hostingComponent.disconnectedTime.Remove(playerId);
			if (hostingComponent.hosted.Contains(playerId))
			{
				hostingComponent.hosted.Remove(playerId);
				hostingComponent.lastFrame[playerId] = world.CommandFrame;
				if (BotUtility.GetRoleEntityByByRootPlayerId(world, playerId, out Entity roleEntity2))
				{
					HandleIgnoreAutonomousCompareTag(roleEntity2, isAdd: false);
					(world.GetEntityActor<IBasePawnActor>(roleEntity2) as IHost)?.StopHosting();
				}
				MaybeLogHostState(world, playerId, hostedNow: false, 0u);
			}
		}
	}

	private bool IsDisconnected(World world, ReplicatedSessionComponent sessionComponent, float disconnectedTime)
	{
		return disconnectedTime >= BotUtility.GetHostTime(world, sessionComponent.PlayerId);
	}

	private bool IsKicked(World world, uint rootPlayerId, float disconnectedTime)
	{
		bool result = false;
		if (disconnectedTime < 1f)
		{
			return result;
		}
		if (BotUtility.GetPlayerEntityByRootPlayerId(world, rootPlayerId, out Entity playerEntity))
		{
			AFKComponent singletonComponent = world.GetSingletonComponent<AFKComponent>();
			if (singletonComponent != null)
			{
				result = singletonComponent.IsKicked(playerEntity.ID);
			}
		}
		return result;
	}

	public void EnterState()
	{
		_startFrame = GetWorld().CommandFrame;
	}

	private void HandleIgnoreAutonomousCompareTag(Entity roleEntity, bool isAdd)
	{
		if (isAdd)
		{
			roleEntity.AddTag(10);
		}
		else
		{
			roleEntity.RemoveTag(10);
		}
	}

	private void MaybeLogHostState(World world, uint playerId, bool hostedNow, uint roleId)
	{
		if (!_lastHostedState.TryGetValue(playerId, out var value) || value != hostedNow)
		{
			_lastHostedState[playerId] = hostedNow;
		}
	}

	private void MaybeLogConnState(uint playerId, EConnectionState state)
	{
		if (!_lastConnState.TryGetValue(playerId, out var value) || value != state)
		{
			_lastConnState[playerId] = state;
		}
	}
}
