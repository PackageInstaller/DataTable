using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMission : GamePlayerCompMissionBase, IGamePlayerCompMission, IGamePlayerCompMissionBase, IGamePlayerMissionBase, IGamePlayerComp, IGamePlayerMission
{
	private IGamePlayerCompBag _0024TDb;

	public GamePlayerCompMission(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024TDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override GameFunctionType _0024Ayd(MissionType _1)
	{
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
		switch (_1)
		{
		case MissionType.MissionType_BattlePassDaily:
		case MissionType.MissionType_BattlePassWeekly:
		case MissionType.MissionType_BattlePass:
			return GameFunctionType.GameFunctionType_BattlePass;
		case MissionType.MissionType_ShilipoGame:
			return GameFunctionType.GameFunctionType_ShilipoMiniGame;
		default:
			return base._0024Ayd(_1);
		}
	}

	public DateTime _0024byd()
	{
		return m_dcBase._0024gcE();
	}

	public void _0024Byd(int _1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024fHe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	public void _0024cyd(int _1, int _1, List<BagItem> _1)
	{
		_0024hHe(_1, _1);
		_0024TDb._0024Ptd(_1);
	}

	public bool _0024Cyd(int _1, int _1)
	{
		return m_dcBase._0024ccE(_1, _1);
	}

	public void _0024dyd(int _1, int _1, List<BagItem> _1)
	{
		_0024TDb._0024Ptd(_1);
		_0024abc(_1, _1);
	}

	public void _0024Dyd(MissionType _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024mxD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				_0024fHe(iLBGamePlayerProcessingMissionBase, null);
			}
		}
	}

	public void _0024eyd(int _1, bool _1, List<BagItem> _1)
	{
		_0024yAc(_1, _1);
		_0024TDb._0024Ptd(_1);
	}

	public int _0024Eyd()
	{
		return m_dcBase._0024kcE();
	}

	public void _0024fyd(bool _1, List<BagItem> _1)
	{
		if (_1)
		{
			int lostDayCount = m_compBasicCtxBase._0024aJD().LostDayCount;
			ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Crystal, -1 * configDataLostRewardRetrievalInfo.PayCount, GameFunctionType.GameFunctionType_LostRewardRetrieval);
		}
		m_compBasicCtxBase._0024wjD(_1);
		_0024TDb._0024Ptd(_1, GameFunctionType.GameFunctionType_LostRewardRetrieval);
	}

	public IEnumerable<int> _0024Fyd(bool _1)
	{
		List<int> list = new List<int>();
		int lostDayCount = m_compBasicCtxBase._0024aJD().LostDayCount;
		ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
		if (configDataLostRewardRetrievalInfo == null)
		{
			return list;
		}
		int item = (_1 ? configDataLostRewardRetrievalInfo.PaidReward : configDataLostRewardRetrievalInfo.CommonItemReward);
		list.Add(item);
		if (!_1)
		{
			list.Add(_0024fbc(lostDayCount));
		}
		return list;
	}

	public int _0024gyd()
	{
		return m_dcBase._0024ncE();
	}

	public bool _0024Gyd(int _1)
	{
		return m_dcBase._0024OcE(_1);
	}

	public void _0024hyd(List<int> _1, List<BagItem> _1)
	{
		_0024TDb._0024Ptd(_1);
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			m_dcBase._0024pcE(item);
		}
	}
}
