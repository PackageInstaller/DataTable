namespace BlackJack.ProjectU.Common;

public class BattleCompRebuild4SouShenCard : BattleCompRebuild
{
	public BattleCompRebuild4SouShenCard(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1, _1, _1, _1, _1, _1)
	{
		m_aiFightCmdCheckFrequency = 1;
	}

	protected override void _0024wBd()
	{
		base._0024wBd();
		BattleRecordExtraInfo extraInfo = _0024zBd().m_extraInfo;
		if (extraInfo == null || extraInfo._0024Ehd() != 3 || !(extraInfo is BattleRecordSouShenCardExtraInfo battleRecordSouShenCardExtraInfo))
		{
			return;
		}
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardRecord playerCardRecord in battleRecordSouShenCardExtraInfo.m_playerCardRecords)
		{
			m_compFormationSetup._0024DXC(playerCardRecord.ControllerId, playerCardRecord.ExchangeCardList, 0L, out var );
			if ( != 0)
			{
				DebugUtility._0024rdb("BattleCompRebuild4SouShenCard::OnFormationSetupAllTeamStarted failed errCode:{0} ControllerId:{1}", , playerCardRecord.ControllerId);
			}
		}
	}

	protected override bool _0024bcd()
	{
		return true;
	}
}
