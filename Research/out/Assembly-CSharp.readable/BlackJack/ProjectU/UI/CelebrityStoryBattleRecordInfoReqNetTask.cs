using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CelebrityStoryBattleRecordInfoReqNetTask : NetWorkTaskBase<CelebrityStoryBattleRecordInfoReqNetTask>
{
	private readonly int EntryId;

	private CelebrifyStoryOriginPropType SubRank;

	private List<string> UserIdList;

	public List<CelebrityStoryBattleCompletedInfo> BattleCompletedInfoList = new List<CelebrityStoryBattleCompletedInfo>();

	public CelebrityStoryBattleRecordInfoReqNetTask(int p1, CelebrifyStoryOriginPropType p2, List<string> p3)
	{
		EntryId = p1;
		SubRank = p2;
		UserIdList = p3;
		BattleCompletedInfoList.Clear();
	}

	protected override bool StartNetWorking()
	{
		bool flag = true;
		foreach (string userId in UserIdList)
		{
			bool flag2 = m_playerContext.SendCelebrityStoryBattleRecordInfoReq(EntryId, SubRank, userId);
			flag &= flag2;
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryBattleRecordInfoAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCelebrityStoryBattleRecordInfoAck -= OnAck;
	}

	private void OnAck(int p1, string p2, CelebrityStoryBattleCompletedInfo p3)
	{
		Result = p1;
		BattleCompletedInfoList.Add(p3);
		if (BattleCompletedInfoList.Count == UserIdList.Count)
		{
			OnTransactionComplete();
		}
	}
}
