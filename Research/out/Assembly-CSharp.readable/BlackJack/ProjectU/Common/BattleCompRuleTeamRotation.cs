using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompRuleTeamRotation(IBattleCompOwner p1) : BattleCompRuleNormalBase(p1)
{
	private readonly List<BattleTeamBase> _0024JU = new List<BattleTeamBase>();

	private IBattleCompSouShenBattleEventPipe _0024kU;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024kU = m_owner._0024eed();
		_0024vbd(BattleCamp.Attack);
		return true;
	}

	public override IEnumerator _0024Tbd()
	{
		BattleTeamBase battleTeamBase = _0024Wbd();
		while (battleTeamBase != null && m_curActionCamp != battleTeamBase._0024ciA())
		{
			m_curActionCamp = battleTeamBase._0024ciA();
			yield return _0024hsA(m_curActionCamp.Value);
		}
		if (battleTeamBase != null)
		{
			yield return _0024ybd(battleTeamBase);
			BattleActorChar battleActorChar = _0024jsA();
			if (battleActorChar != null)
			{
				m_nextDefaultActionActor = battleActorChar;
				yield return _0024HsA(m_nextDefaultActionActor);
			}
		}
		else
		{
			yield return _0024Ybd();
		}
	}

	public override void _0024Vbd(BattleTeamBase p1)
	{
		if (!_0024JU.Contains(p1))
		{
			_0024JU.Add(p1);
			m_lastActionTeam = null;
			_0024MsA(p1);
		}
	}

	public override bool _0024wbd(BattleTeamBase p1)
	{
		return _0024JU.Contains(p1);
	}

	protected override BattleTeamBase _0024Wbd()
	{
		BattleTeamBase battleTeamBase = _0024FsA();
		if (battleTeamBase != null)
		{
			return battleTeamBase;
		}
		m_tempTeamList.Clear();
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (item._0024CiA() != ControllerId.ControllerId_None && !_0024JU.Contains(item))
			{
				m_tempTeamList.Add(item);
			}
		}
		m_tempTeamList.Sort(TeamActionComparison);
		if (m_tempTeamList.Count > 0)
		{
			return m_tempTeamList.get_Item(0);
		}
		return null;
	}

	protected override IEnumerator _0024Ybd()
	{
		m_lastActionTeam = null;
		_0024JU.Clear();
		return base._0024Ybd();
	}

	private void _0024msA(BattleEvent p1)
	{
		if (_0024kU != null)
		{
			_0024kU._0024AyC(p1);
		}
	}

	private void _0024MsA(BattleTeamBase p1)
	{
		BattleEventOnSouShenControllerEnd p2 = new BattleEventOnSouShenControllerEnd(p1._0024CiA());
		_0024msA(p2);
	}
}
