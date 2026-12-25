using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaBattleReqNetTask : NetWorkTaskBase
{
	private int m_activityId;

	private ConfigDataUnrealSeaLevelInfo mCfgBattlesec;

	public UnRealSeaBattleReqNetTask(int p1, ConfigDataUnrealSeaLevelInfo p2)
	{
		m_activityId = p1;
		mCfgBattlesec = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaBattleStartAck += OnUnrealSeaBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnrealSeaBattleStartAck -= OnUnrealSeaBattleStartAck;
		}
	}

	private void OnUnrealSeaBattleStartAck(int p1, int p2, int p3)
	{
		m_result = p1;
		Stop();
		if (p1 == 0)
		{
			Singleton<HappeningManager>.Instance.StartUnRealSeaBattleHappening(mCfgBattlesec);
		}
		else
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaBattleStart(m_activityId, mCfgBattlesec.ID);
	}
}
