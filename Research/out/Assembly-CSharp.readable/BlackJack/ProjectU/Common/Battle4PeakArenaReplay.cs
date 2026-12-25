using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class Battle4PeakArenaReplay : Battle4MultiPlayer
{
	protected BattleRecord m_battleRecord;

	protected PeakArenaBattleReportInfo m_reportInfo;

	public Battle4PeakArenaReplay(BattleType p1, PeakArenaBattleReport p2, IPropertiesCalculaterPool p3 = null)
		: base(p1, p3)
	{
		if (p2 != null)
		{
			m_battleRecord = p2.BattleRecord;
			m_reportInfo = p2.ReportInfo;
		}
	}

	protected override bool _0024eDd()
	{
		bool result = base._0024eDd();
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
		if (_0024GGd(p1))
		{
			return new BattleCompBanPick4Replay(this, m_battleRecord);
		}
		return null;
	}

	public override int _0024Ufd()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleMode;
	}

	public int _0024gZA()
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		return m_reportInfo.BattleIndex;
	}

	public override long _0024vfd()
	{
		if (m_compBanPick != null)
		{
			return m_compBanPick._0024kyC();
		}
		return base._0024vfd();
	}

	public PeakArenaBattleReportInfo _0024GZA()
	{
		return m_reportInfo;
	}

	public int _0024hZA(string p1)
	{
		if (m_reportInfo == null)
		{
			return 0;
		}
		if (m_reportInfo.AttackerInfo != null && p1 == m_reportInfo.AttackerInfo.UserId)
		{
			return _0024HZA(ControllerId.ControllerId_AttackPlayer0);
		}
		if (m_reportInfo.DefenderInfo != null && p1 == m_reportInfo.DefenderInfo.UserId)
		{
			return _0024HZA(ControllerId.ControllerId_DefendPlayer0);
		}
		return 0;
	}

	public int _0024HZA(ControllerId p1)
	{
		int num = _0024iZA(p1);
		if (num > 0)
		{
			num -= (_0024IZA(p1) ? 1 : 0);
		}
		return num;
	}

	public int _0024iZA(ControllerId p1)
	{
		int result = 0;
		if (m_reportInfo != null)
		{
			switch (p1)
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

	public bool _0024IZA(ControllerId p1)
	{
		if (m_battleRecord == null)
		{
			return false;
		}
		BattleTeamType p2 = ControllerIdHelper._0024HEb(p1);
		return m_battleRecord._0024Gfb(p2);
	}

	protected virtual bool _0024GGd(BattleInitInfo p1)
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
