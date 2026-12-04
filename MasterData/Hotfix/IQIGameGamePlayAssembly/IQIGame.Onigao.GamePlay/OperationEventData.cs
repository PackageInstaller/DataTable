using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OperationEventData
{
	public int eventCfgId;

	public int dataCfgId;

	public GachaPoolData gachaPoolData;

	public WorldBossData worldBossData;

	public static OperationEventData Create(OperationEventDataPOD opEventDataPOD)
	{
		OperationEventData operationEventData = new OperationEventData();
		operationEventData.Sync(opEventDataPOD);
		return operationEventData;
	}

	public void Sync(OperationEventDataPOD opEventDataPOD)
	{
		eventCfgId = opEventDataPOD.eventCfgId;
		dataCfgId = opEventDataPOD.dataCfgId;
		if (opEventDataPOD.gachaPoolData != null)
		{
			gachaPoolData = GachaPoolData.Create(opEventDataPOD.gachaPoolData);
		}
		if (opEventDataPOD.worldBossData != null)
		{
			worldBossData = WorldBossData.Create(opEventDataPOD.worldBossData);
		}
	}
}
