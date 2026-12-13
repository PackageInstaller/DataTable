using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterSelectBigStarNetTask : NetWorkTaskBase
{
	public Action<int, int, List<int>, List<BagItem>> EventOnGetAchieveAllRwdAck;

	private int m_ChrID;

	private int m_StepID;

	public DestinyCharacterSelectBigStarNetTask(int _1, int _1)
	{
		m_ChrID = _1;
		m_StepID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBigStarStepSelectAck += OnBigStarSelectAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBigStarStepSelectAck -= OnBigStarSelectAck;
		}
	}

	private void OnBigStarSelectAck(int _1)
	{
		Result = _1;
		Stop();
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBigStarStepSelectReq(m_ChrID, m_StepID);
	}
}
