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

	public CelebrityStoryBattleRecordInfoReqNetTask(int _1, CelebrifyStoryOriginPropType _1, List<string> _1)
	{
		EntryId = _1;
		SubRank = _1;
		UserIdList = _1;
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

	private void OnAck(int _1, string _1, CelebrityStoryBattleCompletedInfo _1)
	{
		Result = _1;
		BattleCompletedInfoList.Add(_1);
		if (BattleCompletedInfoList.Count == UserIdList.Count)
		{
			OnTransactionComplete();
		}
	}
}
