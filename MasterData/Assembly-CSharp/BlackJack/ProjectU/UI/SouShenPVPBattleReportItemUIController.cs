using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenPVPBattleReportItemUIController : ScrollItemBaseUIController
{
	private SouShenPVPBattleReportInfo m_data;

	public Action<UIControllerBase> EventOnShareBtnClick;

	public Action<UIControllerBase> EventOnReplayBtnClick;

	private PVPBattleReportItemUIController m_itemCtrl;

	public SouShenPVPBattleReportInfo Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<PVPBattleReportItemUIController>(gameObject);
		PVPBattleReportItemUIController itemCtrl = m_itemCtrl;
		itemCtrl.EventOnReplayBtnClick = (Action)Delegate.Combine(itemCtrl.EventOnReplayBtnClick, new Action(OnReplayBtnClick));
		PVPBattleReportItemUIController itemCtrl2 = m_itemCtrl;
		itemCtrl2.EventOnShareBtnClick = (Action)Delegate.Combine(itemCtrl2.EventOnShareBtnClick, new Action(OnShareBtnClick));
	}

	public void UpdateItem(SouShenPVPBattleReportInfo _1)
	{
		m_data = _1;
		if (m_data != null)
		{
			m_itemCtrl.RefreshUI(m_data.InstanceId, m_data.AttackerInfo, m_data.DefenderInfo, m_data.CreateTime, m_data.WinUserId);
			m_itemCtrl.SetModeText(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenPvpBattleReportModeName));
			m_itemCtrl.SetIDActive(_1: false);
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
}
