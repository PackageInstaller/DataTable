using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeDecorateBagItemUIController : UIControllerBase
{
	private ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_transform;

	[AutoBind("./QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Confirm", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_confirm;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_panelState;

	public ScrollItemBaseUIController ScrollItemCtrl
	{
		get
		{
			if (m_scrollItemCtrl == null)
			{
				m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
				m_scrollItemCtrl.Init(this);
			}
			return m_scrollItemCtrl;
		}
	}

	public BagItem BagItem { get; private set; }

	public event Action<int> EventOnClick;

	public void ShowItem(BagItem p1, bool p2 = false)
	{
		BagItem = p1;
		UIUtility.SetItemRarityIcon(m_qualityImage, p1.m_itemId, p1.m_type);
		UIUtility.SetItemIcon(m_iconImage, p1.m_itemId, p1.m_type);
		SetSelect(p2);
	}

	public void SetSelect(bool p1)
	{
		m_confirm.SetActiveSafely(p1);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = p1;
	}
}
