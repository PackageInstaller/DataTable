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

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(List<SimulationGameCommentData> _1, bool _1)
	{
		m_commentList = _1;
		RefreshScrollView(_1);
	}

	public void LikeExpShow(int _1)
	{
		if (m_tipsWindowNum != null)
		{
			m_tipsWindowNum.text = $"{_1}";
		}
		m_expUpUIPrefab?.SetToUIStateExtra("Show");
	}

	private void OnItemLikeClick(int _1)
	{
		EventOnLikeClick?.Invoke(_1);
	}

	private void InitScrollRect()
	{
		if (!(m_scrollRect == null) && !(m_easyObjectPool == null))
		{
			m_itemPrefab.SetActiveSafely(_1: false);
			m_easyObjectPool.GetPoolInfoByName("Comment").prefab = m_itemPrefab;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		SimulationGameCommentItemUIController simulationGameCommentItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGameCommentItemUIController>(_1);
		simulationGameCommentItemUIController.Init(simulationGameCommentItemUIController);
		simulationGameCommentItemUIController.RegisterItemNeedFillEvent(OnCommentItemNeedFill);
		simulationGameCommentItemUIController.EventOnLikeClick = OnItemLikeClick;
	}

	private void OnCommentItemNeedFill(UIControllerBase _1)
	{
		SimulationGameCommentItemUIController simulationGameCommentItemUIController = _1 as SimulationGameCommentItemUIController;
		if (!(simulationGameCommentItemUIController == null))
		{
			int itemIndex = simulationGameCommentItemUIController.GetComponent<ScrollItemBaseUIController>().ItemIndex;
			if (itemIndex >= 0 && itemIndex < m_commentList.Count)
			{
				simulationGameCommentItemUIController.UpdateItem(m_commentList.get_Item(itemIndex), itemIndex);
			}
		}
	}

	private void RefreshScrollView(bool _1 = false)
	{
		if (m_commentList != null)
		{
			m_scrollRect.totalCount = m_commentList.Count;
			int num = ((!_1) ? m_scrollRect.StartItemIndex : 0);
			m_scrollRect.RefillCells(num, _1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitScrollRect();
	}
}
