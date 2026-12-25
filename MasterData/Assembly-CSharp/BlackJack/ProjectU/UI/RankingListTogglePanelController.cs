using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RankingListTogglePanelController : MonoBehaviour
{
	private List<RankingListToggleBigItemController> m_bigItemCtrls = new List<RankingListToggleBigItemController>();

	private GameObject m_ToggleParent;

	private GameObject ToggleParent
	{
		get
		{
			if (null == m_ToggleParent)
			{
				m_ToggleParent = transform.Find("Margin/ToggleScrollRect/ViewPort/ToggleGroup").gameObject;
			}
			return m_ToggleParent;
		}
	}

	public void InitBigAndSmallToggles<Tbig, Tsmall>(RankingListUIType[] p1, RankingListType[][] p2, Action<RankingListType, int> p3) where Tbig : RankingListToggleBigItemController where Tsmall : RankingListToggleChildItemController
	{
		m_bigItemCtrls.Clear();
		if (p1 == null || p2 == null || p1.Length != p2.Length)
		{
			Debug.LogError("RankingListTogglePanelController InitBigAndSmallToggles Error");
			return;
		}
		for (int i = 0; i < p1.Length; i++)
		{
			Tbig val = CreateOrGetToggleItemCtrl<Tbig>(i, p1[i], p3);
			if (!(null == val))
			{
				val.itemCtrls.Clear();
				RankingListType[] array = p2[i];
				for (int j = 0; j < array.Length; j++)
				{
					val.CreateOrGetToggleItem<Tsmall>(j).InitRankingListType(array[j], p3);
				}
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(ToggleParent, p1.Length);
	}

	public void InitBigAndSmallToggles<Tbig, Tsmall>(RankingListUIType[] p1, Action<int, Tbig> p2, Action<RankingListType, int> p3) where Tbig : RankingListToggleBigItemController where Tsmall : RankingListToggleChildItemController
	{
		m_bigItemCtrls.Clear();
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < p1.Length; i++)
		{
			Tbig val = CreateOrGetToggleItemCtrl<Tbig>(i, p1[i], p3);
			if (!(null == val))
			{
				val.itemCtrls.Clear();
				p2?.Invoke(i, val);
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(ToggleParent, p1.Length);
	}

	private T CreateOrGetToggleItemCtrl<T>(int p1, RankingListUIType p2, Action<RankingListType, int> p3) where T : RankingListToggleBigItemController
	{
		if (null == ToggleParent || ToggleParent.transform.childCount <= 0)
		{
			return null;
		}
		T val = null;
		val = ((p1 >= ToggleParent.transform.childCount) ? GameObjectUtility.CloneGameObject(ToggleParent.transform.GetChild(0).gameObject, ToggleParent.transform).GetOrAddComponent<T>() : ToggleParent.transform.GetChild(p1).gameObject.GetOrAddComponent<T>());
		val.SetActiveSafely(p2: true);
		val.InitToggleUIType(p2, p3);
		if (!m_bigItemCtrls.Contains(val))
		{
			m_bigItemCtrls.Add(val);
		}
		return val;
	}

	public bool SelectRankingList(RankingListType p1, int p2)
	{
		bool flag = false;
		for (int i = 0; i < m_bigItemCtrls.Count; i++)
		{
			flag |= m_bigItemCtrls.get_Item(i).SelectRankingList(p1, p2);
		}
		return flag;
	}

	public void ResetScrollPos()
	{
		RectTransform component = ToggleParent.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(component.anchoredPosition.x, 0f);
		foreach (RankingListToggleBigItemController bigItemCtrl in m_bigItemCtrls)
		{
			bigItemCtrl.ToggleOffItems();
		}
	}
}
