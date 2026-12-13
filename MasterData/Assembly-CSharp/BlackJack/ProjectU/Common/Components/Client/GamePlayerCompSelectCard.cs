using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSelectCard(IGamePlayerCompOwner _1) : GamePlayerCompSelectCardBase(_1), IGamePlayerCompSelectCard, IGamePlayerCompSelectCardBase, IGamePlayerSelectCardBase, IGamePlayerComp, IGamePlayerSelectedCard
{
	private List<SelectedCardUnit> _0024ICb = new List<SelectedCardUnit>();

	private Dictionary<int, SelectedPoolStatistics> _0024jCb = new Dictionary<int, SelectedPoolStatistics>();

	public void _0024Nvd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		base._0024Bfe(_1, _1, _1, _1, _1);
		m_dcBase.SetGuaranteeTimesInfo(_1);
	}

	public void _0024ovd(int _1, IReadOnlyList<int> _1)
	{
		_0024UCc(_1, _1);
	}

	public void _0024Ovd(int _1)
	{
		if (_0024QCc(_1) != null)
		{
			_0024vCc(_1);
		}
	}

	public void _0024pvd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1)
	{
		_0024ICb.AddRange(_1);
		_0024jCb = _1;
	}

	public int _0024Pvd(int _1, bool _1)
	{
		return m_dcBase.GetSelectedTimes(_1, _1);
	}

	public List<SelectedCardUnit> _0024qvd()
	{
		return _0024ICb;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024Qvd()
	{
		return _0024jCb;
	}

	public CardGuaranteeTimesInfo _0024rvd(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		return m_dcBase.GetCardGuaranteeTimesInfo(configDataCardPoolInfo.CardGuaranteeTimesId);
	}

	public int _0024Rvd(int _1)
	{
		return m_dcBase.GetCardPoolInfo(_1)?.NoExchangeSelectTimesInCurOpen ?? 0;
	}

	public int _0024svd(int _1)
	{
		return m_dcBase.GetExchangeRewardTimes(_1);
	}

	public void _0024Svd(int _1)
	{
		_0024TCc(_1);
	}
}
