using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeTeam : ActorBufBase
{
	private int _0024RH;

	private readonly int _0024sH;

	private bool _0024SH;

	private int _0024tH;

	private BattleTeamType _0024TH;

	public ActorBufChangeTeam(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024RH = _1.FuncParams.get_Item(0);
		_0024sH = _1.FuncParams.get_Item(1);
		_0024SH = false;
		if (_1.FuncParams.Count > 2)
		{
			_0024SH = _1.FuncParams.get_Item(2) != 0;
		}
	}

	private BattleTeamBase _0024pm(int _1, BattleTeamType _1)
	{
		return ((IBattleCompOwner)(BattleBase)((IBattleActorCompOwner)m_owner)._0024qsC())._0024rCd()._0024gvC(_1, _1);
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		BattleTeamType battleTeamType = (BattleTeamType)_0024sH;
		int num = _0024RH;
		if (num < 0 && m_srcActorChar != null)
		{
			num = m_srcActorChar._0024FFC();
		}
		BattleTeamBase battleTeamBase = _0024pm(num, battleTeamType);
		if (battleTeamBase != null)
		{
			if (_0024SH)
			{
				_0024tH = m_owner._0024FFC();
				_0024TH = m_owner._0024gFC();
			}
			m_owner._0024Cab();
			if (m_owner._0024ii(battleTeamBase))
			{
				m_owner._0024zfC(0);
				m_owner._0024JAb(m_owner);
				m_owner._0024Cab();
			}
		}
		else
		{
			_0024SH = false;
		}
	}

	public override void _0024LkC()
	{
		if (_0024SH)
		{
			BattleTeamBase battleTeamBase = _0024pm(_0024tH, _0024TH);
			if (battleTeamBase != null)
			{
				m_owner._0024Cab();
				m_owner._0024ii(battleTeamBase);
				m_owner._0024JAb(m_owner);
				m_owner._0024Cab();
			}
		}
		base._0024LkC();
	}
}
