using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPLobbyReplay : Battle4MultiPlayer
{
	protected BattleRecord m_battleRecord;

	protected PVPLobbyBattleReportInfo m_reportInfo;

	protected PVPLobbyBattleModeType m_battleMode;

	public Battle4PVPLobbyReplay(BattleType _1, PVPLobbyBattleReport _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
		if (_1 != null)
		{
			m_battleRecord = _1.BattleRecord;
			m_reportInfo = _1.ReportInfo;
		}
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		m_battleMode = (PVPLobbyBattleModeType)_1._0024hYA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024bCd(_1);
	}

	protected override BattleCompReferee _0024lCd()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompController _0024kCd()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override bool _0024cCd()
	{
		bool result = base._0024cCd();
		m_playerTeamInputTimeout = (uint)(_0024nDC(GameInitParamType.PVPLobby_RoundTime) * 1000);
		if (m_battleRecord != null)
		{
			BattleRecordExtraInfo extraInfo = m_battleRecord.m_extraInfo;
			if (extraInfo != null && extraInfo._0024Ehd() == 1 && extraInfo is BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo)
			{
				foreach (BanPickCmd banPickCmd in battleRecordBanPickExtraInfo.m_banPickCmdList)
				{
					if (banPickCmd.m_cmdType == BanPickCmdType.SetFirstAction)
					{
						if (banPickCmd.m_paramList.Count != 0)
						{
							bool flag = banPickCmd.m_paramList.get_Item(0) > 0;
							IBattleCompRule battleCompRule = _0024uCd();
							BattleCamp battleCamp = ((!flag) ? BattleCamp.Defend : BattleCamp.Attack);
							battleCompRule._0024uad(battleCamp);
						}
						break;
					}
				}
			}
		}
		return result;
	}

	protected override IBattleCompBanPick _0024OCd(BattleInitInfo _1)
	{
		if (_0024eFd(_1))
		{
			return new BattleCompPVPLobbyBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024Sed()
	{
		return (int)m_battleMode;
	}

	public override long _0024ted()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024JxC();
		}
		return base._0024ted();
	}

	public PVPLobbyBattleReportInfo _0024zYA()
	{
		return m_reportInfo;
	}

	public bool _0024ZYA(ControllerId _1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = ControllerIdHelper._0024ceb(_1);
		return m_battleRecord._0024AEb(battleTeamType);
	}

	protected virtual bool _0024eFd(BattleInitInfo _1)
	{
		if (BattleLocalManager.Instance.needSkipPerform)
		{
			return false;
		}
		if (m_reportInfo == null || m_battleRecord == null)
		{
			return false;
		}
		if (m_battleRecord.m_extraInfo == null || m_battleRecord.m_extraInfo._0024Ehd() != 1)
		{
			return false;
		}
		if (m_battleRecord.m_battleState <= 4)
		{
			return false;
		}
		return true;
	}
}
