using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4GuildBattle : Battle4MultiPlayer
{
	public Battle4GuildBattle(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p1, p2)
	{
	}

	protected override BattleCompRebuild _0024lDd(BattleRecord p1, bool p2, bool p3, bool p4, bool p5 = false)
	{
		return new BattleCompRebuildGuildBattleAttack(this, p1, p2, p3, p4, p5);
	}

	public override void _0024yEd(bool p1)
	{
		m_compReferee._0024Nbd(p1);
	}

	public override bool _0024BDd()
	{
		return true;
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4GuildBattleAttack(this, m_formationConfirmTimeout);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupGuildBattleAttack(this, m_playerTeamInitFormations);
	}
}
