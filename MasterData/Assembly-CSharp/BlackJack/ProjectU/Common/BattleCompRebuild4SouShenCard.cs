namespace BlackJack.ProjectU.Common;

public class BattleCompRebuild4SouShenCard : BattleCompRebuild
{
	public BattleCompRebuild4SouShenCard(IBattleCompOwner p1, BattleRecord p2, bool p3, bool p4, bool p5, bool p6)
		: base(p1, p2, p3, p4, p5, p6)
	{
		m_aiFightCmdCheckFrequency = 1;
	}

	protected override void _0024xCd()
	{
		base._0024xCd();
		BattleRecordExtraInfo extraInfo = _0024add().m_extraInfo;
		if (extraInfo == null || extraInfo._0024Gid() != 3 || !(extraInfo is BattleRecordSouShenCardExtraInfo battleRecordSouShenCardExtraInfo))
		{
			return;
		}
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardRecord playerCardRecord in battleRecordSouShenCardExtraInfo.m_playerCardRecords)
		{
			m_compFormationSetup._0024eYC(playerCardRecord.ControllerId, playerCardRecord.ExchangeCardList, 0L, out var p);
			if (p != 0)
			{
				DebugUtility._0024WDb("BattleCompRebuild4SouShenCard::OnFormationSetupAllTeamStarted failed errCode:{0} ControllerId:{1}", p, playerCardRecord.ControllerId);
			}
		}
	}

	protected override bool _0024cdd()
	{
		return true;
	}
}
