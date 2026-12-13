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

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		m_battleMode = (PVPLobbyBattleModeType)_1._0024gYA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024zXC(_1);
	}

	protected override BattleCompReferee _0024jyC()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompController _0024iyC()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override bool _0024ayC()
	{
		bool result = base._0024ayC();
		m_playerTeamInputTimeout = (uint)(_0024rzc(GameInitParamType.PVPLobby_RoundTime) * 1000);
		if (m_battleRecord != null)
		{
			BattleRecordExtraInfo extraInfo = m_battleRecord.m_extraInfo;
			if (extraInfo != null && extraInfo._0024CCd() == 1 && extraInfo is BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo)
			{
				foreach (BanPickCmd banPickCmd in battleRecordBanPickExtraInfo.m_banPickCmdList)
				{
					if (banPickCmd.m_cmdType == BanPickCmdType.SetFirstAction)
					{
						if (banPickCmd.m_paramList.Count != 0)
						{
							bool flag = banPickCmd.m_paramList.get_Item(0) > 0;
							IBattleCompRule battleCompRule = _0024syC();
							BattleCamp battleCamp = ((!flag) ? BattleCamp.Defend : BattleCamp.Attack);
							battleCompRule._0024sVC(battleCamp);
						}
						break;
					}
				}
			}
		}
		return result;
	}

	protected override IBattleCompBanPick _0024MyC(BattleInitInfo _1)
	{
		if (_0024cbd(_1))
		{
			return new BattleCompPVPLobbyBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024QZC()
	{
		return (int)m_battleMode;
	}

	public override long _0024rZC()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024hSC();
		}
		return base._0024rZC();
	}

	public PVPLobbyBattleReportInfo _0024XYA()
	{
		return m_reportInfo;
	}

	public bool _0024yYA(ControllerId _1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = ControllerIdHelper._0024Aeb(_1);
		return m_battleRecord._0024zeb(battleTeamType);
	}

	protected virtual bool _0024cbd(BattleInitInfo _1)
	{
		if (BattleLocalManager.Instance.needSkipPerform)
		{
			return false;
		}
		if (m_reportInfo == null || m_battleRecord == null)
		{
			return false;
		}
		if (m_battleRecord.m_extraInfo == null || m_battleRecord.m_extraInfo._0024CCd() != 1)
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
