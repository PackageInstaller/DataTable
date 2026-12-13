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

	public DestinyCharacterStarGazingLevelUpNetTask(int _1, int _1)
	{
		m_ChrID = _1;
		m_StepID = _1;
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

	private void OnLevelUpAck(int _1, int _1, int _1)
	{
		Stop();
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
		else if (EventOnGetStargazingLevelUpAck != null)
		{
			EventOnGetStargazingLevelUpAck(_1, _1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendStargazingLevelUpReq(m_ChrID, m_StepID);
	}
}
