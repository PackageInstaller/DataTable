using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointCancelRewardItemUICtrl : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	public CommonItemIconUIController m_iconCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./DotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_dotImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_text;

	public ScrollItemBaseUIController ScrollItemCtrl => m_scrollItemCtrl;

	public void SetItemInfo(BagItem _1, bool _1)
	{
		m_iconCtrl.SetItemInfo(_1);
		m_text.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		m_iconCtrl.RegisterDefaultItemClick();
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void Init()
	{
		if (m_scrollItemCtrl == null)
		{
			m_scrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			m_scrollItemCtrl.Init(this);
		}
	}
}
