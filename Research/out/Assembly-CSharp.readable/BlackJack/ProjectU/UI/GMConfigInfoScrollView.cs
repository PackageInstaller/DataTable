using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMConfigInfoScrollView : UIControllerBase
{
	public EasyObjectPool m_objectPool;

	public List<ConfigDataLoadInfo> m_configDataLoadInfoList;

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

	public void ShowItemList(List<ConfigDataLoadInfo> p1)
	{
		m_configDataLoadInfoList = p1;
		m_loopVerticalScrollRect.totalCount = m_configDataLoadInfoList.Count;
		m_loopVerticalScrollRect.RefillCells();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GMConfigDataItemUI gMConfigDataItemUI = GameObjectUtility.AddControllerToGameObject<GMConfigDataItemUI>(p2);
		gMConfigDataItemUI.Init(gMConfigDataItemUI);
		gMConfigDataItemUI.EventOnUIItemNeedFill = OnUIItemNeedFill;
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GMConfigDataItemUI gMConfigDataItemUI = p1 as GMConfigDataItemUI;
		if (gMConfigDataItemUI.ItemIndex >= m_configDataLoadInfoList.Count)
		{
			gMConfigDataItemUI.SetActiveSafely(p2: false);
			return;
		}
		gMConfigDataItemUI.SetActiveSafely(p2: true);
		gMConfigDataItemUI.SetItemData(m_configDataLoadInfoList.get_Item(gMConfigDataItemUI.ItemIndex));
	}
}
