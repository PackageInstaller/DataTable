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

	public void UpdatePanel(List<PeakArenaYunDianLuItemData> _1, bool _1)
	{
		m_itemDatas = _1;
		if (m_itemDatas == null || m_itemDatas.Count <= 0)
		{
			m_itemScroll.ClearCells();
			return;
		}
		int num = Math.Min(m_itemScroll.StartItemIndex, m_itemDatas.Count - 1);
		m_itemScroll.totalCount = m_itemDatas.Count;
		m_itemScroll.RefillCells(num, _1);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		if (m_mainState == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemTemplate.SetActiveSafely(_1: false);
		m_itemScroll.prefabPool = m_easyPool;
		m_easyPool.GetPoolInfoByName(m_itemScroll.prefabPoolName).prefab = m_itemTemplate;
		m_easyPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!(_1 != m_itemScroll.prefabPoolName))
		{
			PeakArenaYunDianLuItemUIController peakArenaYunDianLuItemUIController = GameObjectUtility.AddControllerToGameObject<PeakArenaYunDianLuItemUIController>(_1);
			if (!(peakArenaYunDianLuItemUIController == null))
			{
				peakArenaYunDianLuItemUIController.Init();
				peakArenaYunDianLuItemUIController.RegisterItemNeedFillEvent(OnItemNeedFill);
				peakArenaYunDianLuItemUIController.ActionOnSkinClick = OnItemSkinClick;
				peakArenaYunDianLuItemUIController.ActionOnChampionClick = OnItemChampionClick;
			}
		}
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		PeakArenaYunDianLuItemUIController peakArenaYunDianLuItemUIController = _1 as PeakArenaYunDianLuItemUIController;
		if (!(peakArenaYunDianLuItemUIController == null) && m_itemDatas != null)
		{
			int itemIndex = peakArenaYunDianLuItemUIController.ItemIndex;
			if (itemIndex >= 0 && itemIndex < m_itemDatas.Count)
			{
				peakArenaYunDianLuItemUIController.UpdateItem(m_itemDatas.get_Item(itemIndex));
			}
		}
	}

	private void OnItemSkinClick(int _1)
	{
		ActionOnSkinClick?.Invoke(_1);
	}

	private void OnItemChampionClick(PeakArenaChampionInfo _1)
	{
		ActionOnChampionClick?.Invoke(_1);
	}
}
