using CfgTable;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public interface IOperationsEventSub
{
	OperateEventsType type { get; }

	void InitModule(PlayerPOD playerPOD);

	void NotifyAllEventStatus();

	void NotifyOperationsEventData();

	string GetActivityName(int operationsDataCid)
	{
		return string.Empty;
	}

	string GetActivityPrefabPath(int operationsDataCid)
	{
		return string.Empty;
	}

	void ClearModule();
}
