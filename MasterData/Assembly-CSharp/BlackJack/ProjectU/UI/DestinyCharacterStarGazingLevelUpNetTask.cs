using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterStarGazingLevelUpNetTask : NetWorkTaskBase
{
	public Action<int, int, int> EventOnGetStargazingLevelUpAck;

	private int m_ChrID;

	private int m_StepID;

	public DestinyCharacterStarGazingLevelUpNetTask(int p1, int p2)
	{
		m_ChrID = p1;
		m_StepID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnStargazingLevelUpAck += OnLevelUpAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnStargazingLevelUpAck -= OnLevelUpAck;
		}
	}

	private void OnLevelUpAck(int p1, int p2, int p3)
	{
		Stop();
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		else if (EventOnGetStargazingLevelUpAck != null)
		{
			EventOnGetStargazingLevelUpAck(p1, p2, p3);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendStargazingLevelUpReq(m_ChrID, m_StepID);
	}
}
