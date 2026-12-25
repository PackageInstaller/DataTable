using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPLobbyReplay : Battle4MultiPlayer
{
	protected BattleRecord m_battleRecord;

	protected PVPLobbyBattleReportInfo m_reportInfo;

	protected PVPLobbyBattleModeType m_battleMode;

	public Battle4PVPLobbyReplay(BattleType p1, PVPLobbyBattleReport p2, IPropertiesCalculaterPool p3 = null)
		: base(p1, p3)
	{
		if (p2 != null)
		{
			m_battleRecord = p2.BattleRecord;
			m_reportInfo = p2.ReportInfo;
		}
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		m_battleMode = (PVPLobbyBattleModeType)p1._0024BzA(GameInitParamType.PVPLobby_BattleMode);
		return base._0024dDd(p1);
	}

	protected override BattleCompReferee _0024nDd()
	{
		return new BattleCompPVPLobbyReferee(this);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVPLobby(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompController _0024mDd()
	{
		return new BattleCompControllerPVPLobby(this);
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPVPLobby(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override bool _0024eDd()
	{
		bool result = base._0024eDd();
		m_playerTeamInputTimeout = (uint)(_0024iEC(GameInitParamType.PVPLobby_RoundTime) * 1000);
		if (m_battleRecord != null)
		{
			BattleRecordExtraInfo extraInfo = m_battleRecord.m_extraInfo;
			if (extraInfo != null && extraInfo._0024Gid() == 1 && extraInfo is BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo)
			{
				foreach (BanPickCmd banPickCmd in battleRecordBanPickExtraInfo.m_banPickCmdList)
				{
					if (banPickCmd.m_cmdType == BanPickCmdType.SetFirstAction)
					{
						if (banPickCmd.m_paramList.Count != 0)
						{
							bool flag = banPickCmd.m_paramList.get_Item(0) > 0;
							IBattleCompRule battleCompRule = _0024wDd();
							BattleCamp p = ((!flag) ? BattleCamp.Defend : BattleCamp.Attack);
							battleCompRule._0024vbd(p);
						}
						break;
					}
				}
			}
		}
		return result;
	}

	protected override IBattleCompBanPick _0024QDd(BattleInitInfo p1)
	{
		if (_0024gGd(p1))
		{
			return new BattleCompPVPLobbyBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024Ufd()
	{
		return (int)m_battleMode;
	}

	public override long _0024vfd()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024kyC();
		}
		return base._0024vfd();
	}

	public PVPLobbyBattleReportInfo _0024DZA()
	{
		return m_reportInfo;
	}

	public bool _0024eZA(ControllerId p1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType p2 = ControllerIdHelper._0024HEb(p1);
		return m_battleRecord._0024Gfb(p2);
	}

	protected virtual bool _0024gGd(BattleInitInfo p1)
	{
		if (BattleLocalManager.Instance.needSkipPerform)
		{
			return false;
		}
		if (m_reportInfo == null || m_battleRecord == null)
		{
			return false;
		}
		if (m_battleRecord.m_extraInfo == null || m_battleRecord.m_extraInfo._0024Gid() != 1)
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
