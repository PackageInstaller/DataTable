using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueFinishGameNetTask : NetWorkTaskBase
{
	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public XiyouGameInfo GameInfo { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouFinishGameReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouFinishGameAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouFinishGameAck -= OnNetAck;
	}

	private void OnNetAck(int _1, XiyouGameInfo _1)
	{
		Result = _1;
		GameInfo = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
