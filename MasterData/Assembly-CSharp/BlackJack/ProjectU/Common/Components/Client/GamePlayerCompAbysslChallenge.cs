using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompAbysslChallenge : GamePlayerCompAbysslChallengeBase, IGamePlayerCompAbysslChallenge, IGamePlayerCompAbysslChallengeBase, IGamePlayerComp, IGamePlayerAbysslChallengeBase, IGamePlayerAbysslChallenge, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024Scb;

	private IAbysslChallengeDataContainer _0024tcb;

	public GamePlayerCompAbysslChallenge(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Scb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024tcb = _0024fQB()._0024Zqd() as IAbysslChallengeDataContainer;
		return true;
	}

	public void _0024lSd(int _1, bool _1)
	{
		_0024nKB(_1, _1);
	}

	public void _0024LSd(BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024pKB(_1, _1);
	}

	public void _0024mSd(int _1, int _1, int _1)
	{
		_0024MKB(_1, _1);
	}

	public void _0024MSd(int _1)
	{
		_0024qKB(_1);
	}

	public void _0024nSd(int _1, int _1)
	{
		_0024rKB(_1, _1);
	}

	public int _0024NSd()
	{
		return _0024oKB();
	}

	public int _0024oSd()
	{
		return _0024NKB();
	}

	public bool _0024OSd()
	{
		return _0024OKB();
	}

	public void _0024pSd(Dictionary<int, int> _1)
	{
		m_dcBase._0024XRe(_1);
	}

	public Dictionary<int, int> _0024PSd()
	{
		return m_dcBase._0024yRe();
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024qSd(int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
		bool flag = _0024OKB();
		if ((abyssChallengeRoundInfo == null) | flag)
		{
			yield break;
		}
		foreach (int secondFormationCharId in abyssChallengeRoundInfo.SecondFormationCharIds)
		{
			IStaticActor staticActor = _0024RKB(secondFormationCharId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024MLD();
				item.m_actionValue = _1++;
				yield return item;
			}
		}
	}

	public bool _0024QSd(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024rSd(BattleType _1)
	{
		return true;
	}

	public void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024sSd(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024pRe();
			bool flag = _0024OKB();
			if ((abyssChallengeRoundInfo == null) | flag)
			{
				return true;
			}
			if (abyssChallengeRoundInfo.SecondFormationCharIds.FindIndex((int num) => num == _1) != -1)
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
