using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateHandbookGetChapterProgressRewardReqNetTask : PeakArenaNetTaskBase<TearlessGateHandbookGetChapterProgressRewardReqNetTask>
{
	public int chapterId { get; private set; }

	public int progress { get; private set; }

	public List<BagItem> reward { get; private set; }

	public TearlessGateHandbookGetChapterProgressRewardReqNetTask(int _1, int _1)
	{
		chapterId = _1;
		progress = _1;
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

	private void OnReqProgressRewardAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		reward = _1;
		OnTransactionComplete();
	}
}
