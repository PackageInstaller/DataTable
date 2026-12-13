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

	public void RefreshUI(HotSpringGameWishType _1, TeaCup.TeaType _1 = TeaCup.TeaType.Lemon, bool _1 = false)
	{
		m_isTeaCup = _1;
		string text = null;
		switch (_1)
		{
		case HotSpringGameWishType.HotSpringGameWishType_Tea:
			switch (_1)
			{
			case TeaCup.TeaType.Lemon:
				text = (_1 ? "YellowTea" : "YellowGradient");
				break;
			case TeaCup.TeaType.Green:
				text = (_1 ? "GreenTea" : "GreenGradient");
				break;
			case TeaCup.TeaType.Flower:
				text = (_1 ? "RedTea" : "RedGradient");
				break;
			case TeaCup.TeaType.Oolong:
				text = (_1 ? "BlackTea" : "BlackGradient");
				break;
			}
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Towel:
			text = "Towel";
			break;
		case HotSpringGameWishType.HotSpringGameWishType_ZaoDou:
			text = "BathBean";
			break;
		case HotSpringGameWishType.HotSpringGameWishType_Flower:
			text = "Flower";
			break;
		}
		m_mainUIState.SetToUIStateExtra(text, true);
	}

	public void SetRectPosition(Vector2 _1)
	{
		if (m_parentTransform == null)
		{
			m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		}
		if (m_canvasCamera == null)
		{
			m_canvasCamera = transform.GetComponentInParent<Camera>();
		}
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, _1, m_canvasCamera, out var localPoint))
		{
			m_transform.anchoredPosition = localPoint;
		}
	}
}
