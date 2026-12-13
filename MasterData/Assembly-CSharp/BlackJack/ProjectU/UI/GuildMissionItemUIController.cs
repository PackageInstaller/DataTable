using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildMissionItemUIController : MissionItemUIBase
{
	protected new ILBGuildProcessingMissionBase m_missionInfo;

	public void RegisterItemClickEvent(Action<int> _1)
	{
		OnGetMissionReward = _1;
		m_getRewardButton.onClick.RemoveListener(OnGetRewardsButtonClick);
		m_getRewardButton.onClick.AddListener(OnGetRewardsButtonClick);
	}

	public void UpdateView(ILBGuildProcessingMissionBase _1)
	{
		m_missionInfo = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null && projectUPlayerContext != null)
		{
			m_titleText.text = ConfigDataUtils._0024MGb(_1._0024VBC().TitleStrKey);
			m_descText.text = ConfigDataUtils._0024MGb(_1._0024VBC().DescStrKey);
			FillDropItemInfo(_1._0024VBC().DropReward);
			float num = (float)_1._0024XBC() * 1f;
			int num2 = _1._0024yBC();
			bool flag = _1._0024WBC(projectUPlayerContext.GamePlayer._0024ojD());
			bool flag2 = _1._0024wBC();
			FillProgressInfo(num, num2, flag2, flag);
		}
	}

	private void OnGetRewardsButtonClick()
	{
		if (OnGetMissionReward != null && m_missionInfo != null)
		{
			OnGetMissionReward(m_missionInfo._0024uBC());
		}
	}
}
