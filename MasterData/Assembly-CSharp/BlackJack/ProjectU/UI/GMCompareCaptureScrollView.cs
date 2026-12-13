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
		m_objectPool.poolInfo[0].prefab.SetActiveSafely(_1: false);
	}

	public void ShowItemList(List<GMCompareConfigInfo> _1)
	{
		m_compareConfigInfos = _1;
		m_loopVerticalScrollRect.totalCount = m_compareConfigInfos.Count;
		m_loopVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GMCompareConfigDataItemUI gMCompareConfigDataItemUI = GameObjectUtility.AddControllerToGameObject<GMCompareConfigDataItemUI>(_1);
		gMCompareConfigDataItemUI.Init(gMCompareConfigDataItemUI);
		gMCompareConfigDataItemUI.EventOnUIItemNeedFill = OnUIItemNeedFill;
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GMCompareConfigDataItemUI gMCompareConfigDataItemUI = _1 as GMCompareConfigDataItemUI;
		if (gMCompareConfigDataItemUI.ItemIndex >= m_compareConfigInfos.Count)
		{
			gMCompareConfigDataItemUI.SetActiveSafely(_1: false);
			return;
		}
		gMCompareConfigDataItemUI.SetActiveSafely(_1: true);
		gMCompareConfigDataItemUI.SetItemData(m_compareConfigInfos.get_Item(gMCompareConfigDataItemUI.ItemIndex));
	}
}
