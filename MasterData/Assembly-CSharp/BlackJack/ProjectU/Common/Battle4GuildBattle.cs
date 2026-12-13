using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4GuildBattle : Battle4MultiPlayer
{
	public Battle4GuildBattle(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override BattleCompRebuild _0024jCd(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuildGuildBattleAttack(this, _1, _1, _1, _1, _1);
	}

	public override void _0024wDd(bool _1)
	{
		m_compReferee._0024Mad(_1);
	}

	public override bool _0024Zcd()
	{
		return true;
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4GuildBattleAttack(this, m_formationConfirmTimeout);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupGuildBattleAttack(this, m_playerTeamInitFormations);
	}
}
