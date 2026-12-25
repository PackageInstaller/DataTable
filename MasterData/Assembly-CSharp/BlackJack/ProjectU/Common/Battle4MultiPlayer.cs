using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4MultiPlayer : BattleBase
{
	protected new BattleType m_battleType;

	public Battle4MultiPlayer(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		m_battleType = p1;
	}

	protected override BattleCompController _0024mDd()
	{
		if (m_battleType == BattleType.BattleType_ArenaBattle)
		{
			return new BattleCompControllerArenaBattle(this);
		}
		return base._0024mDd();
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		if (m_battleType == BattleType.BattleType_ArenaBattle)
		{
			return new BattleCompFight4PVP(this, m_playerTeamInputTimeout);
		}
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	public override BattleType _0024HEC()
	{
		return m_battleType;
	}

	public override bool _0024BDd()
	{
		return false;
	}
}
