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

	public void UpdateInfo(int p1, string p2)
	{
		m_smallExpressionId = p1;
		if (m_icon != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(p2);
		}
	}

	public void RegisterItemClickEvent(Action<SmallExpressionItemContrller> p1)
	{
		EventOnExpressionClick = p1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	private void OnExpressionClick()
	{
		if (EventOnExpressionClick != null)
		{
			EventOnExpressionClick(this);
		}
	}
}
