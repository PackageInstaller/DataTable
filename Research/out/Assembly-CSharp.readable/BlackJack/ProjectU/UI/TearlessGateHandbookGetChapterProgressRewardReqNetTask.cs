using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateHandbookGetChapterProgressRewardReqNetTask : PeakArenaNetTaskBase<TearlessGateHandbookGetChapterProgressRewardReqNetTask>
{
	public int chapterId { get; private set; }

	public int progress { get; private set; }

	public List<BagItem> reward { get; private set; }

	public TearlessGateHandbookGetChapterProgressRewardReqNetTask(int p1, int p2)
	{
		chapterId = p1;
		progress = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTearlessGateHandbookChapterProgressRewardReceiveReq(chapterId, progress);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookChapterProgressRewardReceiveAck += OnReqProgressRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookChapterProgressRewardReceiveAck -= OnReqProgressRewardAck;
	}

	private void OnReqProgressRewardAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		Result = p1;
		reward = p4;
		OnTransactionComplete();
	}
}
