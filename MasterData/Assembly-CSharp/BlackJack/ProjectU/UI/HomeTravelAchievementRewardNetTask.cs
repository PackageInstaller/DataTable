using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeTravelAchievementRewardNetTask : NetWorkTaskBase
{
	private int m_noteId;

	private int m_achievementId;

	public int RespAchievementId { get; private set; }

	public List<BagItem> RespBagItems { get; private set; }

	public HomeTravelAchievementRewardNetTask(int _1, int _1)
	{
		m_noteId = _1;
		m_achievementId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetHomeTravelAchievementRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetHomeTravelAchievementRewardAck -= OnAck;
		}
	}

	protected void OnAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		RespAchievementId = _1;
		RespBagItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetHomeTravelAchievementRewardReq(m_achievementId);
	}
}
