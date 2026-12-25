using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class BattleNetTaskBase : NetWorkTaskBase
{
	public BattleNetTaskBase()
	{
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	protected virtual void OnMessageAck(int p1)
	{
		Result = p1;
		if (Result != 0 && Result != 1009 && Result != 1054)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
