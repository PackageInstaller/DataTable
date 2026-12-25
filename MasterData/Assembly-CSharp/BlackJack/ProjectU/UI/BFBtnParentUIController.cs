using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BFBtnParentUIController : MonoBehaviour
{
	public Transform m_btnItemParent;

	public Transform m_btnItem;

	public event Action<ConfigDataBackFlowActivity> EventToggleBtnClickCb;

	private void Awake()
	{
		m_btnItemParent = transform;
		m_btnItem = m_btnItemParent.GetChild(0);
		m_btnItem.gameObject.AddComponent<BFBtnUIController>();
	}

	public void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		int childCount = m_btnItemParent.childCount;
		int num = -1;
		for (int i = 0; i < childCount; i++)
		{
			if (m_btnItemParent.GetChild(i).GetComponent<BFBtnUIController>().ActivityInfo == p1)
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_btnItemParent.GetChild(num).GetComponent<BFBtnUIController>().UpdateInfo(p1);
		}
	}

	public void UpdateAllInfos(List<ConfigDataBackFlowActivity> p1)
	{
		int num = p1?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_btnItemParent.gameObject, num);
		for (int i = 0; i < num; i++)
		{
			if (m_btnItemParent.childCount <= i)
			{
				GameObjectInstanteUtil.Instantiate(m_btnItem, m_btnItemParent);
			}
			BFBtnUIController component = m_btnItemParent.GetChild(i).GetComponent<BFBtnUIController>();
			component.m_onSelectActivity = OnItemBtnClick;
			component.UpdateInfo(p1.get_Item(i));
		}
	}

	public void SetSelectState(ConfigDataBackFlowActivity p1)
	{
		int childCount = m_btnItemParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_btnItemParent.GetChild(i).GetComponent<BFBtnUIController>().UpdateSelect(p1);
		}
	}

	private void OnItemBtnClick(ConfigDataBackFlowActivity p1)
	{
		if (EventToggleBtnClickCb != null)
		{
			EventToggleBtnClickCb(p1);
		}
	}
}
