using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BFPanelSignUIController : BFPanelBaseUIController
{
	private ConfigDataBackFlowActivity m_tempActivityInfo;

	private List<ActivityParam> m_tempList = new List<ActivityParam>();

	public Text m_timeText;

	public GameObject m_item;

	public GameObject m_itemGroup;

	protected override void OnInit()
	{
		base.OnInit();
		m_itemGroup = transform.Find("ListScrollView/Viewport/Content").gameObject;
		m_item = m_itemGroup.transform.GetChild(0).gameObject;
		m_timeText = transform.Find("TimeGroup/Text").GetComponent<Text>();
	}

	public override void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		base.UpdateInfo(p1);
		m_timeText.text = OperateBackFlowUtil.GetTimeStr();
		if (p1 != null && p1.OperationalActivityParms != null)
		{
			SetMissionCtrlInfo<BFItemSignUIController>(ActivityInfo, m_itemGroup, m_item, m_onPanelItemClickCb);
		}
	}

	private void SetMissionCtrlInfo<T>(ConfigDataBackFlowActivity p1, GameObject p2, GameObject p3, Action<ConfigDataBackFlowActivity, ActivityParam> p4) where T : Component, IBFItemMissionUIController
	{
		if (p1 == null || null == p2)
		{
			return;
		}
		m_tempActivityInfo = p1;
		m_tempList.Clear();
		m_tempList.AddRange(m_tempActivityInfo.OperationalActivityParms);
		m_tempList.Sort(SortMissionItem);
		GameObjectUtility.SetGameObjectChildrenActiveCount(p2.gameObject, m_tempList.Count);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			T itemCtrl = GetItemCtrl<T>(i, p2.transform, p3);
			if (null != itemCtrl)
			{
				itemCtrl.SetInfo(p1, m_tempList.get_Item(i), p4);
			}
		}
	}

	private int SortMissionItem(ActivityParam p1, ActivityParam p2)
	{
		int num = (OperateBackFlowUtil.HaveSignGotReward(m_tempActivityInfo, p1) ? 1 : 0);
		int num2 = (OperateBackFlowUtil.HaveSignGotReward(m_tempActivityInfo, p2) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_tempActivityInfo.OperationalActivityParms.IndexOf(p1) - m_tempActivityInfo.OperationalActivityParms.IndexOf(p2);
	}

	private T GetItemCtrl<T>(int p1, Transform p2, GameObject p3) where T : Component
	{
		if (p2.childCount > p1)
		{
			return p2.GetChild(p1).gameObject.GetOrAddComponent<T>();
		}
		return GameObjectInstanteUtil.Instantiate(p3, p2).GetOrAddComponent<T>();
	}
}
