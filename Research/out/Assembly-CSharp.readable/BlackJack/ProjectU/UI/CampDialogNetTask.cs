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

	public CampDialogNetTask(int p1, int p2, int p3 = -1)
	{
		m_operationInCampId = p1;
		m_charId = p2;
		m_selectIndex = p3;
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

	protected void OnCampsiteDialog(int p1, int p2, int p3, int p4, int p5, List<BagItem> p6)
	{
		Result = p1;
		m_operationInCampId = p4;
		m_selectIndex = p5;
		m_charId = p3;
		m_rewardItems = p6;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCampsiteDialog(m_refreshInCampId, m_charInCampId, m_operationInCampId, m_selectIndex);
	}
}
