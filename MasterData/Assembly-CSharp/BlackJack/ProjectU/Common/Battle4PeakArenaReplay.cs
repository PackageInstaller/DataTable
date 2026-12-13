using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class Battle4PeakArenaReplay : Battle4MultiPlayer
{
	protected BattleRecord m_battleRecord;

	protected PeakArenaBattleReportInfo m_reportInfo;

	public Battle4PeakArenaReplay(BattleType _1, PeakArenaBattleReport _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
		if (_1 != null)
		{
			m_battleRecord = _1.BattleRecord;
			m_reportInfo = _1.ReportInfo;
		}
	}

	protected override bool _0024cCd()
	{
		bool result = base._0024cCd();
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
		if (_0024EFd(_1))
		{
			return new BattleCompBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024Sed()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleMode;
	}

	public int _0024BzA()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleIndex;
	}

	public override long _0024ted()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024JxC();
		}
		return base._0024ted();
	}

	public PeakArenaBattleReportInfo _0024czA()
	{
		return m_reportInfo;
	}

	public int _0024CzA(string _1)
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		if (m_reportInfo.AttackerInfo != null && _1 == m_reportInfo.AttackerInfo.UserId)
		{
			return _0024dzA(ControllerId.ControllerId_AttackPlayer0);
		}
		if (m_reportInfo.DefenderInfo != null && _1 == m_reportInfo.DefenderInfo.UserId)
		{
			return _0024dzA(ControllerId.ControllerId_DefendPlayer0);
		}
		return 0;
	}

	public int _0024dzA(ControllerId _1)
	{
		int num = _0024DzA(_1);
		if (num > 0)
		{
			num -= (_0024ezA(_1) ? 1 : 0);
		}
		return num;
	}

	public int _0024DzA(ControllerId _1)
	{
		int result = 0;
		if (m_reportInfo != null)
		{
			switch (_1)
			{
			case ControllerId.ControllerId_AttackPlayer0:
				if (m_reportInfo.AttackerInfo != null)
				{
					result = m_reportInfo.AttackerInfo.MatchWinCount;
				}
				break;
			case ControllerId.ControllerId_DefendPlayer0:
				if (m_reportInfo.DefenderInfo != null)
				{
					result = m_reportInfo.DefenderInfo.MatchWinCount;
				}
				break;
			}
		}
		return result;
	}

	public bool _0024ezA(ControllerId _1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = ControllerIdHelper._0024ceb(_1);
		return m_battleRecord._0024AEb(battleTeamType);
	}

	protected virtual bool _0024EFd(BattleInitInfo _1)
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
