using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleSouShenDragRefinerSKillItemUI : UIControllerBase
{
	public RectTransform m_parentTransform;

	public Camera m_canvasCamera;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_transform;

	[AutoBind("./PatternImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_patternImage;

	[AutoBind("./SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	public void RefreshUI()
	{
		m_skillImage.sprite = AssetUtility.GetSprite(BattleCardGameHelper.PlayerRefinerSkillIcon());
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

	private bool CanUse()
	{
		if (!BattleCardGameHelper.GetPlayerRefiner()._0024whA(out var _))
		{
			return false;
		}
		return true;
	}
}
