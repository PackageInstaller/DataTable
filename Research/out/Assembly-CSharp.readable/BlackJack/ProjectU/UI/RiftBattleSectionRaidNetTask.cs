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

	public RiftBattleSectionRaidNetTask(int p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_sectionId = p1;
		m_nums = p2;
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

	private void OnRiftBattleSectionRaid(int p1, int p2, int p3, List<BagItem> p4, List<BagItem> p5)
	{
		Result = p1;
		m_reward = p4;
		m_noviceSpeedRewards = p5;
		m_sectionId = p2;
		m_nums = p3;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRiftBattleSectionRaidReq(m_sectionId, m_nums);
	}
}
