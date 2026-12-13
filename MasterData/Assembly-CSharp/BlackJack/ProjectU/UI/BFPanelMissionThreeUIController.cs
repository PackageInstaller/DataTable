using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFPanelMissionThreeUIController : BFPanelBaseUIController
{
	public Transform m_group1;

	public Transform m_group2;

	public Transform m_group3;

	public Text m_timeTxt;

	protected override void OnInit()
	{
		base.OnInit();
		m_group1 = transform.Find("Group1");
		m_group2 = transform.Find("Group2");
		m_group3 = transform.Find("Group1 (1)");
		m_timeTxt = transform.Find("TimeGroup/Text").GetComponent<Text>();
		m_group1.gameObject.AddComponent<BFPanelMissionThreeItemController>();
		m_group2.gameObject.AddComponent<BFPanelMissionThreeItemController>();
		m_group3.gameObject.AddComponent<BFPanelMissionThreeItemController>();
	}

	public override void UpdateInfo(ConfigDataBackFlowActivity _1)
	{
		base.UpdateInfo(_1);
		if (_1 != null)
		{
			m_timeTxt.text = OperateBackFlowUtil.GetTimeStr();
			int num = Mathf.Min(_1.OperationalActivityParms.Count, 3);
			m_group1.SetActiveSafely(num > 0);
			m_group1.SetActiveSafely(num > 1);
			m_group1.SetActiveSafely(num > 2);
			if (num > 0)
			{
				m_group1.GetComponent<BFPanelMissionThreeItemController>().UpdateInfo(_1.OperationalActivityParms.get_Item(0).P1, OnMissionBtnClick);
			}
			if (num > 1)
			{
				m_group2.GetComponent<BFPanelMissionThreeItemController>().UpdateInfo(_1.OperationalActivityParms.get_Item(1).P1, OnMissionBtnClick);
			}
			if (num > 2)
			{
				m_group3.GetComponent<BFPanelMissionThreeItemController>().UpdateInfo(_1.OperationalActivityParms.get_Item(2).P1, OnMissionBtnClick);
			}
		}
	}

	private void OnMissionBtnClick(int _1)
	{
		if (m_onTaskMissionClick != null)
		{
			m_onTaskMissionClick(ActivityInfo, _1);
		}
	}
}
