using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATPanelRechageRebateUIController : OPATPanelBaseUIController
{
	public Transform m_timeGroup;

	public OPATPanelMissionsUIController m_missionsCtrl;

	public CommonUIStateController m_stateCtrl;

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			OperateActivityUIUtil.SetTimeGroup(m_timeGroup, _1, OperateActivityUIUtil.GetMissionUIState(_1));
			m_missionsCtrl.UpdateInfo(_1, m_onPanelItemClickCb);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_timeGroup = transform.Find("TimeGroup");
		m_missionsCtrl = gameObject.AddComponent<OPATPanelMissionsUIController>();
		m_stateCtrl = transform.GetComponent<CommonUIStateController>();
		m_stateCtrl.SetToUIStateExtra("Recharge");
	}
}
