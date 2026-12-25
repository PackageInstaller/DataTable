using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompAbysslChallenge : GamePlayerCompAbysslChallengeBase, IGamePlayerCompAbysslChallenge, IGamePlayerCompAbysslChallengeBase, IGamePlayerComp, IGamePlayerAbysslChallengeBase, IGamePlayerAbysslChallenge, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024qCb;

	private IAbysslChallengeDataContainer _0024QCb;

	public GamePlayerCompAbysslChallenge(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024qCb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024QCb = _0024NrB()._0024BRd() as IAbysslChallengeDataContainer;
		return true;
	}

	public void _0024nTd(int p1, bool p2)
	{
		_0024VlB(p1, p2);
	}

	public void _0024NTd(BattleRecord p1, BattleResultStatInfo p2)
	{
		_0024XlB(p1, p2);
	}

	public void _0024oTd(int p1, int p2, int p3)
	{
		_0024vlB(p2, p3);
	}

	public void _0024OTd(int p1)
	{
		_0024YlB(p1);
	}

	public void _0024pTd(int p1, int p2)
	{
		_0024ZlB(p1, p2);
	}

	public int _0024PTd()
	{
		return _0024WlB();
	}

	public int _0024qTd()
	{
		return _0024wlB();
	}

	public bool _0024QTd()
	{
		return _0024xlB();
	}

	public void _0024rTd(Dictionary<int, int> p1)
	{
		m_dcBase._0024Mte(p1);
	}

	public Dictionary<int, int> _0024RTd()
	{
		return m_dcBase._0024nte();
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024sTd(int p1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
		bool flag = _0024xlB();
		if ((abyssChallengeRoundInfo == null) | flag)
		{
			yield break;
		}
		foreach (int secondFormationCharId in abyssChallengeRoundInfo.SecondFormationCharIds)
		{
			IStaticActor staticActor = _0024aLB(secondFormationCharId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024OMD();
				item.m_actionValue = p1++;
				yield return item;
			}
		}
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return true;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		if (p1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024ete();
			bool flag = _0024xlB();
			if ((abyssChallengeRoundInfo == null) | flag)
			{
				return true;
			}
			if (abyssChallengeRoundInfo.SecondFormationCharIds.FindIndex((int num) => num == p2) != -1)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
