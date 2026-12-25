using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMCaptureListScrollView : UIControllerBase
{
	public List<GMCaptureFileInfo> m_compareCaptures = new List<GMCaptureFileInfo>();

	public EasyObjectPool m_objectPool;

	public List<GMCaptureFileInfo> m_captureFileInfoList;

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

	public void ShowItemList(List<GMCaptureFileInfo> p1)
	{
		m_compareCaptures.Clear();
		m_captureFileInfoList = p1;
		m_loopVerticalScrollRect.totalCount = m_captureFileInfoList.Count;
		m_loopVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GMCaptureFileInfoItemUI ctrl = GameObjectUtility.AddControllerToGameObject<GMCaptureFileInfoItemUI>(p2);
		ctrl.Init(ctrl);
		ctrl.EventOnUIItemNeedFill = OnUIItemNeedFill;
		ctrl.m_selectBtn.onClick.AddListener(() =>
		{
			if (ctrl.m_itemData.IsSelected)
			{
				ctrl.m_itemData.IsSelected = false;
				m_compareCaptures.Remove(ctrl.m_itemData);
			}
			else if (m_compareCaptures.Count < 2)
			{
				ctrl.m_itemData.IsSelected = true;
				m_compareCaptures.Add(ctrl.m_itemData);
			}
			m_loopVerticalScrollRect.RefillCells(0, p2: false);
		});
		ctrl.m_deleteBtn.onClick.AddListener(() =>
		{
			GMConfigDataHelper.DeleteCaptureFile(ctrl.m_itemData);
			m_captureFileInfoList.Remove(ctrl.m_itemData);
			m_loopVerticalScrollRect.RefillCells(0, p2: false);
		});
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GMCaptureFileInfoItemUI gMCaptureFileInfoItemUI = p1 as GMCaptureFileInfoItemUI;
		if (gMCaptureFileInfoItemUI.ItemIndex >= m_captureFileInfoList.Count)
		{
			gMCaptureFileInfoItemUI.SetActiveSafely(p2: false);
			return;
		}
		gMCaptureFileInfoItemUI.SetActiveSafely(p2: true);
		gMCaptureFileInfoItemUI.SetItemData(m_captureFileInfoList.get_Item(gMCaptureFileInfoItemUI.ItemIndex));
	}
}
