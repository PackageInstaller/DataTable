using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class XiyouRelicFactory
{
	public static LBXiyouRelic _0024Bsc(XiyouRelicInfo p1, IXiyouGameEnv p2)
	{
		LBXiyouRelic lBXiyouRelic = null;
		return p1._0024yNb() switch
		{
			XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage => new LBXiyouRelicLuckyOpenCardPackage(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPoint => new LBXiyouRelicTriggerEffectOnEnterWayPoint(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnOpenCardPack => new LBXiyouRelicTriggerEffectOnOpenCardPack(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm => new LBXiyouRelicTriggerEffectImm(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithGoldLimit => new LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithCardPackCoinLimit => new LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner => new LBXiyouRelicGrowWithBattleWinAndAttachBufToMonsterRefiner(p1, p2), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_GrowAndFixHpMax => new LBXiyouRelicGrowAndFixHpMax(p1, p2), 
			_ => new LBXiyouRelic(p1, p2), 
		};
	}
}
