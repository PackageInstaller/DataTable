using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RankingListToggleBigItemController : MonoBehaviour
{
	private Action<RankingListType, int> m_onSelectRankingList;

	private List<RankingListToggleChildItemController> m_itemCtrls = new List<RankingListToggleChildItemController>();

	public ToggleEx ToggleUI;

	public GameObject ToggleGroupParent;

	public ToggleGroup Togglegroup;

	public List<RankingListToggleChildItemController> itemCtrls => m_itemCtrls;

	public RankingListUIType ToggleUIType { get; private set; }

	public virtual void InitToggleUIType(RankingListUIType _1, Action<RankingListType, int> _1)
	{
		if (null == ToggleUI)
		{
			ToggleUI = transform.Find("ArenaButton").GetComponent<ToggleEx>();
			ToggleGroupParent = transform.Find("Group").gameObject;
			Togglegroup = transform.Find("Group/ToggleItem").GetComponent<ToggleGroup>();
		}
		ToggleUIType = _1;
		m_onSelectRankingList = _1;
		ToggleOffItems();
		ToggleGroupParent.SetActiveSafely(_1: false);
		GameObjectUtility.SetGameObjectChildrenActiveCount(Togglegroup.gameObject, 0);
		ToggleUI.onValueChanged.RemoveListener(OnSelectRankingListUIType);
		ToggleUI.onValueChanged.AddListener(OnSelectRankingListUIType);
		ToggleUI.OnClickBefore = OnToggleClick;
	}

	public T CreateOrGetToggleItem<T>(int _1) where T : RankingListToggleChildItemController
	{
		if (null == Togglegroup || Togglegroup.transform.childCount <= 0)
		{
			return null;
		}
		T val = null;
		val = ((_1 >= Togglegroup.transform.childCount) ? GameObjectUtility.CloneGameObject(Togglegroup.transform.GetChild(0).gameObject, Togglegroup.transform).GetOrAddComponent<T>() : Togglegroup.transform.GetChild(_1).gameObject.GetOrAddComponent<T>());
		val.SetActiveSafely(_1: true);
		if (!m_itemCtrls.Contains(val))
		{
			m_itemCtrls.Add(val);
		}
		return val;
	}

	public bool SelectRankingList(RankingListType _1, int _1)
	{
		RankingListToggleChildItemController rankingListToggleChildItemController = m_itemCtrls.Find((RankingListToggleChildItemController rankingListToggleChildItemController2) => rankingListToggleChildItemController2.RankingListType == _1 && rankingListToggleChildItemController2.RankingParam == _1);
		bool flag = null != rankingListToggleChildItemController;
		if (flag)
		{
			ToggleUI.isOn = true;
			rankingListToggleChildItemController.Select();
			return flag;
		}
		ToggleOffItems();
		return flag;
	}

	public void ToggleOffItems()
	{
		bool activeSelf = ToggleGroupParent.activeSelf;
		bool activeSelf2 = Togglegroup.gameObject.activeSelf;
		ToggleGroupParent.SetActiveSafely(_1: true);
		Togglegroup.SetActiveSafely(_1: true);
		Togglegroup.SetAllTogglesOff();
		ToggleGroupParent.SetActiveSafely(activeSelf);
		Togglegroup.SetActiveSafely(activeSelf2);
	}

	private void OnSelectRankingListUIType(bool _1)
	{
		if (!_1)
		{
			SetToggleGroupActive(_1: false);
		}
	}

	private bool OnToggleClick()
	{
		SetToggleGroupActive(!ToggleGroupParent.activeSelf);
		return true;
	}

	private void SetToggleGroupActive(bool _1)
	{
		ToggleGroupParent.SetActiveSafely(_1);
	}
}
