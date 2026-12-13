using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MailListUIController : UIControllerBase
{
	private GameObjectPool<MailItemUIController> m_itemListPool = new GameObjectPool<MailItemUIController>();

	public MailItemUIController m_curMailItemCtrl;

	public MailDetailUIController m_mailDetailUICtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/MailListScrollView/Viewport/Content/PropertyAddlItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mailItemPrefab;

	[AutoBind("./Detail/MailInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mailDetailGo;

	[AutoBind("./Detail/MailListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listScrollRect;

	[AutoBind("./Detail/MailListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mailListContent;

	[AutoBind("./Detail/ButtonGroup/DelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_delectButton;

	[AutoBind("./Detail/ButtonGroup/OneClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_getAllButton;

	public event Action<Mail> EventOnMailItemButtonClick;

	public event Action EventOnCloseButtonClick;

	public event Action EventOnGetAllAttachments;

	public event Action EventOnDeleteAll;

	public void Open()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_mailDetailGo);
		m_mailDetailUICtrl = m_mailDetailGo.GetComponent<MailDetailUIController>();
		m_closeButton.onClick.AddListener(OnCloseButtonCb);
		m_bgButton.onClick.AddListener(OnCloseButtonCb);
		m_getAllButton.onClick.AddListener(OnGetAllAttachmentsCb);
		m_delectButton.onClick.AddListener(OnDelectCb);
		m_itemListPool.Setup(m_mailItemPrefab, m_mailListContent);
	}

	public void UpdateMailInfoList(List<Mail> _1, Mail _1 = null, bool _1 = false)
	{
		m_itemListPool.Deactive();
		int num = 6;
		for (int i = 0; i < _1.Count + num; i++)
		{
			MailItemUIController mailItemUIController = m_itemListPool.Allocate(out var _2);
			if (i < _1.Count)
			{
				mailItemUIController.UpdateMailInfo(_1.get_Item(i), _1.get_Item(i) == _1);
			}
			else
			{
				mailItemUIController.UpdateMailInfo(null);
			}
			if (_2)
			{
				mailItemUIController.EventOnMailItemButtonClick += OnMailItemButtonClick;
			}
		}
		m_mailItemPrefab.SetActiveSafely(_1: false);
	}

	public void ReSetScrollViewToTop()
	{
		m_listScrollRect.normalizedPosition = Vector2.one;
	}

	public void UpdateCurrentSelectedMailDetail(Mail _1, bool _1)
	{
		m_mailDetailUICtrl.UpdateMailDetail(_1, !_1);
	}

	private void OnMailItemButtonClick(MailItemUIController _1)
	{
		if ((!(m_curMailItemCtrl == _1) || !m_curMailItemCtrl.IsSelect) && _1.CurrentMailInfo != null)
		{
			m_curMailItemCtrl = _1;
			if (EventOnMailItemButtonClick != null)
			{
				EventOnMailItemButtonClick(_1.CurrentMailInfo);
			}
		}
	}

	private void OnCloseButtonCb()
	{
		if (EventOnCloseButtonClick != null)
		{
			EventOnCloseButtonClick();
		}
		m_curMailItemCtrl = null;
	}

	public void OnGetAllAttachmentsCb()
	{
		if (EventOnGetAllAttachments != null)
		{
			EventOnGetAllAttachments();
		}
	}

	public void OnDelectCb()
	{
		if (EventOnDeleteAll != null)
		{
			EventOnDeleteAll();
		}
	}
}
