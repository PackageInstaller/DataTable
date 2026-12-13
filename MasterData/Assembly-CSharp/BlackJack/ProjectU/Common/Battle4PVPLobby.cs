using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPLobby : Battle4MultiPlayer
{
	protected PVPLobbyBattleModeType m_battleMode;

	public Battle4PVPLobby(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override bool _0024ayC()
	{
		if (!base._0024ayC())
		{
			return false;
		}
		m_playerTeamInputTimeout = (uint)(_0024rzc(GameInitParamType.PVPLobby_RoundTime) * 1000);
		return true;
	}

	protected override IBattleCompBanPick _0024MyC(BattleInitInfo _1)
	{
		if (_1._0024gYA(GameInitParamType.PVPLobby_BanpicGroupId) > 0)
		{
			return new BattleCompPVPLobbyBanPick(this);
		}
		return null;
	}

	public override void _0024qZC()
	{
		m_compController._0024wzc();
	}

	protected override BattleCompReferee _0024jyC()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	public override int _0024QZC()
	{
		return (int)m_battleMode;
	}

	public override long _0024rZC()
	{
		if (m_compBanPick != null)
		{
			long num = m_compBanPick._0024hSC();
			if (num > 0)
			{
				return num;
			}
		}
		return m_startTime + m_compFormationSetup._0024XSC();
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		m_battleMode = (PVPLobbyBattleModeType)_1._0024gYA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024zXC(_1);
	}

	protected override BattleCompController _0024iyC()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
