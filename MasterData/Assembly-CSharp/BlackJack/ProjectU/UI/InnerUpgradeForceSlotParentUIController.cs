using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceSlotParentUIController : MonoBehaviour
{
	private List<List<int>> m_layIds = new List<List<int>>();

	private List<ENInnerUpgradeForceUnitUIState> m_tempLineUIStates;

	private int[][] m_pointOutLineIdxs;

	private int[][] m_pointInLineIdxs;

	private int m_selectSlotId = -1;

	public Transform m_prefab;

	public Transform m_availableEffectPrefab;

	public Transform m_completeEffectPrefab;

	public Transform m_resultEffectPrefab;

	public Transform m_failEffectPrefab;

	public Transform m_pointParent;

	public Transform m_lineParent;

	public event Action<int> EventLightUnitBtnClick;

	private void Awake()
	{
		m_pointParent = transform.Find("DummyGroup");
		m_lineParent = transform.Find("LineGroup");
		m_pointOutLineIdxs = new int[m_pointParent.childCount][];
		m_pointInLineIdxs = new int[m_pointParent.childCount][];
		m_pointOutLineIdxs[0] = new int[3] { 0, 1, 2 };
		m_pointInLineIdxs[0] = new int[0];
		m_pointOutLineIdxs[1] = new int[1] { 3 };
		m_pointInLineIdxs[1] = new int[1];
		m_pointOutLineIdxs[2] = new int[2] { 4, 5 };
		m_pointInLineIdxs[2] = new int[1] { 1 };
		m_pointOutLineIdxs[3] = new int[1] { 6 };
		m_pointInLineIdxs[3] = new int[1] { 2 };
		m_pointOutLineIdxs[4] = new int[2] { 7, 8 };
		m_pointInLineIdxs[4] = new int[2] { 3, 4 };
		m_pointOutLineIdxs[5] = new int[2] { 9, 10 };
		m_pointInLineIdxs[5] = new int[2] { 5, 6 };
		m_pointOutLineIdxs[6] = new int[1] { 11 };
		m_pointInLineIdxs[6] = new int[1] { 7 };
		m_pointOutLineIdxs[7] = new int[2] { 12, 13 };
		m_pointInLineIdxs[7] = new int[2] { 8, 9 };
		m_pointOutLineIdxs[8] = new int[1] { 14 };
		m_pointInLineIdxs[8] = new int[1] { 10 };
		m_pointOutLineIdxs[9] = new int[2] { 15, 16 };
		m_pointInLineIdxs[9] = new int[2] { 11, 12 };
		m_pointOutLineIdxs[10] = new int[2] { 17, 18 };
		m_pointInLineIdxs[10] = new int[2] { 13, 14 };
		m_pointOutLineIdxs[11] = new int[1] { 19 };
		m_pointInLineIdxs[11] = new int[1] { 15 };
		m_pointOutLineIdxs[12] = new int[2] { 20, 21 };
		m_pointInLineIdxs[12] = new int[2] { 16, 17 };
		m_pointOutLineIdxs[13] = new int[1] { 22 };
		m_pointInLineIdxs[13] = new int[1] { 18 };
		m_pointOutLineIdxs[14] = new int[2] { 23, 24 };
		m_pointInLineIdxs[14] = new int[2] { 19, 20 };
		m_pointOutLineIdxs[15] = new int[2] { 25, 26 };
		m_pointInLineIdxs[15] = new int[2] { 21, 22 };
		m_pointOutLineIdxs[16] = new int[1] { 27 };
		m_pointInLineIdxs[16] = new int[1] { 23 };
		m_pointOutLineIdxs[17] = new int[1] { 28 };
		m_pointInLineIdxs[17] = new int[2] { 24, 25 };
		m_pointOutLineIdxs[18] = new int[1] { 29 };
		m_pointInLineIdxs[18] = new int[1] { 26 };
		m_pointOutLineIdxs[19] = new int[0];
		m_pointInLineIdxs[19] = new int[3] { 27, 28, 29 };
		int[] array = m_pointInLineIdxs[m_pointInLineIdxs.Length - 1];
		m_tempLineUIStates = new List<ENInnerUpgradeForceUnitUIState>(array[array.Length - 1] + 1);
		for (int i = 0; i < array[array.Length - 1] + 1; i++)
		{
			m_tempLineUIStates.Add(ENInnerUpgradeForceUnitUIState.PostChoose);
		}
	}

	public void SetSlotPrefab(Transform p1, Transform p2, Transform p3, Transform p4, Transform p5)
	{
		m_prefab = p1;
		m_availableEffectPrefab = p2;
		m_completeEffectPrefab = p3;
		m_resultEffectPrefab = p4;
		m_failEffectPrefab = p5;
	}

	public void Close()
	{
		m_selectSlotId = -1;
	}

	public void UpdateView(int p1, InnerForceRefinedInfo p2, bool p3)
	{
		for (int i = 0; i < m_tempLineUIStates.Count; i++)
		{
			m_tempLineUIStates.set_Item(i, ENInnerUpgradeForceUnitUIState.PostChoose);
		}
		InnerUpgradeForceSlotItemUIController innerUpgradeForceSlotItemUIController = null;
		for (int j = 0; j < m_pointParent.transform.childCount; j++)
		{
			InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = ((p2 != null && p2.UnitInfos != null && p2.UnitInfos.Count > j) ? p2.UnitInfos.get_Item(j) : null);
			ENInnerUpgradeForceUnitUIState eNInnerUpgradeForceUnitUIState = ((innerForceRefinedUnitInfo != null && !innerForceRefinedUnitInfo.IsEmpty) ? GetUnitUIState(p2, innerForceRefinedUnitInfo) : ENInnerUpgradeForceUnitUIState.Hide);
			InnerUpgradeForceSlotItemUIController innerUpgradeForceSlotItemUIController2 = null;
			if (m_pointParent.GetChild(j).childCount > 0)
			{
				innerUpgradeForceSlotItemUIController2 = m_pointParent.GetChild(j).GetChild(0).GetComponent<InnerUpgradeForceSlotItemUIController>();
			}
			else if (eNInnerUpgradeForceUnitUIState != ENInnerUpgradeForceUnitUIState.Hide)
			{
				innerUpgradeForceSlotItemUIController2 = GameObjectUtility.CreateObject(m_prefab.gameObject, m_pointParent.GetChild(j)).AddComponent<InnerUpgradeForceSlotItemUIController>();
				innerUpgradeForceSlotItemUIController2.EventOnSelect += OnSelectItem;
				innerUpgradeForceSlotItemUIController2.EventOnUpgrade += OnClickItem;
				innerUpgradeForceSlotItemUIController2.SetSlotPrefab(m_availableEffectPrefab, m_completeEffectPrefab, m_resultEffectPrefab, m_failEffectPrefab);
			}
			UpdateLineState(j, eNInnerUpgradeForceUnitUIState);
			if (null != innerUpgradeForceSlotItemUIController2)
			{
				innerUpgradeForceSlotItemUIController2.UpdateView(p1, innerForceRefinedUnitInfo?.SlotId ?? (-1), eNInnerUpgradeForceUnitUIState, m_selectSlotId);
			}
			if (null != innerUpgradeForceSlotItemUIController2 && eNInnerUpgradeForceUnitUIState == ENInnerUpgradeForceUnitUIState.Available)
			{
				innerUpgradeForceSlotItemUIController = innerUpgradeForceSlotItemUIController2;
			}
		}
		UpdateLineStates();
		if (p3 && null != innerUpgradeForceSlotItemUIController)
		{
			Vector3 vector = transform.worldToLocalMatrix.MultiplyPoint3x4(innerUpgradeForceSlotItemUIController.transform.position);
			float num = transform.parent.GetComponent<RectTransform>().rect.size.y / 2f;
			float num2 = num - vector.y;
			float y = ((Mathf.Abs(num2 - transform.localPosition.y) >= num) ? num2 : transform.localPosition.y);
			transform.localPosition = new Vector3(transform.localPosition.x, y, transform.localPosition.z);
		}
	}

	public void GetSkillActiveEffects(List<UIPlayingEffectInfo> p1, int p2, bool p3 = true)
	{
		for (int i = 0; i < m_pointParent.transform.childCount; i++)
		{
			if (m_pointParent.GetChild(i).childCount > 0)
			{
				InnerUpgradeForceSlotItemUIController component = m_pointParent.GetChild(i).GetChild(0).GetComponent<InnerUpgradeForceSlotItemUIController>();
				InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = ((null != component) ? component.UnitInfo : null);
				if (innerForceRefinedUnitInfo != null && innerForceRefinedUnitInfo.SlotId == p2)
				{
					component.GetActiveEffects(p1, p3);
					m_selectSlotId = ((innerForceRefinedUnitInfo.IsLight && m_selectSlotId == p2) ? (-1) : m_selectSlotId);
				}
			}
		}
	}

	private void UpdateLineState(int p1, ENInnerUpgradeForceUnitUIState p2)
	{
		if (p1 >= m_pointParent.childCount)
		{
			return;
		}
		int[] array = ((p1 < m_pointInLineIdxs.Length) ? m_pointInLineIdxs[p1] : null);
		int[] array2 = ((p1 < m_pointOutLineIdxs.Length) ? m_pointOutLineIdxs[p1] : null);
		ENInnerUpgradeForceUnitUIState eNInnerUpgradeForceUnitUIState = ENInnerUpgradeForceUnitUIState.PostChoose;
		ENInnerUpgradeForceUnitUIState eNInnerUpgradeForceUnitUIState2 = ENInnerUpgradeForceUnitUIState.PostChoose;
		switch (p2)
		{
		case ENInnerUpgradeForceUnitUIState.Hide:
		case ENInnerUpgradeForceUnitUIState.CantReach:
			eNInnerUpgradeForceUnitUIState = (eNInnerUpgradeForceUnitUIState2 = ENInnerUpgradeForceUnitUIState.Hide);
			break;
		case ENInnerUpgradeForceUnitUIState.Available:
			eNInnerUpgradeForceUnitUIState = ENInnerUpgradeForceUnitUIState.Available;
			eNInnerUpgradeForceUnitUIState2 = ENInnerUpgradeForceUnitUIState.PostChoose;
			break;
		case ENInnerUpgradeForceUnitUIState.Complete:
			eNInnerUpgradeForceUnitUIState = ENInnerUpgradeForceUnitUIState.Complete;
			eNInnerUpgradeForceUnitUIState2 = ENInnerUpgradeForceUnitUIState.Complete;
			break;
		case ENInnerUpgradeForceUnitUIState.PostChoose:
			eNInnerUpgradeForceUnitUIState = (eNInnerUpgradeForceUnitUIState2 = ENInnerUpgradeForceUnitUIState.PostChoose);
			break;
		}
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (m_tempLineUIStates.get_Item(array[i]) > eNInnerUpgradeForceUnitUIState)
				{
					m_tempLineUIStates.set_Item(array[i], eNInnerUpgradeForceUnitUIState);
				}
			}
		}
		if (array2 == null)
		{
			return;
		}
		for (int j = 0; j < array2.Length; j++)
		{
			if (m_tempLineUIStates.get_Item(array2[j]) > eNInnerUpgradeForceUnitUIState2)
			{
				m_tempLineUIStates.set_Item(array2[j], eNInnerUpgradeForceUnitUIState2);
			}
		}
	}

	private void UpdateLineStates()
	{
		for (int i = 0; i < m_lineParent.childCount; i++)
		{
			string p = "Inactive";
			ENInnerUpgradeForceUnitUIState eNInnerUpgradeForceUnitUIState = ENInnerUpgradeForceUnitUIState.CantReach;
			if (i < m_tempLineUIStates.Count)
			{
				eNInnerUpgradeForceUnitUIState = m_tempLineUIStates.get_Item(i);
			}
			switch (eNInnerUpgradeForceUnitUIState)
			{
			case ENInnerUpgradeForceUnitUIState.Hide:
				p = "None";
				break;
			case ENInnerUpgradeForceUnitUIState.Complete:
				p = "Activate";
				break;
			case ENInnerUpgradeForceUnitUIState.PostChoose:
				p = "Inactive";
				break;
			case ENInnerUpgradeForceUnitUIState.Available:
				p = "Available";
				break;
			}
			m_lineParent.GetChild(i).GetComponent<CommonUIStateController>().SetToUIStateExtra(p, p2: false, p3: false);
		}
	}

	private ENInnerUpgradeForceUnitUIState GetUnitUIState(InnerForceRefinedInfo p1, InnerForceRefinedUnitInfo p2)
	{
		if (p2 == null || p1 == null)
		{
			return ENInnerUpgradeForceUnitUIState.CantReach;
		}
		if (p2.IsLight)
		{
			return ENInnerUpgradeForceUnitUIState.Complete;
		}
		ConfigDataInnerForceRefinedSlotInfo configDataInnerForceRefinedSlotInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedSlotInfo(p2.SlotId);
		if (p2 == null || configDataInnerForceRefinedSlotInfo == null || configDataInnerForceRefinedSlotInfo.PreSlotId.Count < 1)
		{
			return ENInnerUpgradeForceUnitUIState.Available;
		}
		foreach (int sameLayerId in GetSameLayerIds(p2))
		{
			if (p1.UnitInfos.get_Item(sameLayerId).IsLight)
			{
				return ENInnerUpgradeForceUnitUIState.CantReach;
			}
		}
		foreach (int item in configDataInnerForceRefinedSlotInfo.PreSlotId)
		{
			if (p1.UnitInfos.get_Item(item).IsLight)
			{
				return ENInnerUpgradeForceUnitUIState.Available;
			}
		}
		foreach (int item2 in configDataInnerForceRefinedSlotInfo.PreSlotId)
		{
			if (GetUnitUIState(p1, p1.UnitInfos.get_Item(item2)) != ENInnerUpgradeForceUnitUIState.CantReach)
			{
				return ENInnerUpgradeForceUnitUIState.PostChoose;
			}
		}
		return ENInnerUpgradeForceUnitUIState.CantReach;
	}

	private List<int> GetSameLayerIds(InnerForceRefinedUnitInfo p1)
	{
		if (p1 == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (m_layIds.Count < 1)
		{
			m_layIds.Add(new List<int> { 0 });
			for (int i = 0; i < 20; i++)
			{
				List<int> list = m_layIds.get_Item(i);
				if (list == null || list.Count < 1)
				{
					break;
				}
				List<int> list2 = new List<int>();
				foreach (int item in list)
				{
					foreach (int innerForceRefinedNextSlot in ConfigDataLoader.Instance.GetInnerForceRefinedNextSlots(item))
					{
						if (!list2.Contains(innerForceRefinedNextSlot))
						{
							list2.Add(innerForceRefinedNextSlot);
						}
					}
				}
				m_layIds.Add(list2);
			}
		}
		foreach (List<int> layId in m_layIds)
		{
			if (layId.Contains(p1.SlotId))
			{
				return layId;
			}
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private void OnSelectItem(InnerForceRefinedUnitInfo p1)
	{
		for (int i = 0; i < m_pointParent.transform.childCount; i++)
		{
			if (m_pointParent.GetChild(i).childCount > 0)
			{
				InnerUpgradeForceSlotItemUIController component = m_pointParent.GetChild(i).GetChild(0).GetComponent<InnerUpgradeForceSlotItemUIController>();
				if (null != component)
				{
					component.Select(component.UnitInfo == p1);
				}
			}
		}
		m_selectSlotId = p1?.SlotId ?? (-1);
	}

	private void OnClickItem(InnerForceRefinedUnitInfo p1)
	{
		if (p1 != null && EventLightUnitBtnClick != null)
		{
			EventLightUnitBtnClick(p1.SlotId);
		}
	}
}
