using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaYunDianLuUIController : UIControllerBase
{
	public Action<int> ActionOnSkinClick;

	public Action<PeakArenaChampionInfo> ActionOnChampionClick;

	private List<PeakArenaYunDianLuItemData> m_itemDatas;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_itemScroll;

	[AutoBind("./Detail/AllScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyPool;

	[AutoBind("./Detail/Prefab/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemTemplate;

	public void UpdatePanel(List<PeakArenaYunDianLuItemData> p1, bool p2)
	{
		m_itemDatas = p1;
		if (m_itemDatas == null || m_itemDatas.Count <= 0)
		{
			m_itemScroll.ClearCells();
			return;
		}
		int p3 = Math.Min(m_itemScroll.StartItemIndex, m_itemDatas.Count - 1);
		m_itemScroll.totalCount = m_itemDatas.Count;
		m_itemScroll.RefillCells(p3, p2);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainState == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemTemplate.SetActiveSafely(p2: false);
		m_itemScroll.prefabPool = m_easyPool;
		m_easyPool.GetPoolInfoByName(m_itemScroll.prefabPoolName).prefab = m_itemTemplate;
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(p1 != m_itemScroll.prefabPoolName))
		{
			PeakArenaYunDianLuItemUIController peakArenaYunDianLuItemUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaYunDianLuItemUIController>(p2);
			if (!(peakArenaYunDianLuItemUIController == null))
			{
				peakArenaYunDianLuItemUIController.Init();
				peakArenaYunDianLuItemUIController.RegisterItemNeedFillEvent(OnItemNeedFill);
				peakArenaYunDianLuItemUIController.ActionOnSkinClick = OnItemSkinClick;
				peakArenaYunDianLuItemUIController.ActionOnChampionClick = OnItemChampionClick;
			}
		}
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		PeakArenaYunDianLuItemUIController peakArenaYunDianLuItemUIController = p1 as PeakArenaYunDianLuItemUIController;
		if (!(peakArenaYunDianLuItemUIController == null) && m_itemDatas != null)
		{
			int itemIndex = peakArenaYunDianLuItemUIController.ItemIndex;
			if (itemIndex >= 0 && itemIndex < m_itemDatas.Count)
			{
				peakArenaYunDianLuItemUIController.UpdateItem(m_itemDatas.get_Item(itemIndex));
			}
		}
	}

	private void OnItemSkinClick(int p1)
	{
		ActionOnSkinClick?.Invoke(p1);
	}

	private void OnItemChampionClick(PeakArenaChampionInfo p1)
	{
		ActionOnChampionClick?.Invoke(p1);
	}
}
