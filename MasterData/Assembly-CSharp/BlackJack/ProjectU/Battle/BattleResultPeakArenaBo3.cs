using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultPeakArenaBo3 : BattleResultMultiPlayer
{
	protected bool m_isReceivePeakArena;

	protected List<ProUserWinInfo> m_winInfoList = new List<ProUserWinInfo>();

	protected override bool canStartHandleResult
	{
		get
		{
			if (m_isReceivePeakArena)
			{
				return base.canStartHandleResult;
			}
			return false;
		}
	}

	public void ReceivePeakArena(BattleResultDataCollection _1, int _1, bool _1, DateTime _1, List<ProUserWinInfo> _1)
	{
		m_isReceivePeakArena = true;
		m_collection = _1;
		m_collection.peakArenaResultFeatureData.isPeakArenaBo3 = true;
		m_collection.peakArenaResultFeatureData.isFinalPeakArenaBo3 = !_1;
		m_collection.peakArenaResultFeatureData.peakArenaBo3ContinueStartTime = _1.AddSeconds(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_PeakArenaWaitForNextRoundMaxTime));
		m_collection.peakArenaResultFeatureData.curPeakArenaRank = PeakArenaHelper._0024KJb(_1);
		m_winInfoList.AddRange(_1);
		TryStartHandleResult();
	}

	protected override void OnStartHandleResult()
	{
		CollectPlayerInfos();
		if (m_record.m_isGiveUp && TeamUtility.IsFriendTeamType(m_record.m_winTeam.GetValueOrDefault()))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaReportTip_AttackerEscape));
		}
		base.OnStartHandleResult();
	}

	private void CollectPlayerInfos()
	{
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return;
		}
		BattleRecord battleRecord = Singleton<BattleManager>.Instance.mainBattle._0024NwA();
		if (battleRecord == null)
		{
			return;
		}
		bool flag = false;
		List<PeakArenaTeamCharInfo> list = null;
		foreach (PlayerTeamBattleFormationInfo formationInfo in battleRecord.m_playerFormationList)
		{
			BattleResultPlayerInfo battleResultPlayerInfo = new BattleResultPlayerInfo();
			ProUserWinInfo proUserWinInfo = m_winInfoList.Find((ProUserWinInfo proUserWinInfo2) => proUserWinInfo2.UserId == formationInfo.m_playerCtxKey);
			int num = 0;
			if (proUserWinInfo != null)
			{
				num = (int)proUserWinInfo.WinCount;
			}
			battleResultPlayerInfo.Set(formationInfo, battleRecord, num);
			m_collection.playerInfoList.Add(battleResultPlayerInfo);
			if (!flag || !(formationInfo.m_playerCtxKey == BattleStaticVar.hostUserId))
			{
				continue;
			}
			if (list == null)
			{
				list = new List<PeakArenaTeamCharInfo>();
			}
			foreach (PlayerTeamBattleFormationInfo.Item member in formationInfo.m_members)
			{
				PeakArenaTeamCharInfo item = new PeakArenaTeamCharInfo
				{
					CharId = member.m_charIntanceInfo.m_charId
				};
				list.Add(item);
			}
		}
		if (!list.IsNullOrEmpty())
		{
			m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors = list;
		}
	}

	protected override void LogOutWaiting()
	{
		base.LogOutWaiting();
		Debug.LogError("[Result]m_isReceivePeakArena:" + m_isReceivePeakArena);
	}
}
