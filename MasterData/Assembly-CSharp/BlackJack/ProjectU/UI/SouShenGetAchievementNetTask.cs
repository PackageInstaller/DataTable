using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenGetAchievementNetTask : NetWorkTaskBase
{
	private SouShenAchieveType m_achieveType;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SouShenGetAchievementNetTask(SouShenAchieveType _1)
	{
		m_achieveType = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenAchievementGainRewardReq(m_achieveType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenAchievementGainRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenAchievementGainRewardAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
