using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATBtnParentNewUIController : MonoBehaviour
{
	public Action<ILBOperationalActivityBase> EventToggleBtnClickCb;

	public Transform m_typeBtnParent;

	public Transform m_typeBtn;

	public Transform m_activtyBtnParent;

	public ScrollRect m_buttonScrollRect;

	private GameObjectPoolIns m_activityBtnPool;

	private ILBOperationalActivityBase m_lastSelectInfo;

	private readonly Dictionary<OperationalActivityBigType, int> BigTypesSortOrder = new Dictionary<OperationalActivityBigType, int>
	{
		{
			OperationalActivityBigType.OperationalActivityBigType_None,
			0
		},
		{
			OperationalActivityBigType.OperationalActivityBigType_Benefits,
			1
		},
		{
			OperationalActivityBigType.OperationalActivityBigType_Limit,
			2
		},
		{
			OperationalActivityBigType.OperationalActivityBigType_Hot,
			4
		},
		{
			OperationalActivityBigType.OperationalActivityBigType_HotSale,
			3
		}
	};

	private void Awake()
	{
		m_typeBtnParent = transform.Find("TypeButtonScrollView/Viewport/Content");
		m_typeBtn = m_typeBtnParent.GetChild(0);
		for (int i = 0; i < m_typeBtnParent.childCount; i++)
		{
			m_typeBtnParent.GetChild(i).gameObject.AddComponent<OPATBtnTypeUIController>();
		}
		m_activtyBtnParent = transform.Find("ButtonScrollView/Viewport/Content");
		m_buttonScrollRect = transform.Find("ButtonScrollView").GetComponent<ScrollRect>();
		OPATBtnActivityUIController oPATBtnActivityUIController = m_activtyBtnParent.GetChild(0).gameObject.AddComponent<OPATBtnActivityUIController>();
		m_activityBtnPool = new GameObjectPoolIns();
		m_activityBtnPool.Setup(oPATBtnActivityUIController.gameObject, m_activtyBtnParent.gameObject);
		m_activityBtnPool.m_list.Add(oPATBtnActivityUIController.gameObject);
		oPATBtnActivityUIController.SetActiveSafely(p2: false);
	}

	public void UpdateAllInfos(List<ILBOperationalActivityBase> p1, ILBOperationalActivityBase p2)
	{
		List<OperationalActivityBigType> typeLst = GetTypeLst(p1);
		typeLst.Sort((OperationalActivityBigType key2, OperationalActivityBigType key) => BigTypesSortOrder.get_Item(key) - BigTypesSortOrder.get_Item(key2));
		ulong num = 0uL;
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_typeBtnParent.gameObject, typeLst.Count);
		for (int num2 = 0; num2 < typeLst.Count; num2++)
		{
			if (m_typeBtnParent.childCount <= num2)
			{
				GameObjectInstanteUtil.Instantiate(m_typeBtn, m_typeBtnParent);
			}
			OPATBtnTypeUIController component = m_typeBtnParent.GetChild(num2).GetComponent<OPATBtnTypeUIController>();
			component.EventTypeBtnClickCb = OnTypeBtnClickCb;
			List<ulong> instanceIdsByType = GetInstanceIdsByType(p1, typeLst.get_Item(num2));
			component.UpdateInfo(instanceIdsByType);
			if (num2 == 0)
			{
				num = instanceIdsByType.get_Item(0);
			}
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = null;
		if (!p1.Contains(p2) && num != 0)
		{
			foreach (ILBOperationalActivityBase item in p1)
			{
				if (item._0024Eke() == num)
				{
					iLBOperationalActivityBase = item;
					break;
				}
			}
		}
		else
		{
			iLBOperationalActivityBase = p2;
		}
		if (iLBOperationalActivityBase != null)
		{
			OnActivityBtnClickCb(iLBOperationalActivityBase);
		}
		else
		{
			m_activityBtnPool.Deactive();
		}
	}

	public void UpdateInfo(ILBOperationalActivityBase p1)
	{
		ulong num = p1?._0024Eke() ?? 0;
		int childCount = m_typeBtnParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			OPATBtnTypeUIController component = m_typeBtnParent.GetChild(i).GetComponent<OPATBtnTypeUIController>();
			List<ulong> activityInstanceIds = component.m_activityInstanceIds;
			if (activityInstanceIds != null && activityInstanceIds.Contains(num))
			{
				component.UpdateInfo(activityInstanceIds);
				break;
			}
		}
		childCount = m_activtyBtnParent.childCount;
		for (int j = 0; j < childCount; j++)
		{
			OPATBtnActivityUIController component2 = m_activtyBtnParent.GetChild(j).GetComponent<OPATBtnActivityUIController>();
			if (component2.ActivityInstanceId == num)
			{
				component2.UpdateInfo(p1);
				break;
			}
		}
	}

	public void RefreshRedPoint()
	{
		int childCount = m_typeBtnParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_typeBtnParent.GetChild(i).GetComponent<OPATBtnTypeUIController>().RefreshRedPoint();
		}
		childCount = m_activtyBtnParent.childCount;
		for (int j = 0; j < childCount; j++)
		{
			m_activtyBtnParent.GetChild(j).GetComponent<OPATBtnActivityUIController>().RefreshRedPoint();
		}
	}

	public void SetSelectState(ILBOperationalActivityBase p1)
	{
		m_lastSelectInfo = p1;
		ulong item = p1?._0024Eke() ?? 0;
		int childCount = m_typeBtnParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			OPATBtnTypeUIController component = m_typeBtnParent.GetChild(i).GetComponent<OPATBtnTypeUIController>();
			if (component.m_activityInstanceIds != null && component.m_activityInstanceIds.Contains(item))
			{
				UpdateTypeBtnSelect(component.m_type);
				break;
			}
		}
	}

	private void OnTypeBtnClickCb(OPATBtnTypeUIController p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo((p1.m_activityInstanceIds != null && p1.m_activityInstanceIds.Count > 0) ? p1.m_activityInstanceIds.get_Item(0) : 0);
		OnActivityBtnClickCb(activityInfo);
		ResetButtonScrollPos(0, (p1.m_activityInstanceIds != null) ? p1.m_activityInstanceIds.Count : 0);
	}

	private void UpdateTypeBtnSelect(OperationalActivityBigType p1)
	{
		int childCount = m_typeBtnParent.childCount;
		List<ulong> list = null;
		for (int i = 0; i < childCount; i++)
		{
			OPATBtnTypeUIController component = m_typeBtnParent.GetChild(i).GetComponent<OPATBtnTypeUIController>();
			if (component.gameObject.activeInHierarchy)
			{
				component.UpdateSelect(p1);
				if (p1 == component.m_type)
				{
					list = component.m_activityInstanceIds;
				}
			}
		}
		m_activityBtnPool.Deactive();
		int num = list?.Count ?? 0;
		for (int j = 0; j < num; j++)
		{
			OPATBtnActivityUIController component2 = m_activityBtnPool.Allocate(out var _).gameObject.GetComponent<OPATBtnActivityUIController>();
			component2.EventActivityBtnClickCb = OnActivityBtnClickCb;
			component2.UpdateInfo(OperateActivityUIUtil.GetActivityInfo(list.get_Item(j)));
			component2.UpdateSelect(m_lastSelectInfo);
		}
	}

	private void OnActivityBtnClickCb(ILBOperationalActivityBase p1)
	{
		if (EventToggleBtnClickCb != null)
		{
			EventToggleBtnClickCb(p1);
		}
	}

	private List<OperationalActivityBigType> GetTypeLst(List<ILBOperationalActivityBase> p1)
	{
		List<OperationalActivityBigType> list = new List<OperationalActivityBigType>();
		if (p1 == null)
		{
			return list;
		}
		foreach (ILBOperationalActivityBase item in p1)
		{
			if (item != null && item._0024Fke() != null && !list.Contains(item._0024Fke().ActivityBigType))
			{
				list.Add(item._0024Fke().ActivityBigType);
			}
		}
		return list;
	}

	private List<ulong> GetInstanceIdsByType(List<ILBOperationalActivityBase> p1, OperationalActivityBigType p2)
	{
		List<ulong> list = new List<ulong>();
		if (p1 == null)
		{
			return list;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = p1.get_Item(i);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024Fke() != null && iLBOperationalActivityBase._0024Fke().ActivityBigType == p2)
			{
				list.Add(iLBOperationalActivityBase._0024Eke());
			}
		}
		return list;
	}

	private void ResetButtonScrollPos(int p1, int p2)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_buttonScrollRect.content);
		Vector2 size = m_buttonScrollRect.content.rect.size;
		Vector2 size2 = m_buttonScrollRect.viewport.rect.size;
		VerticalLayoutGroup component = m_activtyBtnParent.GetComponent<VerticalLayoutGroup>();
		m_buttonScrollRect.verticalNormalizedPosition = Mathf.Clamp01(1f - ((float)p1 / (float)p2 * (size.get_Item(1) - (float)component.padding.top - (float)component.padding.bottom + component.spacing) - component.spacing / 2f) / (size.get_Item(1) - size2.get_Item(1)));
	}
}
