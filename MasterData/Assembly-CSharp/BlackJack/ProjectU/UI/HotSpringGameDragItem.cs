using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameDragItem : UIControllerBase
{
	public bool m_isTeaCup;

	public RectTransform m_parentTransform;

	public Camera m_canvasCamera;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_transform;

	public void RefreshUI(HotSpringGameWishType p1, TeaCup.TeaType p2 = TeaCup.TeaType.Lemon, bool p3 = false)
	{
		m_isTeaCup = p3;
		string p4 = null;
		switch (p1)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Tea:
			switch (p2)
			{
			case TeaCup.TeaType.Lemon:
				p4 = (p3 ? "YellowTea" : "YellowGradient");
				break;
			case TeaCup.TeaType.Green:
				p4 = (p3 ? "GreenTea" : "GreenGradient");
				break;
			case TeaCup.TeaType.Flower:
				p4 = (p3 ? "RedTea" : "RedGradient");
				break;
			case TeaCup.TeaType.Oolong:
				p4 = (p3 ? "BlackTea" : "BlackGradient");
				break;
			}
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
			p4 = "Towel";
			break;
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
			p4 = "BathBean";
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
			p4 = "Flower";
			break;
		}
		m_mainUIState.SetToUIStateExtra(p4, p2: true);
	}

	public void SetRectPosition(Vector2 p1)
	{
		if (m_parentTransform == null)
		{
			m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		}
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, p1, m_canvasCamera, out var localPoint))
		{
			m_transform.anchoredPosition = localPoint;
		}
	}
}
