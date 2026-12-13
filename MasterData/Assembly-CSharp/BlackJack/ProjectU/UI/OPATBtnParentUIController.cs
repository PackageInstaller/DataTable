using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATBtnParentUIController : MonoBehaviour
{
	public RectTransform m_btnToggleParent;

	public Transform m_btnItemBGParent;

	public Transform m_btnItemParent;

	public Transform m_btnItemBG;

	public Transform m_btnItem;

	public event Action<ILBOperationalActivityBase> EventToggleBtnClickCb;

	private void Awake()
	{
		m_btnItemBGParent = transform.Find("ViewPort/ToggleGroup/ToggleGroupBGList");
		m_btnItemBG = m_btnItemBGParent.GetChild(0);
		m_btnItemBG.gameObject.AddComponent<OPATNewBtnBGUIController>();
		m_btnItemParent = transform.Find("ViewPort/ToggleGroup/ToggleGroupItemList");
		m_btnItem = m_btnItemParent.GetChild(0);
		m_btnItem.gameObject.AddComponent<OPATNewBtnUIController>();
		m_btnToggleParent = transform.Find("ViewPort/ToggleGroup").GetComponent<RectTransform>();
	}

	public void UpdateInfo(ILBOperationalActivityBase _1)
	{
		ulong num = _1?._0024PIe() ?? 0;
		int childCount = m_btnItemBGParent.childCount;
		int num2 = -1;
		for (int i = 0; i < childCount; i++)
		{
			if (m_btnItemBGParent.GetChild(i).GetComponent<OPATNewBtnBGUIController>().ActivityInstanceId == num)
			{
				num2 = i;
				break;
			}
		}
		if (num2 >= 0)
		{
			m_btnItemBGParent.GetChild(num2).GetComponent<OPATNewBtnBGUIController>().UpdateInfo(_1);
			m_btnItemParent.GetChild(num2).GetComponent<OPATNewBtnUIController>().UpdateInfo(_1);
		}
	}

	public void UpdateAllInfos(List<ILBOperationalActivityBase> _1)
	{
		int num = _1?.Count ?? 0;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_btnItemBGParent.gameObject, num);
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_btnItemParent.gameObject, num);
		m_btnToggleParent.anchoredPosition = Vector3.zero;
		for (int i = 0; i < num; i++)
		{
			if (m_btnItemBGParent.childCount <= i)
			{
				GameObjectInstanteUtil.Instantiate(m_btnItemBG, m_btnItemBGParent);
			}
			if (m_btnItemParent.childCount <= i)
			{
				GameObjectInstanteUtil.Instantiate(m_btnItem, m_btnItemParent);
			}
			OPATNewBtnBGUIController component = m_btnItemBGParent.GetChild(i).GetComponent<OPATNewBtnBGUIController>();
			OPATNewBtnUIController component2 = m_btnItemParent.GetChild(i).GetComponent<OPATNewBtnUIController>();
			component.m_onSelectActivity = OnItemBtnClick;
			component.UpdateInfo(_1.get_Item(i));
			component2.UpdateInfo(_1.get_Item(i));
		}
	}

	public void SetSelectState(ILBOperationalActivityBase _1)
	{
		int childCount = m_btnItemParent.childCount;
		_1?._0024PIe();
		for (int i = 0; i < childCount; i++)
		{
			m_btnItemParent.GetChild(i).GetComponent<OPATNewBtnUIController>().UpdateSelect(_1);
		}
	}

	private void OnItemBtnClick(ILBOperationalActivityBase _1)
	{
		if (EventToggleBtnClickCb != null)
		{
			EventToggleBtnClickCb(_1);
		}
	}
}
