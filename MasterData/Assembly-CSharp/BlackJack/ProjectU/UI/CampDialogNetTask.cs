using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CampDialogNetTask : NetWorkTaskBase
{
	private int m_refreshInCampId;

	private int m_charInCampId;

	private int m_operationInCampId;

	private int m_selectIndex = -1;

	private int m_charId;

	public List<BagItem> m_rewardItems;

	public CampDialogNetTask(int _1, int _1, int _1 = -1)
	{
		m_operationInCampId = _1;
		m_charId = _1;
		m_selectIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCampsiteDialog += OnCampsiteDialog;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCampsiteDialog -= OnCampsiteDialog;
		}
	}

	protected void OnCampsiteDialog(int _1, int _1, int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_operationInCampId = _1;
		m_selectIndex = _1;
		m_charId = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCampsiteDialog(m_refreshInCampId, m_charInCampId, m_operationInCampId, m_selectIndex);
	}
}
