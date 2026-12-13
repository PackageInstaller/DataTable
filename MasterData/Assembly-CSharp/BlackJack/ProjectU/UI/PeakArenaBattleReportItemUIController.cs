using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;

namespace BlackJack.ProjectU.UI;

public class PeakArenaBattleReportItemUIController : UIControllerBase
{
	public Action<PeakArenaBattleReportItemUIController> EventOnUIItemUpdate;

	public Action<PeakArenaBattleReportItemUIController> EventOnShareBtnClick;

	public Action<PeakArenaBattleReportItemUIController> EventOnReplayBtnClick;

	public Action<PeakArenaBattleReportItemUIController> EventOnCopyBtnClick;

	public Action<PeakArenaBattleReportItemUIController> EventOnTeamInfoBtnClick;

	private int m_itemIndex;

	private PVPBattleReportItemUIController m_itemCtrl;

	private PeakArenaBattleReportItemData m_data;

	public int ItemIndex => m_itemIndex;

	public PeakArenaBattleReportItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GetComponent<PoolObject>().EventOnScrollCellIndex += ScrollCellIndex;
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<PVPBattleReportItemUIController>(gameObject);
		PVPBattleReportItemUIController itemCtrl = m_itemCtrl;
		itemCtrl.EventOnCopyBtnClick = (Action)Delegate.Combine(itemCtrl.EventOnCopyBtnClick, new Action(OnCopyBtnClick));
		PVPBattleReportItemUIController itemCtrl2 = m_itemCtrl;
		itemCtrl2.EventOnReplayBtnClick = (Action)Delegate.Combine(itemCtrl2.EventOnReplayBtnClick, new Action(OnReplayBtnClick));
		PVPBattleReportItemUIController itemCtrl3 = m_itemCtrl;
		itemCtrl3.EventOnShareBtnClick = (Action)Delegate.Combine(itemCtrl3.EventOnShareBtnClick, new Action(OnShareBtnClick));
		PVPBattleReportItemUIController itemCtrl4 = m_itemCtrl;
		itemCtrl4.EventOnTeamInfoBtnClick = (Action)Delegate.Combine(itemCtrl4.EventOnTeamInfoBtnClick, new Action(OnTeamInfoBtnClick));
	}

	public void RefreshUI(PeakArenaBattleReportItemData _1)
	{
		m_data = _1;
		if (m_data != null && m_data.reportInfo != null)
		{
			m_itemCtrl.RefreshUI(m_data.reportInfo.InstanceId, m_data.reportInfo.AttackerInfo, m_data.reportInfo.DefenderInfo, m_data.reportInfo.CreateTime, m_data.reportInfo.WinUserId);
			m_itemCtrl.SetModeText(PeakArenaUtils.GetBattleModeName((BattleType)m_data.reportInfo.BattleType, m_data.reportInfo.BattleMode));
		}
	}

	private void ScrollCellIndex(int _1)
	{
		m_itemIndex = _1;
		if (EventOnUIItemUpdate != null)
		{
			EventOnUIItemUpdate(this);
		}
	}

	private void OnShareBtnClick()
	{
		if (EventOnShareBtnClick != null)
		{
			EventOnShareBtnClick(this);
		}
	}

	private void OnReplayBtnClick()
	{
		if (EventOnReplayBtnClick != null)
		{
			EventOnReplayBtnClick(this);
		}
	}

	private void OnCopyBtnClick()
	{
		if (EventOnCopyBtnClick != null)
		{
			EventOnCopyBtnClick(this);
		}
	}

	private void OnTeamInfoBtnClick()
	{
		if (EventOnTeamInfoBtnClick != null)
		{
			EventOnTeamInfoBtnClick(this);
		}
	}
}
