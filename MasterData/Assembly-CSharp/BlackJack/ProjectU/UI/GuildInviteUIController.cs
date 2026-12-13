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

public class GuildInviteUIController : UIControllerBase
{
	private List<GuildSimpleInfo> m_list;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgcloseBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollPool;

	[AutoBind("./Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	public event Action EventOnClose;

	public event Action<GuildSimpleInfo> EventOnRefuse;

	public event Action<GuildSimpleInfo> EventOnAgree;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgcloseBtn.onClick.AddListener(OnCloseBtnClick);
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
		GameObjectUtility.AddControllerToGameObject<GuildInviteItemUIController>(m_scrollPool.poolInfo[0].prefab);
		m_scrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollPool.CreatePools();
	}

	public void Show(List<GuildSimpleInfo> _1, bool _1)
	{
		if (_1)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		m_list = _1;
		int num = ((m_list != null) ? m_list.Count : 0);
		m_scroll.totalCount = num;
		if (_1 || num <= 1)
		{
			m_scroll.RefillCells();
			return;
		}
		int startItemIndex = m_scroll.StartItemIndex;
		Vector2 normalizedPosition = m_scroll.normalizedPosition;
		startItemIndex = ((startItemIndex < num - 1) ? startItemIndex : 0);
		m_scroll.RefillCells(startItemIndex, _1: false);
		m_scroll.normalizedPosition = normalizedPosition;
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildInviteItemUIController component = _1.GetComponent<GuildInviteItemUIController>();
		component.OnInit();
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnRefuse += OnRefuseBtnClick;
		component.EventOnAgree += OnAgreeBtnClick;
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildInviteItemUIController guildInviteItemUIController = _1 as GuildInviteItemUIController;
		GuildSimpleInfo guildSimpleInfo = ((m_list != null && m_list.Count > guildInviteItemUIController.ItemIndex) ? m_list.get_Item(guildInviteItemUIController.ItemIndex) : null);
		guildInviteItemUIController.UpdateInfo(guildSimpleInfo);
	}

	private void OnRefuseBtnClick(GuildSimpleInfo _1)
	{
		if (EventOnRefuse != null)
		{
			EventOnRefuse(_1);
		}
	}

	private void OnAgreeBtnClick(GuildSimpleInfo _1)
	{
		if (EventOnAgree != null)
		{
			EventOnAgree(_1);
		}
	}

	private void OnCloseBtnClick()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	public void Close(bool _1 = false)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1, !_1);
	}
}
