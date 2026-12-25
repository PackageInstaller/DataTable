using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelSevenDayUIController : OPATPanelBaseUIController
{
	protected ActivityParam m_selectMissionItem;

	public ButtonEx m_getBtn;

	public Transform[] m_dayItems;

	public Text m_loginDayTxt;

	public Transform m_itemGroup;

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		base.UpdateInfo(p1);
		if (p1 == null)
		{
			return;
		}
		ActivityParam activityParam = null;
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (i < m_dayItems.Length)
			{
				m_dayItems[i].GetComponent<OPATItemSevenDayUIController>().SetInfo(p1, operationalActivityParms.get_Item(i));
			}
			if (activityParam == null && CanGetReward(p1, operationalActivityParms.get_Item(i)))
			{
				activityParam = operationalActivityParms.get_Item(i);
			}
		}
		ActivityParam p2;
		if (m_selectMissionItem != null)
		{
			p2 = m_selectMissionItem;
		}
		else
		{
			p2 = ((activityParam != null) ? activityParam : p1._0024Fke().OperationalActivityParms.get_Item(0));
		}
		OnSelectDay(p2);
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
		OnSelectDay(null);
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_getBtn = transform.Find("GetButton").GetComponent<ButtonEx>();
		m_getBtn.onClick.AddListener(OnGetBtnClick);
		m_loginDayTxt = transform.Find("TextGroup/Text9").GetComponent<Text>();
		m_itemGroup = transform.Find("ItemGroup");
		int num = 7;
		m_dayItems = new Transform[num];
		for (int i = 1; i < num; i++)
		{
			m_dayItems[i - 1] = transform.Find("DayItem" + i);
		}
		m_dayItems[num - 1] = transform.Find("LastDayItem");
		for (int j = 0; j < num; j++)
		{
			m_dayItems[j].gameObject.AddComponent<OPATItemSevenDayUIController>().m_onPanelItemClickCb = OnSelectDay;
		}
	}

	private void OnSelectDay(ActivityParam p1)
	{
		OPATItemSevenDayUIController itemCtrler = GetItemCtrler(m_selectMissionItem);
		OPATItemSevenDayUIController itemCtrler2 = GetItemCtrler(p1);
		if (itemCtrler != null)
		{
			itemCtrler.SetSelect(p1: false);
		}
		if (itemCtrler2 != null)
		{
			itemCtrler2.SetSelect(p1: true);
		}
		m_selectMissionItem = p1;
		if (m_selectMissionItem != null)
		{
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, ActivityInfo, m_selectMissionItem);
			m_loginDayTxt.text = (OperateActivityUIUtil.GetMissionIndex(ActivityInfo, p1) + 1).ToString();
			bool flag = OperateActivityUIUtil.CanMissionGetReward(ActivityInfo, p1);
			string p2;
			if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, p1) == OperationalActivityMissionStatus.GetReward)
			{
				p2 = "Got";
			}
			else
			{
				p2 = (flag ? "Normal" : "Grey");
			}
			m_getBtn.interactable = flag;
			m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(p2);
		}
	}

	private OPATItemSevenDayUIController GetItemCtrler(ActivityParam p1)
	{
		int missionIndex = OperateActivityUIUtil.GetMissionIndex(ActivityInfo, p1);
		if (missionIndex < 0 || missionIndex >= m_dayItems.Length)
		{
			return null;
		}
		return m_dayItems[missionIndex].GetComponent<OPATItemSevenDayUIController>();
	}

	private void OnGetBtnClick()
	{
		if (m_selectMissionItem == null)
		{
			return;
		}
		Transform[] dayItems = m_dayItems;
		for (int i = 0; i < dayItems.Length; i++)
		{
			OPATItemSevenDayUIController component = dayItems[i].GetComponent<OPATItemSevenDayUIController>();
			if (component.ItemMissionInfo == m_selectMissionItem)
			{
				component.PlayGetAni();
			}
		}
		if (m_onPanelItemClickCb != null)
		{
			m_onPanelItemClickCb(ActivityInfo, m_selectMissionItem);
		}
	}

	private bool CanGetReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		bool flag = OperateActivityUIUtil.CanMissionGetReward(p1, p2);
		return (OperateActivityUIUtil.GetMissionStatus(p1, p2) != OperationalActivityMissionStatus.GetReward) & flag;
	}
}
