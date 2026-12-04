using CSnap.Core;

namespace CustomGamePlay;

public static class ChainLightningUtils
{
	public static void CreateChainLightning(World world, FChainLightningModelInitParam chainLightningModelInitParam)
	{
		if (world.IsRunningClient())
		{
			CreateChainLightning_Client(world, chainLightningModelInitParam);
		}
		else if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			CreateChainLightning_Server(world, chainLightningModelInitParam);
		}
	}

	private static void CreateChainLightning_Client(World world, FChainLightningModelInitParam chainLightningModelInitParam)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateChainLightningRequest>.Index) is SendCreateChainLightningRequest sendCreateChainLightningRequest)
		{
			sendCreateChainLightningRequest.FChainLightningModelInitParam = chainLightningModelInitParam;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateChainLightningRequest);
		}
	}

	private static void CreateChainLightning_Server(World world, FChainLightningModelInitParam chainLightningModelInitParam)
	{
		if (world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbChainLightningConfig.DataMap.ContainsKey(chainLightningModelInitParam.ChainLightningId))
		{
			ChainLightning oneObject = CommonObjectPool.Instance().GetOneObject<ChainLightning>();
			oneObject.Init(world, chainLightningModelInitParam);
			world.GetSingletonComponent<ChainLightningComponent>().ChainLightnings.Add(oneObject);
		}
	}
}
