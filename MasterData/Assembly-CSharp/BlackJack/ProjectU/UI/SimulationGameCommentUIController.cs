using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameCommentUIController : UIControllerBase
{
	public Action<int> EventOnLikeClick;

	private List<SimulationGameCommentData> m_commentList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/BlackBG", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/Detail/ScrollView/Viewport/ItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./Root/Detail/ExpUpUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_expUpUIPrefab;

	[AutoBind("./Root/Detail/ExpUpUIPrefab/TipsGroup/TipsWindowNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipsWindowNum;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<SimulationGameCommentData> p1, bool p2)
	{
		m_commentList = p1;
		RefreshScrollView(p2);
	}

	public void LikeExpShow(int p1)
	{
		if (m_tipsWindowNum != null)
		{
			m_tipsWindowNum.text = $"{p1}";
		}
		m_expUpUIPrefab?.SetToUIStateExtra("Show");
	}

	private void OnItemLikeClick(int p1)
	{
		EventOnLikeClick?.Invoke(p1);
	}

	private void InitScrollRect()
	{
		if (!(m_scrollRect == null) && !(m_easyObjectPool == null))
		{
			m_itemPrefab.SetActiveSafely(p2: false);
			m_easyObjectPool.GetPoolInfoByName("Comment").prefab = m_itemPrefab;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		SimulationGameCommentItemUIController simulationGameCommentItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGameCommentItemUIController>(p2);
		simulationGameCommentItemUIController.Init(simulationGameCommentItemUIController);
		simulationGameCommentItemUIController.RegisterItemNeedFillEvent(OnCommentItemNeedFill);
		simulationGameCommentItemUIController.EventOnLikeClick = OnItemLikeClick;
	}

	private void OnCommentItemNeedFill(UIControllerBase p1)
	{
		SimulationGameCommentItemUIController simulationGameCommentItemUIController = p1 as SimulationGameCommentItemUIController;
		if (!(simulationGameCommentItemUIController == null))
		{
			int itemIndex = simulationGameCommentItemUIController.GetComponent<ScrollItemBaseUIController>().ItemIndex;
			if (itemIndex >= 0 && itemIndex < m_commentList.Count)
			{
				simulationGameCommentItemUIController.UpdateItem(m_commentList.get_Item(itemIndex), itemIndex);
			}
		}
	}

	private void RefreshScrollView(bool p1 = false)
	{
		if (m_commentList != null)
		{
			m_scrollRect.totalCount = m_commentList.Count;
			int p2 = ((!p1) ? m_scrollRect.StartItemIndex : 0);
			m_scrollRect.RefillCells(p2, p2: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitScrollRect();
	}
}
