using System.Collections.Generic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OperationsEventModuleData
{
	public Dictionary<int, OperationEventInfo> opEventsInfos = new Dictionary<int, OperationEventInfo>();

	public Dictionary<int, OperationEventData> opEventsDatas = new Dictionary<int, OperationEventData>();

	public OperationsEventModuleData(Dictionary<int, OperationEventInfoPOD> opEventsInfos, Dictionary<int, OperationEventDataPOD> operationEventsDatas)
	{
		foreach (OperationEventInfoPOD value in opEventsInfos.Values)
		{
			UpdateOpEventsInfo(value);
		}
		foreach (OperationEventDataPOD value2 in operationEventsDatas.Values)
		{
			UpdateOpEventsData(value2);
		}
	}

	public void UpdateOpEventsInfo(OperationEventInfoPOD operationEventInfoPOD)
	{
		if (operationEventInfoPOD != null)
		{
			if (opEventsInfos.TryGetValue(operationEventInfoPOD.eventCfgId, out var value))
			{
				value.Sync(operationEventInfoPOD);
				return;
			}
			value = OperationEventInfo.Create(operationEventInfoPOD);
			opEventsInfos.TryAdd(value.eventCfgId, value);
		}
	}

	public void UpdateOpEventsData(OperationEventDataPOD operationEventDataPOD)
	{
		if (operationEventDataPOD != null)
		{
			if (opEventsDatas.TryGetValue(operationEventDataPOD.eventCfgId, out var value))
			{
				value.Sync(operationEventDataPOD);
				return;
			}
			value = OperationEventData.Create(operationEventDataPOD);
			opEventsDatas.TryAdd(value.eventCfgId, value);
		}
	}

	public void Clear()
	{
		opEventsInfos.Clear();
		opEventsDatas.Clear();
	}
}
