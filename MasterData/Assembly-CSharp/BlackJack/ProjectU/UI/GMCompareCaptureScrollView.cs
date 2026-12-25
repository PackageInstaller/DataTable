using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMCompareCaptureScrollView : UIControllerBase
{
	public EasyObjectPool m_objectPool;

	public List<GMCompareConfigInfo> m_compareConfigInfos;

	public LoopVerticalScrollRect m_loopVerticalScrollRect;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_loopVerticalScrollRect = GetComponent<LoopVerticalScrollRect>();
		m_objectPool = GetComponent<EasyObjectPool>();
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_objectPool.CreatePools();
		m_objectPool.poolInfo[0].prefab.SetActiveSafely(p2: false);
	}

	public void ShowItemList(List<GMCompareConfigInfo> p1)
	{
		m_compareConfigInfos = p1;
		m_loopVerticalScrollRect.totalCount = m_compareConfigInfos.Count;
		m_loopVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GMCompareConfigDataItemUI gMCompareConfigDataItemUI = GameObjectUtility.AddControllerToGameObject<GMCompareConfigDataItemUI>(p2);
		gMCompareConfigDataItemUI.Init(gMCompareConfigDataItemUI);
		gMCompareConfigDataItemUI.EventOnUIItemNeedFill = OnUIItemNeedFill;
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GMCompareConfigDataItemUI gMCompareConfigDataItemUI = p1 as GMCompareConfigDataItemUI;
		if (gMCompareConfigDataItemUI.ItemIndex >= m_compareConfigInfos.Count)
		{
			gMCompareConfigDataItemUI.SetActiveSafely(p2: false);
			return;
		}
		gMCompareConfigDataItemUI.SetActiveSafely(p2: true);
		gMCompareConfigDataItemUI.SetItemData(m_compareConfigInfos.get_Item(gMCompareConfigDataItemUI.ItemIndex));
	}
}
