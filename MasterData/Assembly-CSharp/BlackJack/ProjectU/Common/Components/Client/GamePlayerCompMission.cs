using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMission : GamePlayerCompMissionBase, IGamePlayerCompMission, IGamePlayerCompMissionBase, IGamePlayerMissionBase, IGamePlayerComp, IGamePlayerMission
{
	private IGamePlayerCompBag _0024xBb;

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
		_0024xBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override GameFunctionType _0024Qtd(MissionType _1)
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
			return base._0024Qtd(_1);
		}
	}

	public DateTime _0024rtd()
	{
		return m_dcBase._0024Xve();
	}

	public void _0024Rtd(int _1)
	{
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			_0024tbe(iLBGamePlayerProcessingMissionBase, null);
		}
	}

	public void _0024std(int _1, int _1, List<BagItem> _1)
	{
		_0024vbe(_1, _1);
		_0024xBb._0024LOd(_1);
	}

	public bool _0024Std(int _1, int _1)
	{
		return m_dcBase._0024Tve(_1, _1);
	}

	public void _0024ttd(int _1, int _1, List<BagItem> _1)
	{
		_0024xBb._0024LOd(_1);
		_0024bYB(_1, _1);
	}

	public void _0024Ttd(MissionType _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = _0024URD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				_0024tbe(iLBGamePlayerProcessingMissionBase, null);
			}
		}
	}

	public void _0024utd(int _1, bool _1, List<BagItem> _1)
	{
		_0024zyB(_1, _1);
		_0024xBb._0024LOd(_1);
	}

	public int _0024Utd()
	{
		return m_dcBase._0024BVe();
	}

	public void _0024vtd(bool _1, List<BagItem> _1)
	{
		if (_1)
		{
			int lostDayCount = m_compBasicCtxBase._0024BED().LostDayCount;
			ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Crystal, -1 * configDataLostRewardRetrievalInfo.PayCount, GameFunctionType.GameFunctionType_LostRewardRetrieval);
		}
		m_compBasicCtxBase._0024XeD(_1);
		_0024xBb._0024LOd(_1, GameFunctionType.GameFunctionType_LostRewardRetrieval);
	}

	public IEnumerable<int> _0024Vtd(bool _1)
	{
		List<int> list = new List<int>();
		int lostDayCount = m_compBasicCtxBase._0024BED().LostDayCount;
		ConfigDataLostRewardRetrievalInfo configDataLostRewardRetrievalInfo = ConfigDataLoader.Instance.GetConfigDataLostRewardRetrievalInfo(lostDayCount);
		if (configDataLostRewardRetrievalInfo == null)
		{
			return list;
		}
		int item = (_1 ? configDataLostRewardRetrievalInfo.PaidReward : configDataLostRewardRetrievalInfo.CommonItemReward);
		list.Add(item);
		if (!_1)
		{
			list.Add(_0024gYB(lostDayCount));
		}
		return list;
	}

	public int _0024wtd()
	{
		return m_dcBase._0024EVe();
	}

	public bool _0024Wtd(int _1)
	{
		return m_dcBase._0024gVe(_1);
	}

	public void _0024xtd(List<int> _1, List<BagItem> _1)
	{
		_0024xBb._0024LOd(_1);
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			m_dcBase._0024GVe(item);
		}
	}
}
