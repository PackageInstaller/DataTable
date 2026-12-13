using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerResetSubLevelFormationNetTask : NetWorkTaskBase
{
	private int m_subLevelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public JiuRuTowerResetSubLevelFormationNetTask(int _1)
	{
		m_subLevelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruTowerResetSubLevelFormationReq(m_subLevelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerResetSubLevelFormationAck += OnResetSubLevelFormationAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerResetSubLevelFormationAck -= OnResetSubLevelFormationAck;
	}

	private void OnResetSubLevelFormationAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
