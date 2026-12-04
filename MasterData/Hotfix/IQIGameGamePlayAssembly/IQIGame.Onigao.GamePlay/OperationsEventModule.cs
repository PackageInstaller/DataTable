using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OperationsEventModule : Singleton<OperationsEventModule>, CNetOperationsEvent, INetClientModule
{
	private Dictionary<int, IOperationsEventSub> _subEventModules = new Dictionary<int, IOperationsEventSub>();

	private OperationsEventModuleData _operationsEventModuleData => GameDataCenter.PlayerData?.operationsEvent;

	public static CNetOperationsEvent NetCore => Singleton<OperationsEventModule>.Instance;

	private OperationsEventModule()
	{
		RegisterSubEventModule(Singleton<OpEventGachaPoolModule>.Instance);
		RegisterSubEventModule(Singleton<OpEventDailySignInModule>.Instance);
		RegisterSubEventModule(Singleton<OpEventWorldBossModule>.Instance);
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.operationsEvent = new OperationsEventModuleData(playerPOD.opEventsInfos, playerPOD.opEventsDatas);
		foreach (IOperationsEventSub value in _subEventModules.Values)
		{
			value.InitModule(playerPOD);
		}
	}

	private void RegisterSubEventModule(IOperationsEventSub subEventModule)
	{
		_subEventModules.TryAdd((int)subEventModule.type, subEventModule);
	}

	public void ClearModule()
	{
		foreach (IOperationsEventSub value in _subEventModules.Values)
		{
			value.ClearModule();
		}
		_operationsEventModuleData.Clear();
	}

	public bool CheckOperationsEventIsOpen(int eventCfgId)
	{
		if (_operationsEventModuleData.opEventsInfos.TryGetValue(eventCfgId, out var value))
		{
			return value.IsOpen();
		}
		return false;
	}

	public bool TryGetOperationEventInfo(int operationsEventID, out OperationEventInfo opInfo)
	{
		return _operationsEventModuleData.opEventsInfos.TryGetValue(operationsEventID, out opInfo);
	}

	public bool TryGetOperationEventData(int operationsEventID, out OperationEventData opEventData)
	{
		return _operationsEventModuleData.opEventsDatas.TryGetValue(operationsEventID, out opEventData);
	}

	public string GetOperationsEventName(int eventCid)
	{
		if (TryGetOperationEventInfo(eventCid, out var opInfo))
		{
			CfgOperateEvents cfgOperateEvents = TableCenter.operateEvents.Get(opInfo.eventCfgId);
			if (_subEventModules.TryGetValue(cfgOperateEvents.Type, out var value))
			{
				return value.GetActivityName(opInfo.dataCfgId);
			}
		}
		return string.Empty;
	}

	public string GetOperationsEventPrefabPath(int eventCid)
	{
		if (TryGetOperationEventInfo(eventCid, out var opInfo))
		{
			CfgOperateEvents cfgOperateEvents = TableCenter.operateEvents.Get(opInfo.eventCfgId);
			if (_subEventModules.TryGetValue(cfgOperateEvents.Type, out var value))
			{
				return value.GetActivityPrefabPath(opInfo.dataCfgId);
			}
		}
		return string.Empty;
	}

	public void GetAllOpenOperationsInfos(List<int> openInfos, OperateEventsFunctionEntry entry)
	{
		openInfos.Clear();
		foreach (OperationEventInfo value in _operationsEventModuleData.opEventsInfos.Values)
		{
			if (value.IsOpen() && value.cfgInfo.FunctionButton == (int)entry)
			{
				openInfos.Add(value.eventCfgId);
			}
		}
	}

	public bool IsHaveOpenOperationsEvent(OperateEventsFunctionEntry entry)
	{
		foreach (OperationEventInfo value in _operationsEventModuleData.opEventsInfos.Values)
		{
			if (value.IsOpen() && value.cfgInfo.FunctionButton == (int)entry)
			{
				return true;
			}
		}
		return false;
	}

	void CNetOperationsEvent.SC_notifyAllEventStatus(ISession session, List<OperationEventInfoPOD> list)
	{
		foreach (OperationEventInfoPOD item in list)
		{
			_operationsEventModuleData.UpdateOpEventsInfo(item);
			CfgOperateEvents cfgOperateEvents = TableCenter.operateEvents.Get(item.eventCfgId);
			if (_subEventModules.TryGetValue(cfgOperateEvents.Type, out var value))
			{
				value.NotifyAllEventStatus();
			}
			MsgDispatcher.Broadcast(MsgEventType.UpdateOperationsEvent, item.eventCfgId);
		}
	}

	void CNetOperationsEvent.SC_notifyOperationsEventData(ISession session, OperationEventDataPOD pod)
	{
		_operationsEventModuleData.UpdateOpEventsData(pod);
		CfgOperateEvents cfgOperateEvents = TableCenter.operateEvents.Get(pod.eventCfgId);
		if (_subEventModules.TryGetValue(cfgOperateEvents.Type, out var value))
		{
			value.NotifyOperationsEventData();
		}
		MsgDispatcher.Broadcast(MsgEventType.UpdateOperationsEventData, pod.eventCfgId);
	}

	ISession CNetOperationsEvent.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
