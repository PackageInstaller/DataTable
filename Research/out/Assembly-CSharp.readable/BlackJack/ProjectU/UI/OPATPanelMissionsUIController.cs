using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OPATPanelMissionsUIController : MonoBehaviour
{
	public Transform m_missionItemsParent;

	public Transform m_missionItemPrefab;

	private ILBOperationalActivityBase m_tempInfo;

	private List<ActivityParam> m_tempList = new List<ActivityParam>();

	private void Awake()
	{
		m_missionItemPrefab = transform.Find("ListScrollView/Viewport/Content/ListItem");
		m_missionItemsParent = transform.Find("ListScrollView/Viewport/Content");
		m_missionItemPrefab.gameObject.AddComponent<OPATItemMissionUIController>();
	}

	public void UpdateInfo(ILBOperationalActivityBase p1, Action<ILBOperationalActivityBase, ActivityParam> p2)
	{
		if (p1 == null)
		{
			return;
		}
		m_tempInfo = p1;
		m_tempList.Clear();
		m_tempList.AddRange(p1._0024Fke().OperationalActivityParms);
		m_tempList.Sort(SortMissionItem);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			ActivityParam p3 = m_tempList.get_Item(i);
			OPATItemMissionUIController itemCtrl = GetItemCtrl(i);
			if (itemCtrl != null)
			{
				itemCtrl.SetInfo(p1, p3, p2);
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_missionItemsParent.gameObject, m_tempList.Count);
	}

	private int SortMissionItem(ActivityParam p1, ActivityParam p2)
	{
		int num = ((OperateActivityUIUtil.GetMissionStatus(m_tempInfo, p1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		int num2 = ((OperateActivityUIUtil.GetMissionStatus(m_tempInfo, p2) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_tempInfo._0024Fke().OperationalActivityParms.IndexOf(p1) - m_tempInfo._0024Fke().OperationalActivityParms.IndexOf(p2);
	}

	private OPATItemMissionUIController GetItemCtrl(int p1)
	{
		if (m_missionItemsParent.childCount > p1)
		{
			return m_missionItemsParent.GetChild(p1).GetComponent<OPATItemMissionUIController>();
		}
		return GameObjectInstanteUtil.Instantiate(m_missionItemPrefab, m_missionItemsParent).GetComponent<OPATItemMissionUIController>();
	}
}
