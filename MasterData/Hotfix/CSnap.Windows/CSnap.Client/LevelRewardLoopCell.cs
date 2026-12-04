using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

public class LevelRewardLoopCell : AUISelectLoopCell
{
	public const string ComItemName = "ComItem";

	public const string FuncItemName = "LevelRewardFuncItem";

	public Action<int, int> OnClickItemCallback;

	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goSelect;

	[SerializeField]
	public GameObject goNewFunc;

	[SerializeField]
	public GameObject goLevel;

	[SerializeField]
	public CanvasGroup canvsGroupLevel;

	[SerializeField]
	public UITextMeshPro txtLv;

	[SerializeField]
	public UITextMeshPro txtLvStatic;

	[SerializeField]
	public GameObject goRectBlue;

	[SerializeField]
	public GameObject goRectGray;

	[SerializeField]
	public UIList_New list_reward;

	private List<ComItem> itemList;

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		goSelect.SetActive(IsSelect);
		if (button != null)
		{
			button.interactable = !isSelect;
		}
	}

	public override void OnInitCell()
	{
		base.OnInitCell();
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		if (itemList != null)
		{
			itemList.Clear();
			CollectionPool<List<ComItem>, ComItem>.Release(itemList);
			itemList = null;
		}
		list_reward.IdleAll();
	}

	public ComItem GetComItem(int index)
	{
		if (itemList == null)
		{
			itemList = CollectionPool<List<ComItem>, ComItem>.Get();
		}
		while (itemList.Count <= index)
		{
			GameObject gameObject = list_reward.AddMultiItem("ComItem");
			if (gameObject != null)
			{
				ComItem component = gameObject.GetComponent<ComItem>();
				component.SetClickItemAction(() =>
				{
					OnClickItem(index);
				});
				itemList.Add(component);
			}
		}
		return itemList.get_Item(index);
	}

	public void OnClickItem(int itemIdx)
	{
		OnClickItemCallback?.Invoke(_index, itemIdx);
	}
}
