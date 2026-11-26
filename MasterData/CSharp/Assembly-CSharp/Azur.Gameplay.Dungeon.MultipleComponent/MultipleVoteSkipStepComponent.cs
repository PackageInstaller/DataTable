using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleVoteSkipStepComponent : IDungeonComponent, IClass, IMultipleDungeonVoteHandler
{
	private uint m_CurrentVoteID;

	private WorldVotingType m_CurrentVotingType;

	private uint m_VoteNum;

	private ulong m_VoteEndTime;

	private float m_VoteLeftTime;

	private float m_VoteDuration;

	private List<WorldVotingVal> m_CurrentVotingValueList = new List<WorldVotingVal>();

	private WorldVotingVal m_SelfVotingValue;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		RemoveListener();
		m_VoteNum = 0u;
		m_CurrentVoteID = 0u;
		CloseStorySkipVotePage();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleVoteSkip;
	}

	public void Init(IDungeonComponentData data)
	{
		AddListener();
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
		if (m_CurrentVoteID != 0)
		{
			RefreshVoteLeftTime();
		}
	}

	public void Stop()
	{
		m_CurrentVoteID = 0u;
		CloseStorySkipVotePage();
	}

	public void OnClickSureBtn()
	{
		CSWorldVotingReq cSWorldVotingReq = ProtoFactory.Get<CSWorldVotingReq>();
		cSWorldVotingReq.id = m_CurrentVoteID;
		cSWorldVotingReq.val = WorldVotingVal.WorldVotingValYes;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldVotingReq, cSWorldVotingReq, null, isMask: false);
	}

	public void OnClickCancelBtn()
	{
		CSWorldVotingReq cSWorldVotingReq = ProtoFactory.Get<CSWorldVotingReq>();
		cSWorldVotingReq.id = m_CurrentVoteID;
		cSWorldVotingReq.val = WorldVotingVal.WorldVotingValNo;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldVotingReq, cSWorldVotingReq, null, isMask: false);
	}

	public int GetVoteNum()
	{
		return (int)m_VoteNum;
	}

	public float GetLeftTime()
	{
		return m_VoteLeftTime;
	}

	public float GetDuration()
	{
		return m_VoteDuration;
	}

	public IEnumerable<WorldVotingVal> GetCurrentVotingVal()
	{
		return m_CurrentVotingValueList;
	}

	public WorldVotingVal GetSelfVotingVal()
	{
		return m_SelfVotingValue;
	}

	public WorldVotingType GetVotingType()
	{
		return m_CurrentVotingType;
	}

	public void Vote2SkipStep(int npcId)
	{
		CSWorldVotingStartReq cSWorldVotingStartReq = ProtoFactory.Get<CSWorldVotingStartReq>();
		cSWorldVotingStartReq.type = WorldVotingType.WorldVotingTypeTransfer;
		cSWorldVotingStartReq.@params = new ulong[1] { (ulong)npcId };
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldVotingStartReq, cSWorldVotingStartReq, null, isMask: false);
	}

	public void Vote2SkipStory(int storyID)
	{
		CSWorldVotingStartReq cSWorldVotingStartReq = ProtoFactory.Get<CSWorldVotingStartReq>();
		cSWorldVotingStartReq.type = WorldVotingType.WorldVotingTypeTimeLine;
		cSWorldVotingStartReq.@params = new ulong[1] { (ulong)storyID };
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldVotingStartReq, cSWorldVotingStartReq, null, isMask: false);
	}

	private void AddListener()
	{
		NetManager.AddListener(CSProtoIDType.SCProtoWorldVotingSync, OnSyncWorldVoting);
		NetManager.AddListener(CSProtoIDType.SCProtoWorldVotingCloseSync, OnSyncWorldVotingClose);
	}

	private void RemoveListener()
	{
		NetManager.RemoveListener(CSProtoIDType.SCProtoWorldVotingSync, OnSyncWorldVoting);
		NetManager.RemoveListener(CSProtoIDType.SCProtoWorldVotingCloseSync, OnSyncWorldVotingClose);
	}

	private void ShowStorySkipVotePage()
	{
		if (AzurWorld.MultipleDungeonMgr.GetTeamMemberCount() > 1 && UIManager.GetPage("pageDungeonMultiplayerVote") == null)
		{
			PageDungeonMultiplayerVoteData pageDungeonMultiplayerVoteData = ClassManager.Get<PageDungeonMultiplayerVoteData>();
			pageDungeonMultiplayerVoteData.multipleVoteHandler = this;
			UIManager.Open("pageDungeonMultiplayerVote", pageDungeonMultiplayerVoteData);
		}
	}

	private void CloseStorySkipVotePage()
	{
		UIManager.Close("pageDungeonMultiplayerVote");
	}

	private void RefreshVoteLeftTime()
	{
		double num = ((double)m_VoteEndTime - TimeUtility.NowMillisecond) * 1.0 / 1000.0;
		if (num < 0.0)
		{
			num = 0.0;
		}
		m_VoteLeftTime = (float)num;
	}

	private void OnSyncWorldVoting(int msgid, object protodata)
	{
		SCWorldVotingSync sCWorldVotingSync = protodata as SCWorldVotingSync;
		if (m_CurrentVoteID != 0 && m_CurrentVoteID != sCWorldVotingSync.id)
		{
			MJLog.LogError("在进行中的投票{0}，开启了新投票{1}", m_CurrentVoteID, sCWorldVotingSync.id, ELogModule.Dungeon);
		}
		m_CurrentVoteID = sCWorldVotingSync.id;
		m_CurrentVotingType = sCWorldVotingSync.type;
		m_SelfVotingValue = (WorldVotingVal)sCWorldVotingSync.currVoting;
		m_VoteNum = sCWorldVotingSync.votingNum;
		m_CurrentVotingValueList.Clear();
		ulong num = sCWorldVotingSync.votingVal;
		for (int i = 0; i < m_VoteNum; i++)
		{
			WorldVotingVal item = (WorldVotingVal)(num & 3);
			m_CurrentVotingValueList.Add(item);
			num >>= 2;
		}
		m_VoteDuration = (float)sCWorldVotingSync.duration / 1000f;
		m_VoteEndTime = sCWorldVotingSync.startSec + sCWorldVotingSync.duration;
		RefreshVoteLeftTime();
		_ = m_VoteLeftTime;
		_ = m_VoteDuration;
		ShowStorySkipVotePage();
	}

	private void OnSyncWorldVotingClose(int msgid, object protodata)
	{
		SCWorldVotingCloseSync sCWorldVotingCloseSync = protodata as SCWorldVotingCloseSync;
		if (sCWorldVotingCloseSync.id != m_CurrentVoteID)
		{
			MJLog.LogError("在进行中的投票为{0}，但要关闭的投票为{1}", m_CurrentVoteID, sCWorldVotingCloseSync.id, ELogModule.Dungeon);
			return;
		}
		m_CurrentVoteID = 0u;
		CloseStorySkipVotePage();
	}
}
