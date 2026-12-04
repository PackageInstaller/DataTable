using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class OpEventGachaPoolModule : Singleton<OpEventGachaPoolModule>, CNetOpEventGachaPool, INetClientModule, IOperationsEventSub
{
	public OperateEventsType type => OperateEventsType.GachaPoolEvent;

	public static CNetOpEventGachaPool NetCore => Singleton<OpEventGachaPoolModule>.Instance;

	private OpEventGachaPoolModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
	}

	public void NotifyAllEventStatus()
	{
	}

	public void NotifyOperationsEventData()
	{
	}

	public void UpdateOpEvents(OperationEventDataPOD pod)
	{
		if (pod != null)
		{
			GameDataCenter.PlayerData.operationsEvent.UpdateOpEventsData(pod);
		}
	}

	public void UpdateAwards(int operationsDataCid, int awardsId)
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationsDataCid, out var opEventData))
		{
			opEventData.gachaPoolData.UpdateReward(awardsId);
		}
	}

	public string GetActivityName(int operationsDataCid)
	{
		return TableCenter.gachaPoolEvent.Get(operationsDataCid).Name;
	}

	public string GetActivityPrefabPath(int operationsDataCid)
	{
		return TableCenter.gachaPoolEvent.Get(operationsDataCid).Prefab_fullPath;
	}

	public OpEventGachaPollCost GetDrawCost(int operationEventId)
	{
		OpEventGachaPollCost result = new OpEventGachaPollCost(0, 0);
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationEventId, out var opEventData))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
			int count = opEventData.gachaPoolData.getAwards.Count;
			if (opEventData.gachaPoolData.isRefresh)
			{
				count = opEventData.gachaPoolData.getRefreshAwards.Count;
			}
			if (count < cfgGachaPoolEvent.Rewards.Count)
			{
				int num = count;
				if (cfgGachaPoolEvent.CostItem.Count > 0 && num < cfgGachaPoolEvent.CostItem.Count && num < cfgGachaPoolEvent.CostNum.Count)
				{
					result.ItemId = cfgGachaPoolEvent.CostItem.get_Item(num);
					result.num = cfgGachaPoolEvent.CostNum.get_Item(num);
				}
				else
				{
					result.ItemId = 3;
					result.num = cfgGachaPoolEvent.CostPayPoint.get_Item(num);
				}
			}
		}
		return result;
	}

	public OpEventGachaPollCost GetNextRoundCost(int operationEventId)
	{
		OpEventGachaPollCost result = new OpEventGachaPollCost(0, 0);
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationEventId, out var opEventData))
		{
			CfgGachaPoolEvent cfgGachaPoolEvent = TableCenter.gachaPoolEvent.Get(opEventData.dataCfgId);
			result.ItemId = 3;
			result.num = cfgGachaPoolEvent.RefreshPayPoint;
		}
		return result;
	}

	public bool IsRefresh(int operationEventId)
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationEventId, out var opEventData))
		{
			return opEventData.gachaPoolData.isRefresh;
		}
		return false;
	}

	public bool IsComplete(int operationEventId, int gachaPollId)
	{
		if (Singleton<OperationsEventModule>.Instance.TryGetOperationEventData(operationEventId, out var opEventData))
		{
			if (opEventData.gachaPoolData.isRefresh)
			{
				return opEventData.gachaPoolData.getRefreshAwards.Contains(gachaPollId);
			}
			return opEventData.gachaPoolData.getAwards.Contains(gachaPollId);
		}
		return false;
	}

	public void ClearModule()
	{
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
