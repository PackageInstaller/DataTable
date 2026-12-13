namespace BlackJack.ProjectU.Common;

public class BattleCompRebuild4SouShenCard : BattleCompRebuild
{
	public BattleCompRebuild4SouShenCard(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1, _1, _1, _1, _1, _1)
	{
		m_aiFightCmdCheckFrequency = 1;
	}

	protected override void _0024uxC()
	{
		base._0024uxC();
		BattleRecordExtraInfo extraInfo = _0024xxC().m_extraInfo;
		if (extraInfo == null || extraInfo._0024CCd() != 3 || !(extraInfo is BattleRecordSouShenCardExtraInfo battleRecordSouShenCardExtraInfo))
		{
			return;
		}
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardRecord playerCardRecord in battleRecordSouShenCardExtraInfo.m_playerCardRecords)
		{
			m_compFormationSetup._0024btC(playerCardRecord.ControllerId, playerCardRecord.ExchangeCardList, 0L, out var );
			if ( != 0)
			{
				DebugUtility._0024Pdb("BattleCompRebuild4SouShenCard::OnFormationSetupAllTeamStarted failed errCode:{0} ControllerId:{1}", , playerCardRecord.ControllerId);
			}
		}
	}

	protected override bool _0024zxC()
	{
		return true;
	}
}
