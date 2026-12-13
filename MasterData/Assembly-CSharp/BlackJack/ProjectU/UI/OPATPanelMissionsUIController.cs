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

	public void UpdateInfo(ILBOperationalActivityBase _1, Action<ILBOperationalActivityBase, ActivityParam> _1)
	{
		if (_1 == null)
		{
			return;
		}
		m_tempInfo = _1;
		m_tempList.Clear();
		m_tempList.AddRange(_1._0024QIe().OperationalActivityParms);
		m_tempList.Sort(SortMissionItem);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			ActivityParam activityParam = m_tempList.get_Item(i);
			OPATItemMissionUIController itemCtrl = GetItemCtrl(i);
			if (itemCtrl != null)
			{
				itemCtrl.SetInfo(_1, activityParam, _1);
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_missionItemsParent.gameObject, m_tempList.Count);
	}

	private int SortMissionItem(ActivityParam _1, ActivityParam _1)
	{
		int num = ((OperateActivityUIUtil.GetMissionStatus(m_tempInfo, _1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		int num2 = ((OperateActivityUIUtil.GetMissionStatus(m_tempInfo, _1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_tempInfo._0024QIe().OperationalActivityParms.IndexOf(_1) - m_tempInfo._0024QIe().OperationalActivityParms.IndexOf(_1);
	}

	private OPATItemMissionUIController GetItemCtrl(int _1)
	{
		if (m_missionItemsParent.childCount > _1)
		{
			return m_missionItemsParent.GetChild(_1).GetComponent<OPATItemMissionUIController>();
		}
		return GameObjectInstanteUtil.Instantiate(m_missionItemPrefab, m_missionItemsParent).GetComponent<OPATItemMissionUIController>();
	}
}
