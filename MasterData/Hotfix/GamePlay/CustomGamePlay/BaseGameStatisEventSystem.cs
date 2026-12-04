#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class BaseGameStatisEventSystem : SystemBase, IPostExecuteSystem, ISystem, IInitializeSystem, ICleanupSystem
{
	private GameStatisEventComponent gameEventComponent;

	private GameStaticsDetailComponent _gameStaticsDetailComp;

	private uint AsyncInterval = 300u;

	private uint nextAsyncFrame;

	public void Initialize()
	{
		gameEventComponent = GetWorld().GetSingletonComponent<GameStatisEventComponent>();
		_gameStaticsDetailComp = GetWorld().GetSingletonComponent<GameStaticsDetailComponent>();
		int num = 26;
		for (int i = 0; i < num; i++)
		{
			gameEventComponent.ProcessEventList[i] = new List<IGameEventHandler>();
		}
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<uint>(5100u, OnPlayerQuit);
		service.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(9997u, OnMatchPhaseChanged);
		GameConst gameConst = GetWorld().GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst.Get(91014);
		if (gameConst != null)
		{
			AsyncInterval = (uint)gameConst.IntData;
		}
	}

	public void Cleanup()
	{
		IMessageSystem service = GetWorld().GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<uint>(5100u, OnPlayerQuit);
		service.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(9997u, OnMatchPhaseChanged);
	}

	public void PostExecute()
	{
		if (!GetWorld().IsStandalone && CanProcessStatistics())
		{
			ProcessStatisticsEvents();
			ClearEvents();
			TryNotifyStatisticData();
		}
	}

	private void TryNotifyStatisticData()
	{
		if (AsyncInterval == 0)
		{
			return;
		}
		World world = GetWorld();
		uint commandFrame = world.CommandFrame;
		if (commandFrame <= nextAsyncFrame)
		{
			return;
		}
		nextAsyncFrame = AsyncInterval + commandFrame;
		if (!(ReliableMsgManager.Alloc(ReliableEventIndex<RoleStatisticDataS2CReliableMsg>.Index) is RoleStatisticDataS2CReliableMsg roleStatisticDataS2CReliableMsg))
		{
			return;
		}
		roleStatisticDataS2CReliableMsg.EntityLst.Clear();
		roleStatisticDataS2CReliableMsg.RoleStatisticLst.Clear();
		IAllOfMatcher matcher = Matcher.AllOf(ComponentIndex<Game, GameStatisticDataComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetGroup(matcher)
			.GetEntities();
		foreach (Entity entity in entities)
		{
			GameStatisticDataComponent component = entity.GetComponent<GameStatisticDataComponent, Game>();
			if (component.LastLstVersion != component.StatisList.Version)
			{
				roleStatisticDataS2CReliableMsg.EntityLst.Add(entity.ID);
				roleStatisticDataS2CReliableMsg.RoleStatisticLst.AddRange(component.StatisList);
				component.LastLstVersion = component.StatisList.Version;
			}
		}
		if (roleStatisticDataS2CReliableMsg.EntityLst.Count > 0)
		{
			ReliableEventUtil.ServerSendReliableEvent(GetWorld(), roleStatisticDataS2CReliableMsg);
		}
		else
		{
			ReliableEventUtil.ReleaseReliableEvent(roleStatisticDataS2CReliableMsg);
		}
	}

	protected virtual void ProcessStatisticsEvents()
	{
		World world = GetWorld();
		List<IGameEventHandler> healEvents = gameEventComponent.ProcessEventList[16];
		HealGameEvent.PostProcessHeal(world, _gameStaticsDetailComp, healEvents);
		List<IGameEventHandler> damageEvents = gameEventComponent.ProcessEventList[2];
		GameDamageEvent.PostProcessDamage(world, _gameStaticsDetailComp, damageEvents);
		List<IGameEventHandler> killStatisEvents = gameEventComponent.ProcessEventList[1];
		KillStatisEvent.PostProcessKill(world, _gameStaticsDetailComp, killStatisEvents);
		for (int i = 0; i < gameEventComponent.ProcessEventList.Length; i++)
		{
			List<IGameEventHandler> list = gameEventComponent.ProcessEventList[i];
			if (i != 2 && i != 1 && i != 16)
			{
				for (int j = 0; j < list.Count; j++)
				{
					list[j].ProcessEvent(world, _gameStaticsDetailComp);
				}
			}
		}
	}

	protected virtual bool CanProcessStatistics()
	{
		return true;
	}

	protected virtual void ClearEvents()
	{
		gameEventComponent.OnReset();
	}

	protected virtual void OnPlayerQuit(uint playerEntityID)
	{
		Log.Publish($"OnPlayerQuit :  {playerEntityID} ");
		RoleStatisDetail roleStatisDetail = _gameStaticsDetailComp.TryGetRoleStatisDetail(playerEntityID);
		AliveHurtCountInfo aliveHurtCountInfo = _gameStaticsDetailComp.TryGetAliveHurtCountInfo(playerEntityID);
		AnalyticAliveHurtStatistics(roleStatisDetail, aliveHurtCountInfo);
	}

	protected virtual void OnMatchPhaseChanged(EGameMatchPhase newValue, EGameMatchPhase oldValue)
	{
		if (newValue != EGameMatchPhase.kMatchPhaseGameOver)
		{
			return;
		}
		Log.Publish($"OnMatchPhaseChanged : kMatchPhaseGameOver -> {_gameStaticsDetailComp.RoleHurtCountDict.Count} ");
		foreach (KeyValuePair<uint, AliveHurtCountInfo> item in _gameStaticsDetailComp.RoleHurtCountDict)
		{
			RoleStatisDetail roleStatisDetail = _gameStaticsDetailComp.TryGetRoleStatisDetail(item.Key);
			AnalyticAliveHurtStatistics(roleStatisDetail, item.Value);
		}
	}

	private void AnalyticAliveHurtStatistics(RoleStatisDetail roleStatisDetail, AliveHurtCountInfo aliveHurtCountInfo)
	{
		aliveHurtCountInfo.SaveToRoleStatisDetail(GetWorld(), roleStatisDetail, isGameEnd: true);
		aliveHurtCountInfo.OnReset();
	}
}
