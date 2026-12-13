using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public sealed class XiyouRelicFactory
{
	public static LBXiyouRelic _0024Hrc(XiyouRelicInfo _1, IXiyouGameEnv _1)
	{
		LBXiyouRelic lBXiyouRelic = null;
		return _1._0024snb() switch
		{
			XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage => new LBXiyouRelicLuckyOpenCardPackage(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPoint => new LBXiyouRelicTriggerEffectOnEnterWayPoint(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnOpenCardPack => new LBXiyouRelicTriggerEffectOnOpenCardPack(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm => new LBXiyouRelicTriggerEffectImm(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithGoldLimit => new LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnEnterWayPointWithCardPackCoinLimit => new LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner => new LBXiyouRelicGrowWithBattleWinAndAttachBufToMonsterRefiner(_1, _1), 
			XiyouRelicsFuncType.XiyouRelicsFuncType_GrowAndFixHpMax => new LBXiyouRelicGrowAndFixHpMax(_1, _1), 
			_ => new LBXiyouRelic(_1, _1), 
		};
	}
}
