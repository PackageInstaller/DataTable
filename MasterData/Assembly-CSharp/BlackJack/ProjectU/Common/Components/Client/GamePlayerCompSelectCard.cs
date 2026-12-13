using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSelectCard(IGamePlayerCompOwner _1) : GamePlayerCompSelectCardBase(_1), IGamePlayerCompSelectCard, IGamePlayerCompSelectCardBase, IGamePlayerSelectCardBase, IGamePlayerComp, IGamePlayerSelectedCard
{
	private List<SelectedCardUnit> _0024fEb = new List<SelectedCardUnit>();

	private Dictionary<int, SelectedPoolStatistics> _0024FEb = new Dictionary<int, SelectedPoolStatistics>();

	public void _0024XZd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		base._0024Nle(_1, _1, _1, _1, _1);
		m_dcBase.SetGuaranteeTimesInfo(_1);
	}

	public void _0024yZd(int _1, IReadOnlyList<int> _1)
	{
		_0024ufc(_1, _1);
	}

	public void _0024YZd(int _1)
	{
		if (_0024qfc(_1) != null)
		{
			_0024Ufc(_1);
		}
	}

	public void _0024zZd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1)
	{
		_0024fEb.AddRange(_1);
		_0024FEb = _1;
	}

	public int _0024ZZd(int _1, bool _1)
	{
		return m_dcBase.GetSelectedTimes(_1, _1);
	}

	public List<SelectedCardUnit> _0024aaD()
	{
		return _0024fEb;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024AaD()
	{
		return _0024FEb;
	}

	public CardGuaranteeTimesInfo _0024baD(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		return m_dcBase.GetCardGuaranteeTimesInfo(configDataCardPoolInfo.CardGuaranteeTimesId);
	}

	public int _0024BaD(int _1)
	{
		return m_dcBase.GetCardPoolInfo(_1)?.NoExchangeSelectTimesInCurOpen ?? 0;
	}

	public int _0024caD(int _1)
	{
		return m_dcBase.GetExchangeRewardTimes(_1);
	}

	public void _0024CaD(int _1)
	{
		_0024tfc(_1);
	}
}
