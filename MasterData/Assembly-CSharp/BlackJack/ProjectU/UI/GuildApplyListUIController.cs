using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildApplyListUIController : UIControllerBase
{
	private List<UserSummary> m_userList = new List<UserSummary>();

	private bool m_bAutoJoin = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/AllRefuseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refuseButton;

	[AutoBind("./Detail/AllAgreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_agreeButton;

	[AutoBind("./Detail/NoApproval", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_autoButton;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	public event Action EventOnCloseBtnClick;

	public event Action<bool> EventOnChangeAutoClick;

	public event Action<UserSummary> EventOnApproveClick;

	public event Action<UserSummary> EventOnRefuseClick;

	public event Action EventOnApproveAllClick;

	public event Action EventOnRefuseAllClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_autoButton.onClick.AddListener(OnAutoButtonClick);
		m_backButton.onClick.AddListener(OnBackBtnClick);
		m_closeButton.onClick.AddListener(OnBackBtnClick);
		m_agreeButton.OnClick.AddListener(OnAgreeAllButtonClick);
		m_refuseButton.onClick.AddListener(OnRefuseAllButtonClick);
		GameObjectUtility.AddControllerToGameObject<GuildApplyItemUIController>(m_scrollPool.poolInfo[0].prefab);
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollPool.CreatePools();
	}

	public void Show(IGuild p1, IEnumerable<UserSummary> p2)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: true);
		m_bAutoJoin = p1?._0024TBC() ?? false;
		m_autoButton.gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra(m_bAutoJoin ? "Selected" : "Normal");
		m_userList.Clear();
		if (p2 != null && p2.Count() > 0)
		{
			m_userList.AddRange(p2);
		}
		m_scrollView.totalCount = m_userList.Count;
		m_scrollView.RefillCells();
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GuildApplyItemUIController component = p2.GetComponent<GuildApplyItemUIController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnUIItemClick));
		component.EventOnApplyClick += OnApplyItemClick;
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GuildApplyItemUIController guildApplyItemUIController = p1 as GuildApplyItemUIController;
		UserSummary p2 = ((m_userList != null && m_userList.Count > guildApplyItemUIController.ItemIndex) ? m_userList.get_Item(guildApplyItemUIController.ItemIndex) : null);
		guildApplyItemUIController.UpdateInfo(p2);
	}

	private void OnUIItemClick(UIControllerBase p1)
	{
	}

	private void OnAutoButtonClick()
	{
		m_bAutoJoin = !m_bAutoJoin;
		m_autoButton.gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra(m_bAutoJoin ? "Selected" : "Normal");
		if (EventOnChangeAutoClick != null)
		{
			EventOnChangeAutoClick(m_bAutoJoin);
		}
	}

	private void OnRefuseAllButtonClick()
	{
		if (EventOnRefuseAllClick != null)
		{
			EventOnRefuseAllClick();
		}
	}

	private void OnAgreeAllButtonClick()
	{
		if (EventOnApproveAllClick != null)
		{
			EventOnApproveAllClick();
		}
	}

	private void OnApplyItemClick(UserSummary p1, bool p2)
	{
		if (p2 && EventOnApproveClick != null)
		{
			EventOnApproveClick(p1);
		}
		if (!p2 && EventOnRefuseClick != null)
		{
			EventOnRefuseClick(p1);
		}
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}
}
