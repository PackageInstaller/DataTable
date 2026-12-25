using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildMissionItemUIController : MissionItemUIBase
{
	protected new ILBGuildProcessingMissionBase m_missionInfo;

	public void RegisterItemClickEvent(Action<int> p1)
	{
		OnGetMissionReward = p1;
		m_getRewardButton.onClick.RemoveListener(OnGetRewardsButtonClick);
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	public void UpdateView(ILBGuildProcessingMissionBase p1)
	{
		m_missionInfo = p1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 != null && projectUPlayerContext != null)
		{
			m_titleText.text = ConfigDataUtils._0024Shb(p1._0024QCC().TitleStrKey);
			m_descText.text = ConfigDataUtils._0024Shb(p1._0024QCC().DescStrKey);
			FillDropItemInfo(p1._0024QCC().DropReward);
			float p2 = (float)p1._0024SCC() * 1f;
			int num = p1._0024tCC();
			bool p3 = p1._0024RCC(projectUPlayerContext.GamePlayer._0024qkD());
			bool p4 = p1._0024rCC();
			FillProgressInfo(p2, num, p4, p3);
		}
	}

	private void OnGetRewardsButtonClick()
	{
		if (OnGetMissionReward != null && m_missionInfo != null)
		{
			OnGetMissionReward(m_missionInfo._0024pCC());
		}
	}
}
