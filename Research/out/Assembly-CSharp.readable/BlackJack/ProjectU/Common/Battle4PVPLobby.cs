using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPLobby : Battle4MultiPlayer
{
	protected PVPLobbyBattleModeType m_battleMode;

	public Battle4PVPLobby(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p1, p2)
	{
	}

	protected override bool _0024eDd()
	{
		if (!base._0024eDd())
		{
			return false;
		}
		m_playerTeamInputTimeout = (uint)(_0024iEC(GameInitParamType.PVPLobby_RoundTime) * 1000);
		return true;
	}

	protected override IBattleCompBanPick _0024QDd(BattleInitInfo p1)
	{
		if (p1._0024BzA(GameInitParamType.PVPLobby_BanpicGroupId) > 0)
		{
			return new BattleCompPVPLobbyBanPick(this);
		}
		return null;
	}

	public override void _0024ufd()
	{
		m_compController._0024nEC();
	}

	protected override BattleCompReferee _0024nDd()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	public override int _0024Ufd()
	{
		return (int)m_battleMode;
	}

	public override long _0024vfd()
	{
		if (m_compBanPick != null)
		{
			long num = m_compBanPick._0024kyC();
			if (num > 0)
			{
				return num;
			}
		}
		return m_startTime + m_compFormationSetup._0024AYC();
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		m_battleMode = (PVPLobbyBattleModeType)p1._0024BzA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024dDd(p1);
	}

	protected override BattleCompController _0024mDd()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
