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

	protected override bool _0024ayC()
	{
		bool result = base._0024ayC();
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
		if (_0024Cbd(_1))
		{
			return new BattleCompBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024QZC()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleMode;
	}

	public int _0024azA()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleIndex;
	}

	public override long _0024rZC()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024hSC();
		}
		return base._0024rZC();
	}

	public PeakArenaBattleReportInfo _0024AzA()
	{
		return m_reportInfo;
	}

	public int _0024bzA(string _1)
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		if (m_reportInfo.AttackerInfo != null && _1 == m_reportInfo.AttackerInfo.UserId)
		{
			return _0024BzA(ControllerId.ControllerId_AttackPlayer0);
		}
		if (m_reportInfo.DefenderInfo != null && _1 == m_reportInfo.DefenderInfo.UserId)
		{
			return _0024BzA(ControllerId.ControllerId_DefendPlayer0);
		}
		return 0;
	}

	public int _0024BzA(ControllerId _1)
	{
		int num = _0024czA(_1);
		if (num > 0)
		{
			num -= (_0024CzA(_1) ? 1 : 0);
		}
		return num;
	}

	public int _0024czA(ControllerId _1)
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

	public bool _0024CzA(ControllerId _1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType battleTeamType = ControllerIdHelper._0024Aeb(_1);
		return m_battleRecord._0024zeb(battleTeamType);
	}

	protected virtual bool _0024Cbd(BattleInitInfo _1)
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
