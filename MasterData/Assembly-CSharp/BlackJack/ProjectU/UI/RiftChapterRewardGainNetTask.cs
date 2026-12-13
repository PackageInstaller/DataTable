using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class RiftChapterRewardGainNetTask : BattleFinishedNetTask
{
	private int m_chapterId;

	private int m_index;

	private List<BagItem> m_bagItems;

	public List<BagItem> BagItems => m_bagItems;

	public RiftChapterRewardGainNetTask(int _1, int _1)
	{
		m_chapterId = _1;
		m_index = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftChapterRewardGain += EventOnRiftChapterRewardGain;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftChapterRewardGain -= EventOnRiftChapterRewardGain;
		}
	}

	private void EventOnRiftChapterRewardGain(int _1, int _1, int _1, List<BagItem> _1)
	{
		m_result = _1;
		m_chapterId = _1;
		m_index = _1;
		m_bagItems = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendChapterRewardGainReq(m_chapterId, m_index);
	}
}
