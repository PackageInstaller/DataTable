using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class RiftBattleSectionRaidNetTask : NetWorkTaskBase
{
	private int m_sectionId;

	private int m_nums;

	private List<BagItem> m_reward;

	private List<BagItem> m_noviceSpeedRewards;

	public List<BagItem> Reward => m_reward;

	public List<BagItem> NoviceSpeedRewards => m_noviceSpeedRewards;

	public RiftBattleSectionRaidNetTask(int _1, int _1)
		: base(10f, true, false)
	{
		m_sectionId = _1;
		m_nums = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftBattleSectionRaid += OnRiftBattleSectionRaid;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRiftBattleSectionRaid -= OnRiftBattleSectionRaid;
		}
	}

	private void OnRiftBattleSectionRaid(int _1, int _1, int _1, List<BagItem> _1, List<BagItem> _1)
	{
		Result = _1;
		m_reward = _1;
		m_noviceSpeedRewards = _1;
		m_sectionId = _1;
		m_nums = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftBattleSectionRaidReq(m_sectionId, m_nums);
	}
}
