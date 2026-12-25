using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMission : GamePlayerCompMissionBase, IGamePlayerCompMission, IGamePlayerCompMissionBase, IGamePlayerMissionBase, IGamePlayerComp, IGamePlayerMission
{
	private IGamePlayerCompBag _0024reb;

	public GamePlayerCompMission(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024reb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override GameFunctionType _0024Czd(MissionType p1)
	{
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
		switch (p1)
		{
		case MissionType.MissionType_BattlePassDaily:
		case MissionType.MissionType_BattlePassWeekly:
		case MissionType.MissionType_BattlePass:
			return GameFunctionType.GameFunctionType_BattlePass;
		case MissionType.MissionType_ShilipoGame:
			return GameFunctionType.GameFunctionType_ShilipoMiniGame;
		default:
			return base._0024Czd(p1);
		}
	}

	public DateTime _0024dzd()
	{
		return m_dcBase._0024WdE();
	}

	public void _0024Dzd(int p1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(p1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024uIe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	public void _0024ezd(int p1, int p2, List<BagItem> p3)
	{
		_0024wIe(p1, p2);
		_0024reb._0024Rud(p3);
	}

	public bool _0024Ezd(int p1, int p2)
	{
		return m_dcBase._0024SdE(p1, p2);
	}

	public void _0024fzd(int p1, int p2, List<BagItem> p3)
	{
		_0024reb._0024Rud(p3);
		_0024oBc(p1, p2);
	}

	public void _0024Fzd(MissionType p1, List<int> p2)
	{
		foreach (int item in p2)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024oyD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				_0024uIe(iLBGamePlayerProcessingMissionBase, null);
			}
		}
	}

	public void _0024gzd(int p1, bool p2, List<BagItem> p3)
	{
		_0024mBc(p1, p2);
		_0024reb._0024Rud(p3);
	}

	public int _0024Gzd()
	{
		return m_dcBase._0024ADE();
	}

	public void _0024hzd(bool p1, List<BagItem> p2)
	{
		if (p1)
		{
			int lostDayCount = m_compBasicCtxBase._0024cKD().LostDayCount;
			ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Crystal, -1 * configDataLostRewardRetrievalInfo.PayCount, GameFunctionType.GameFunctionType_LostRewardRetrieval);
		}
		m_compBasicCtxBase._0024ykD(p1);
		_0024reb._0024Rud(p2, GameFunctionType.GameFunctionType_LostRewardRetrieval);
	}

	public IEnumerable<int> _0024Hzd(bool p1)
	{
		List<int> list = new List<int>();
		int lostDayCount = m_compBasicCtxBase._0024cKD().LostDayCount;
		ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
		if (configDataLostRewardRetrievalInfo == null)
		{
			return list;
		}
		int item = (p1 ? configDataLostRewardRetrievalInfo.PaidReward : configDataLostRewardRetrievalInfo.CommonItemReward);
		list.Add(item);
		if (!p1)
		{
			list.Add(_0024tBc(lostDayCount));
		}
		return list;
	}

	public int _0024izd()
	{
		return m_dcBase._0024DDE();
	}

	public bool _0024Izd(int p1)
	{
		return m_dcBase._0024fDE(p1);
	}

	public void _0024jzd(List<int> p1, List<BagItem> p2)
	{
		_0024reb._0024Rud(p2);
		if (p1 == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			m_dcBase._0024FDE(item);
		}
	}
}
