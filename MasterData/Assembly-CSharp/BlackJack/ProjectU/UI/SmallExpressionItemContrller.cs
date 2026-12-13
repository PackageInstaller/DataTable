using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SmallExpressionItemContrller : UIControllerBase
{
	public int m_smallExpressionId;

	private Image m_icon;

	private Button m_button;

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	public event Action<SmallExpressionItemContrller> EventOnExpressionClick;

	public void Init()
	{
		m_button = GetComponent<Button>();
		m_icon = GetComponent<Image>();
		if (m_button != null)
		{
			m_button.onClick.RemoveAllListeners();
			m_button.onClick.AddListener(OnExpressionClick);
		}
		ScrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
		ScrollItemCtrl.Init(this);
	}

	public void UpdateInfo(int _1, string _1)
	{
		m_smallExpressionId = _1;
		if (m_icon != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(_1);
		}
	}

	public void RegisterItemClickEvent(Action<SmallExpressionItemContrller> _1)
	{
		EventOnExpressionClick = _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	private void OnExpressionClick()
	{
		if (EventOnExpressionClick != null)
		{
			EventOnExpressionClick(this);
		}
	}
}
