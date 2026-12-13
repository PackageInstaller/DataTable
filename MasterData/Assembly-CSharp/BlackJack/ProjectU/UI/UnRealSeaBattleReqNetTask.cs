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

	public UnRealSeaBattleReqNetTask(int _1, ConfigDataUnrealSeaLevelInfo _1)
	{
		m_activityId = _1;
		mCfgBattlesec = _1;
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

	private void OnUnrealSeaBattleStartAck(int _1, int _1, int _1)
	{
		m_result = _1;
		Stop();
		if (_1 == 0)
		{
			Singleton<HappeningManager>.Instance.StartUnRealSeaBattleHappening(mCfgBattlesec);
		}
		else
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaBattleStart(m_activityId, mCfgBattlesec.ID);
	}
}
