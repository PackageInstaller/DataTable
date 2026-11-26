using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public class GridItemPool
{
	private GameObject mPrefabObj;

	private string mPrefabName;

	private int mInitCreateCount = 1;

	private List<LoopGridViewItem> mTmpPooledItemList = new List<LoopGridViewItem>();

	private List<LoopGridViewItem> mPooledItemList = new List<LoopGridViewItem>();

	private static int mCurItemIdCount;

	private RectTransform mItemParent;

	public void Init(GameObject prefabObj, int createCount, RectTransform parent)
	{
		mPrefabObj = prefabObj;
		mPrefabName = mPrefabObj.name;
		mInitCreateCount = createCount;
		mItemParent = parent;
		mPrefabObj.SetActive(value: false);
		for (int i = 0; i < mInitCreateCount; i++)
		{
			LoopGridViewItem item = CreateItem();
			RecycleItemReal(item);
		}
	}

	public LoopGridViewItem GetItem(int itemIndexForSearch)
	{
		mCurItemIdCount++;
		LoopGridViewItem loopGridViewItem = null;
		if (mTmpPooledItemList.Count > 0)
		{
			int count = mTmpPooledItemList.Count;
			for (int i = 0; i < count; i++)
			{
				if (mTmpPooledItemList.get_Item(i).ItemIndex == itemIndexForSearch)
				{
					loopGridViewItem = mTmpPooledItemList.get_Item(i);
					mTmpPooledItemList.RemoveAt(i);
					break;
				}
			}
			if (loopGridViewItem == null)
			{
				loopGridViewItem = mTmpPooledItemList.get_Item(count - 1);
				mTmpPooledItemList.RemoveAt(count - 1);
			}
			loopGridViewItem.gameObject.SetActive(value: true);
		}
		else
		{
			int count2 = mPooledItemList.Count;
			if (count2 == 0)
			{
				loopGridViewItem = CreateItem();
			}
			else
			{
				loopGridViewItem = mPooledItemList.get_Item(count2 - 1);
				mPooledItemList.RemoveAt(count2 - 1);
				loopGridViewItem.gameObject.SetActive(value: true);
			}
		}
		loopGridViewItem.ItemId = mCurItemIdCount;
		return loopGridViewItem;
	}

	public void DestroyAllItem()
	{
		ClearTmpRecycledItem();
		int count = mPooledItemList.Count;
		for (int i = 0; i < count; i++)
		{
			Object.DestroyImmediate(mPooledItemList.get_Item(i).gameObject);
		}
		mPooledItemList.Clear();
	}

	public LoopGridViewItem CreateItem()
	{
		GameObject result = AzurAssets.Instantiate(mPrefabObj, isAsync: false, mItemParent).Result;
		result.SetActive(value: true);
		RectTransform component = result.GetComponent<RectTransform>();
		component.localScale = Vector3.one;
		component.anchoredPosition3D = Vector3.zero;
		component.localEulerAngles = Vector3.zero;
		LoopGridViewItem component2 = result.GetComponent<LoopGridViewItem>();
		component2.ItemPrefabName = mPrefabName;
		return component2;
	}

	private void RecycleItemReal(LoopGridViewItem item)
	{
		item.gameObject.SetActive(value: false);
		mPooledItemList.Add(item);
	}

	public void RecycleItem(LoopGridViewItem item)
	{
		item.PrevItem = null;
		item.NextItem = null;
		mTmpPooledItemList.Add(item);
	}

	public void ClearTmpRecycledItem()
	{
		int count = mTmpPooledItemList.Count;
		if (count != 0)
		{
			for (int i = 0; i < count; i++)
			{
				RecycleItemReal(mTmpPooledItemList.get_Item(i));
			}
			mTmpPooledItemList.Clear();
		}
	}
}
