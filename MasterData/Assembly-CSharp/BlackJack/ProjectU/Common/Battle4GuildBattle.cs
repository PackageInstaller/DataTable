using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4GuildBattle : Battle4MultiPlayer
{
	public Battle4GuildBattle(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override BattleCompRebuild _0024hyC(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuildGuildBattleAttack(this, _1, _1, _1, _1, _1);
	}

	public override void _0024uzC(bool _1)
	{
		m_compReferee._0024KVC(_1);
	}

	public override bool _0024XXC()
	{
		return true;
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4GuildBattleAttack(this, m_formationConfirmTimeout);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupGuildBattleAttack(this, m_playerTeamInitFormations);
	}
}
