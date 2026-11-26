using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Task;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.CommonAction;

public class FallStepTransportAction : BaseCommonAction
{
	protected override void OnExecute()
	{
		FallStepTransportData fallStepTransportData = GetConfigData<FallStepTransportData>();
		if (fallStepTransportData == null)
		{
			MJLog.LogError("[FallStepTransportAction] actionData 为空", ELogModule.CommonAction);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		uint transportPointId = GetTransportPointId(fallStepTransportData);
		if (transportPointId == 0)
		{
			MJLog.LogError("[FallStepTransportAction] 获取传送点ID失败", ELogModule.CommonAction);
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.World)
		{
			WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		}
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		CSWorldMapPointTransport cSWorldMapPointTransport = ProtoFactory.Get<CSWorldMapPointTransport>();
		cSWorldMapPointTransport.pointId = transportPointId;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldPoint, cSWorldMapPointTransport);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EWorldItemFallStepTransport);
		WorldAdapter.ShowBlackMaskPro(0.2f, 2f, 1.5f, forbidInput: false);
		SetStatus(ECommonActionStatus.Success);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnStop()
	{
	}

	private uint GetTransportPointId(FallStepTransportData data)
	{
		if (data.useTaskConfigPoint)
		{
			int taskId = AzurWorld.DungeonMgr?.GetCurrentDungeonTaskId() ?? 0;
			return (uint)TryGetTaskStaticTransferPoint(taskId);
		}
		return (uint)data.pointId;
	}

	private int TryGetTaskStaticTransferPoint(int taskId)
	{
		if (taskId <= 0)
		{
			return 0;
		}
		TaskActiveMetadata taskActiveMetadata = AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId);
		if (taskActiveMetadata == null || taskActiveMetadata.otherData == null || taskActiveMetadata.otherData.Count == 0)
		{
			return 0;
		}
		List<int> taskExecuteNodeIdList = AzurWorld.TaskMgr.GetTaskExecuteNodeIdList(taskId);
		if (taskExecuteNodeIdList == null || taskExecuteNodeIdList.Count == 0)
		{
			return 0;
		}
		foreach (TaskNodeStaticBaseData otherDatum in taskActiveMetadata.otherData)
		{
			if (otherDatum.dataStaticType != 540020 || !(otherDatum is TaskNodeTransposData { taskKeepList: not null } taskNodeTransposData))
			{
				continue;
			}
			foreach (int taskKeep in taskNodeTransposData.taskKeepList)
			{
				if (taskExecuteNodeIdList.Contains(taskKeep))
				{
					return taskNodeTransposData.transPoint;
				}
			}
		}
		return 0;
	}
}
