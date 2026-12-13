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

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		if (_1 == null)
		{
			return;
		}
		ActivityParam activityParam = null;
		RepeatedField<ActivityParam> operationalActivityParms = _1._0024QIe().OperationalActivityParms;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (i < m_dayItems.Length)
			{
				m_dayItems[i].GetComponent<OPATItemSevenDayUIController>().SetInfo(_1, operationalActivityParms.get_Item(i));
			}
			if (activityParam == null && CanGetReward(_1, operationalActivityParms.get_Item(i)))
			{
				activityParam = operationalActivityParms.get_Item(i);
			}
		}
		ActivityParam activityParam2;
		if (m_selectMissionItem != null)
		{
			activityParam2 = m_selectMissionItem;
		}
		else
		{
			activityParam2 = ((activityParam != null) ? activityParam : _1._0024QIe().OperationalActivityParms.get_Item(0));
		}
		OnSelectDay(activityParam2);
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

	private void OnSelectDay(ActivityParam _1)
	{
		OPATItemSevenDayUIController itemCtrler = GetItemCtrler(m_selectMissionItem);
		OPATItemSevenDayUIController itemCtrler2 = GetItemCtrler(_1);
		if (itemCtrler != null)
		{
			itemCtrler.SetSelect(_1: false);
		}
		if (itemCtrler2 != null)
		{
			itemCtrler2.SetSelect(_1: true);
		}
		m_selectMissionItem = _1;
		if (m_selectMissionItem != null)
		{
			OperateActivityUIUtil.SetItemGroup(m_itemGroup, ActivityInfo, m_selectMissionItem);
			m_loginDayTxt.text = (OperateActivityUIUtil.GetMissionIndex(ActivityInfo, _1) + 1).ToString();
			bool flag = OperateActivityUIUtil.CanMissionGetReward(ActivityInfo, _1);
			string text;
			if (OperateActivityUIUtil.GetMissionStatus(ActivityInfo, _1) == OperationalActivityMissionStatus.GetReward)
			{
				text = "Got";
			}
			else
			{
				text = (flag ? "Normal" : "Grey");
			}
			m_getBtn.interactable = flag;
			m_getBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(text);
		}
	}

	private OPATItemSevenDayUIController GetItemCtrler(ActivityParam _1)
	{
		int missionIndex = OperateActivityUIUtil.GetMissionIndex(ActivityInfo, _1);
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

	private bool CanGetReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		bool flag = OperateActivityUIUtil.CanMissionGetReward(_1, _1);
		return (OperateActivityUIUtil.GetMissionStatus(_1, _1) != OperationalActivityMissionStatus.GetReward) & flag;
	}
}
