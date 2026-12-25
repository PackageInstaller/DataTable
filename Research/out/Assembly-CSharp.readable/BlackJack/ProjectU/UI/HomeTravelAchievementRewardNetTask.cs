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

	public HomeTravelAchievementRewardNetTask(int p1, int p2)
	{
		m_noteId = p1;
		m_achievementId = p2;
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

	protected void OnAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		RespAchievementId = p2;
		RespBagItems = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetHomeTravelAchievementRewardReq(m_achievementId);
	}
}
