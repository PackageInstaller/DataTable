using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSelectCard(IGamePlayerCompOwner p1) : GamePlayerCompSelectCardBase(p1), IGamePlayerCompSelectCard, IGamePlayerCompSelectCardBase, IGamePlayerSelectCardBase, IGamePlayerComp, IGamePlayerSelectedCard
{
	private List<SelectedCardUnit> _0024Cfb = new List<SelectedCardUnit>();

	private Dictionary<int, SelectedPoolStatistics> _0024dfb = new Dictionary<int, SelectedPoolStatistics>();

	public void _0024ZAD(int p1, bool p2, List<int> p3, CardGuaranteeTimesInfo p4, DateTime p5, SelectCardCostTypeResult p6)
	{
		base._0024CMe(p1, p2, p3, p5, p6);
		m_dcBase.SetGuaranteeTimesInfo(p4);
	}

	public void _0024abD(int p1, IReadOnlyList<int> p2)
	{
		_0024igc(p1, p2);
	}

	public void _0024AbD(int p1)
	{
		if (_0024egc(p1) != null)
		{
			_0024Igc(p1);
		}
	}

	public void _0024bbD(int p1, List<SelectedCardUnit> p2, Dictionary<int, SelectedPoolStatistics> p3)
	{
		_0024Cfb.AddRange(p2);
		_0024dfb = p3;
	}

	public int _0024BbD(int p1, bool p2)
	{
		return m_dcBase.GetSelectedTimes(p1, p2);
	}

	public List<SelectedCardUnit> _0024cbD()
	{
		return _0024Cfb;
	}

	public Dictionary<int, SelectedPoolStatistics> _0024CbD()
	{
		return _0024dfb;
	}

	public CardGuaranteeTimesInfo _0024dbD(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		return m_dcBase.GetCardGuaranteeTimesInfo(configDataCardPoolInfo.CardGuaranteeTimesId);
	}

	public int _0024DbD(int p1)
	{
		return m_dcBase.GetCardPoolInfo(p1)?.NoExchangeSelectTimesInCurOpen ?? 0;
	}

	public int _0024ebD(int p1)
	{
		return m_dcBase.GetExchangeRewardTimes(p1);
	}

	public void _0024EbD(int p1)
	{
		_0024hgc(p1);
	}
}
