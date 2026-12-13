using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPLobby : Battle4MultiPlayer
{
	protected PVPLobbyBattleModeType m_battleMode;

	public Battle4PVPLobby(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override bool _0024cCd()
	{
		if (!base._0024cCd())
		{
			return false;
		}
		m_playerTeamInputTimeout = (uint)(_0024nDC(GameInitParamType.PVPLobby_RoundTime) * 1000);
		return true;
	}

	protected override IBattleCompBanPick _0024OCd(BattleInitInfo _1)
	{
		if (_1._0024hYA(GameInitParamType.PVPLobby_BanpicGroupId) > 0)
		{
			return new BattleCompPVPLobbyBanPick(this);
		}
		return null;
	}

	public override void _0024sed()
	{
		m_compController._0024sDC();
	}

	protected override BattleCompReferee _0024lCd()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	public override int _0024Sed()
	{
		return (int)m_battleMode;
	}

	public override long _0024ted()
	{
		if (m_compBanPick != null)
		{
			long num = m_compBanPick._0024JxC();
			if (num > 0)
			{
				return num;
			}
		}
		return m_startTime + m_compFormationSetup._0024aXC();
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		m_battleMode = (PVPLobbyBattleModeType)_1._0024hYA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024bCd(_1);
	}

	protected override BattleCompController _0024kCd()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
