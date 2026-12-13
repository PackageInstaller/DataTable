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

	public void ShowItem(BagItem _1, bool _1 = false)
	{
		BagItem = _1;
		UIUtility.SetItemRarityIcon(m_qualityImage, _1.m_itemId, _1.m_type);
		UIUtility.SetItemIcon(m_iconImage, _1.m_itemId, _1.m_type);
		SetSelect(_1);
	}

	public void SetSelect(bool _1)
	{
		m_confirm.SetActiveSafely(_1);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		m_scrollItemCtrl.EventOnUIItemClick = _1;
	}
}
