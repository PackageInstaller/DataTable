using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OperationEventInfo
{
	public int eventCfgId;

	public int dataCfgId;

	public OperationEventStatus status;

	public DateTime startTime;

	public DateTime endTime;

	public DateTime closeTime;

	public string extJsonData;

	public string eventUid;

	public int totalOpenCount;

	public CentralWorldBossData centralWorldBossData;

	public CfgOperateEvents cfgInfo => TableCenter.operateEvents.Get(eventCfgId);

	public bool IsOpen()
	{
		CfgOperateEvents cfgOperateEvents = TableCenter.operateEvents.Get(eventCfgId);
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(cfgOperateEvents.FunctionType))
		{
			return false;
		}
		if (status == OperationEventStatus.STARTED || status == OperationEventStatus.END)
		{
			return true;
		}
		return false;
	}

	public static OperationEventInfo Create(OperationEventInfoPOD opEventInfoPOD)
	{
		OperationEventInfo operationEventInfo = new OperationEventInfo();
		operationEventInfo.Sync(opEventInfoPOD);
		return operationEventInfo;
	}

	public void Sync(OperationEventInfoPOD opEventInfoPOD)
	{
		eventCfgId = opEventInfoPOD.eventCfgId;
		dataCfgId = opEventInfoPOD.dataCfgId;
		status = opEventInfoPOD.status;
		startTime = Singleton<GameServerModule>.Instance.GetDateTime(opEventInfoPOD.startTime.SecToMilliTimestamp());
		endTime = Singleton<GameServerModule>.Instance.GetDateTime(opEventInfoPOD.endTime.SecToMilliTimestamp());
		closeTime = Singleton<GameServerModule>.Instance.GetDateTime(opEventInfoPOD.closeTime.SecToMilliTimestamp());
		extJsonData = opEventInfoPOD.extJsonData;
		eventUid = opEventInfoPOD.eventUid;
		totalOpenCount = opEventInfoPOD.totalOpenCount;
		if (opEventInfoPOD.centralWorldBossPOD != null)
		{
			centralWorldBossData = CentralWorldBossData.Create(opEventInfoPOD.centralWorldBossPOD);
		}
	}
}
