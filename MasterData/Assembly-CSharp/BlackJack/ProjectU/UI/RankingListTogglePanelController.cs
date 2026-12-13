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

	public void InitBigAndSmallToggles<Tbig, Tsmall>(RankingListUIType[] _1, RankingListType[][] _1, Action<RankingListType, int> _1) where Tbig : RankingListToggleBigItemController where Tsmall : RankingListToggleChildItemController
	{
		m_bigItemCtrls.Clear();
		if (_1 == null || _1 == null || _1.Length != _1.Length)
		{
			Debug.LogError("RankingListTogglePanelController InitBigAndSmallToggles Error");
			return;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			Tbig val = CreateOrGetToggleItemCtrl<Tbig>(i, _1[i], _1);
			if (!(null == val))
			{
				val.itemCtrls.Clear();
				RankingListType[] array = _1[i];
				for (int j = 0; j < array.Length; j++)
				{
					val.CreateOrGetToggleItem<Tsmall>(j).InitRankingListType(array[j], _1);
				}
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(ToggleParent, _1.Length);
	}

	public void InitBigAndSmallToggles<Tbig, Tsmall>(RankingListUIType[] _1, Action<int, Tbig> _1, Action<RankingListType, int> _1) where Tbig : RankingListToggleBigItemController where Tsmall : RankingListToggleChildItemController
	{
		m_bigItemCtrls.Clear();
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			Tbig val = CreateOrGetToggleItemCtrl<Tbig>(i, _1[i], _1);
			if (!(null == val))
			{
				val.itemCtrls.Clear();
				_1?.Invoke(i, val);
			}
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(ToggleParent, _1.Length);
	}

	private T CreateOrGetToggleItemCtrl<T>(int _1, RankingListUIType _1, Action<RankingListType, int> _1) where T : RankingListToggleBigItemController
	{
		if (null == ToggleParent || ToggleParent.transform.childCount <= 0)
		{
			return null;
		}
		T val = null;
		val = ((_1 >= ToggleParent.transform.childCount) ? GameObjectUtility.CloneGameObject(ToggleParent.transform.GetChild(0).gameObject, ToggleParent.transform).GetOrAddComponent<T>() : ToggleParent.transform.GetChild(_1).gameObject.GetOrAddComponent<T>());
		val.SetActiveSafely(_1: true);
		val.InitToggleUIType(_1, _1);
		if (!m_bigItemCtrls.Contains(val))
		{
			m_bigItemCtrls.Add(val);
		}
		return val;
	}

	public bool SelectRankingList(RankingListType _1, int _1)
	{
		bool flag = false;
		for (int i = 0; i < m_bigItemCtrls.Count; i++)
		{
			flag |= m_bigItemCtrls.get_Item(i).SelectRankingList(_1, _1);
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
