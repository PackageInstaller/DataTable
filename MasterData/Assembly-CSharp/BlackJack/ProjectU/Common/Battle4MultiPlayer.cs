using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4MultiPlayer : BattleBase
{
	protected new BattleType m_battleType;

	public Battle4MultiPlayer(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		m_battleType = _1;
	}

	protected override BattleCompController _0024kCd()
	{
		if (m_battleType == BattleType.BattleType_ArenaBattle)
		{
			return new BattleCompControllerArenaBattle(this);
		}
		return base._0024kCd();
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		if (m_battleType == BattleType.BattleType_ArenaBattle)
		{
			return new BattleCompFight4PVP(this, m_playerTeamInputTimeout);
		}
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	public override BattleType _0024MDC()
	{
		return m_battleType;
	}

	public override bool _0024Zcd()
	{
		return false;
	}
}
