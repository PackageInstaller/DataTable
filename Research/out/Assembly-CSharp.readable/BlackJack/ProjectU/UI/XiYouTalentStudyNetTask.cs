using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouTalentStudyNetTask : NetWorkTaskBase
{
	private int m_talentId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public XiYouTalentStudyNetTask(int p1)
	{
		m_talentId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouFacultyStudyReq(m_talentId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouFacultyStudyReq += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouFacultyStudyReq -= OnNetAck;
	}

	private void OnNetAck(int p1, int p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
