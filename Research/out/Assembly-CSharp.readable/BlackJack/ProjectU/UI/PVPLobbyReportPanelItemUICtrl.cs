using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyReportPanelItemUICtrl : ScrollItemBaseUIController
{
	public Action<PVPLobbyReportPanelItemUICtrl> EventOnUIItemUpdate;

	public Action<PVPLobbyReportPanelItemUICtrl> EventOnShareBtnClick;

	public Action<PVPLobbyReportPanelItemUICtrl> EventOnReplayBtnClick;

	public Action<PVPLobbyReportPanelItemUICtrl> EventOnCopyBtnClick;

	public Action<PVPLobbyReportPanelItemUICtrl> EventOnTeamInfoBtnClick;

	private PVPLobbyBattleReportInfo m_data;

	private new int m_itemIndex;

	private PVPBattleReportItemUIController m_itemCtrl;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./ViewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_infoBtn;

	public PVPLobbyBattleReportInfo Data => m_data;

	public new int ItemIndex => m_itemIndex;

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

	public void UpdateItem(PVPLobbyBattleReportInfo p1)
	{
		m_data = p1;
		if (m_data != null)
		{
			m_itemCtrl.RefreshUI(m_data.InstanceId, m_data.AttackerInfo, m_data.DefenderInfo, m_data.CreateTime, m_data.WinUserId);
			m_itemCtrl.SetModeText(GetPVPLobbyModeName(m_data.BattleMode));
			m_itemCtrl.SetIDActive(p1: false);
			m_shareBtn.SetActiveSafely(p2: false);
			m_infoBtn.SetActiveSafely(p2: false);
		}
	}

	public string GetPVPLobbyModeName(PVPLobbyBattleModeType p1)
	{
		switch (p1)
		{
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus:
			return StringTableId.StringTableId_PeakArenaPlusModeName.GetString();
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPNormal:
		case PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPBanPic:
			return StringTableId.StringTableId_PeakArenaModeName.GetString();
		default:
			return null;
		}
	}

	private new void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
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
