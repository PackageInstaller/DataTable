using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MissionNetTask : NetWorkTaskBase
{
	public MissionNetTask()
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	protected virtual void OnMessageAck(int p1)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
