using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompAbysslChallenge : GamePlayerCompAbysslChallengeBase, IGamePlayerCompAbysslChallenge, IGamePlayerCompAbysslChallengeBase, IGamePlayerComp, IGamePlayerAbysslChallengeBase, IGamePlayerAbysslChallenge, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBasicCtx _0024xab;

	private IAbysslChallengeDataContainer _0024Xab;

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
		_0024xab = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Xab = _0024kPB()._0024WLd() as IAbysslChallengeDataContainer;
		return true;
	}

	public void _0024hod(int _1, bool _1)
	{
		_0024oJB(_1, _1);
	}

	public void _0024Hod(BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024qJB(_1, _1);
	}

	public void _0024iod(int _1, int _1, int _1)
	{
		_0024NJB(_1, _1);
	}

	public void _0024Iod(int _1)
	{
		_0024rJB(_1);
	}

	public void _0024jod(int _1, int _1)
	{
		_0024sJB(_1, _1);
	}

	public int _0024Jod()
	{
		return _0024pJB();
	}

	public int _0024kod()
	{
		return _0024OJB();
	}

	public bool _0024Kod()
	{
		return _0024PJB();
	}

	public void _0024lod(Dictionary<int, int> _1)
	{
		m_dcBase._0024DLe(_1);
	}

	public Dictionary<int, int> _0024Lod()
	{
		return m_dcBase._0024eLe();
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024mod(int _1)
	{
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
		bool flag = _0024PJB();
		if ((abyssChallengeRoundInfo == null) | flag)
		{
			yield break;
		}
		foreach (int secondFormationCharId in abyssChallengeRoundInfo.SecondFormationCharIds)
		{
			IStaticActor staticActor = _0024SJB(secondFormationCharId);
			if (staticActor != null)
			{
				PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
				item.m_charIntanceInfo = staticActor._0024oGD();
				item.m_actionValue = _1++;
				yield return item;
			}
		}
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return true;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		if (_1 == BattleType.BattleType_AbysslChallengeNewHard)
		{
			AbyssChallengeRoundInfo abyssChallengeRoundInfo = m_dcBase._0024vle();
			bool flag = _0024PJB();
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
