using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeTeam : ActorBufBase
{
	private int _0024sH;

	private readonly int _0024SH;

	private bool _0024tH;

	private int _0024TH;

	private BattleTeamType _0024uH;

	public ActorBufChangeTeam(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024sH = p2.FuncParams.get_Item(0);
		_0024SH = p2.FuncParams.get_Item(1);
		_0024tH = false;
		if (p2.FuncParams.Count > 2)
		{
			_0024tH = p2.FuncParams.get_Item(2) != 0;
		}
	}

	private BattleTeamBase _0024pm(int p1, BattleTeamType p2)
	{
		return ((IBattleCompOwner)(BattleBase)((IBattleActorCompOwner)m_owner)._0024OtC())._0024tDd()._0024GwC(p1, p2);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		BattleTeamType p2 = (BattleTeamType)_0024SH;
		int num = _0024sH;
		if (num < 0 && m_srcActorChar != null)
		{
			num = m_srcActorChar._0024bGC();
		}
		BattleTeamBase battleTeamBase = _0024pm(num, p2);
		if (battleTeamBase != null)
		{
			if (_0024tH)
			{
				_0024TH = m_owner._0024bGC();
				_0024uH = m_owner._0024BGC();
			}
			m_owner._0024hAb();
			if (m_owner._0024ii(battleTeamBase))
			{
				m_owner._0024UgC(0);
				m_owner._0024Obb(m_owner);
				m_owner._0024hAb();
			}
		}
		else
		{
			_0024tH = false;
		}
	}

	public override void _0024jlC()
	{
		if (_0024tH)
		{
			BattleTeamBase battleTeamBase = _0024pm(_0024TH, _0024uH);
			if (battleTeamBase != null)
			{
				m_owner._0024hAb();
				m_owner._0024ii(battleTeamBase);
				m_owner._0024Obb(m_owner);
				m_owner._0024hAb();
			}
		}
		base._0024jlC();
	}
}
