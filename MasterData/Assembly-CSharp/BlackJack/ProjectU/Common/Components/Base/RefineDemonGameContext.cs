using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

[Serializable]
public class RefineDemonGameContext
{
	public IGamePlayerYunShanBase m_gamePlayer;

	public int m_entryId;

	public RandomFix64 m_randomFix64;

	public List<int> m_completedConditionalOrdersThisGame;

	public int m_highestScoreInHistory;

	public int m_currentScore;

	public ConfigDataRefineDemonOrderDispatchInfo m_orderDispatchInfo;

	public int m_usedMillSeconds;

	public int m_totalMillSeconds;

	public List<DemonRefiningFurnace> m_furnaces;

	public List<int> m_canReceiveConditionOderPool;

	public List<RefineDemonOrder> m_receivedOrders;

	public RefineDemonOrder m_prepareOrder;

	public bool m_canUseHighFireLevel;

	public List<int> m_randomPeakBuffer;

	public int m_completedRandomOrderCount;

	public int m_completedBonusOrderCount;

	public static RefineDemonGameContext _0024TSc(IGamePlayerYunShanBase p1, int p2, RandomFix64 p3)
	{
		RefineDemonGameContext refineDemonGameContext = new RefineDemonGameContext();
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(p2);
		refineDemonGameContext.m_entryId = p2;
		refineDemonGameContext.m_randomFix64 = p3;
		refineDemonGameContext.m_gamePlayer = p1;
		refineDemonGameContext.m_canReceiveConditionOderPool = p1._0024ghe(p2);
		refineDemonGameContext.m_highestScoreInHistory = p1._0024Ghe(p2);
		refineDemonGameContext.m_currentScore = 0;
		refineDemonGameContext.m_usedMillSeconds = 0;
		refineDemonGameContext.m_totalMillSeconds = configDataRefineDemonEntryInfo.GameTotalSeconds * 1000;
		refineDemonGameContext.m_orderDispatchInfo = p1._0024hhe(p2);
		refineDemonGameContext.m_receivedOrders = new List<RefineDemonOrder>();
		refineDemonGameContext.m_prepareOrder = null;
		refineDemonGameContext.m_furnaces = new List<DemonRefiningFurnace>();
		for (int i = 0; i < 3; i++)
		{
			refineDemonGameContext.m_furnaces.Add(DemonRefiningFurnace._0024NSc(refineDemonGameContext, i));
		}
		if (refineDemonGameContext.m_completedConditionalOrdersThisGame == null)
		{
			refineDemonGameContext.m_completedConditionalOrdersThisGame = new List<int>();
		}
		refineDemonGameContext.m_completedConditionalOrdersThisGame.Clear();
		refineDemonGameContext.m_canUseHighFireLevel = p1._0024Fhe(p2, RefineDemonFireLevel.RefineDemonFireLevel_HighFire);
		refineDemonGameContext.m_randomPeakBuffer = new List<int>();
		return refineDemonGameContext;
	}
}
