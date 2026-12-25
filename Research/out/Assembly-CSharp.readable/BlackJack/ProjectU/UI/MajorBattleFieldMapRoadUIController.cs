using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldMapRoadUIController : UIControllerBase
{
	private MajorBattleFieldRouteConnectivityConfig m_displayDirection;

	private RectTransform m_secondArrow;

	[AutoBind("./Line", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_line;

	[AutoBind("./DirectionState/Arrow", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_arrow;

	[AutoBind("./DirectionState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_direction;

	[AutoBind("./BlockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_block;

	public MajorBattleFieldRouteConnectivityConfig DisplayDirection => m_displayDirection;

	public void Refresh(Vector2 p1, Vector2 p2, bool p3, MajorBattleFieldRouteConnectivityConfig p4, bool p5, bool p6)
	{
		SetDisplayDirection(p3 ? p4 : MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Unknow);
		RectTransform rectTransform = (RectTransform)transform;
		Vector2 anchorMin = (rectTransform.anchorMax = Vector2.zero);
		rectTransform.anchorMin = anchorMin;
		rectTransform.anchoredPosition = MajorBattleFieldMapLayout.GetRoadCenter(p1, p2);
		Vector2 p7 = p2 - p1;
		float roadAngle = MajorBattleFieldMapLayout.GetRoadAngle(p7);
		float num = m_line.rect.height * Mathf.Abs(m_line.localScale.y) * 0.5f;
		float num2 = (p5 ? num : 0f);
		float num3 = (p6 ? num : 0f);
		m_line.anchoredPosition = p7.normalized * ((num2 - num3) * 0.5f);
		m_line.sizeDelta = new Vector2(Mathf.Max(0f, MajorBattleFieldMapLayout.GetRoadLength(p7) - num2 - num3) / Mathf.Max(Mathf.Abs(m_line.localScale.x), 0.0001f), m_line.sizeDelta.y);
		m_line.localRotation = Quaternion.Euler(0f, 0f, roadAngle);
		m_arrow.localRotation = Quaternion.Euler(0f, 0f, MajorBattleFieldMapLayout.GetRoadAngle(p7, p4 == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_ToFrom) + 180f);
		m_direction.SetToUIStateExtra((!p3 || p4 == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_Both) ? "Bidirectional" : "OneWay");
		m_block.SetToUIStateExtra(p3 ? "Open" : "Blocked");
		RefreshArrows(p7, p3 && (p4 == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_FromTo || p4 == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_ToFrom), p4 == MajorBattleFieldRouteConnectivityConfig.MajorBattleFieldRouteConnectivityConfig_ToFrom);
	}

	private void RefreshArrows(Vector2 p1, bool p2, bool p3)
	{
		Vector2 arrowSideOffset = MajorBattleFieldMapLayout.GetArrowSideOffset(p1, p3, m_line.sizeDelta.y * Mathf.Abs(m_line.localScale.y), m_arrow.rect.height * Mathf.Abs(m_arrow.localScale.y));
		Vector2 vector = (p3 ? (-p1) : p1);
		Vector3 localScale = m_arrow.localScale;
		localScale.y = Mathf.Abs(localScale.y) * ((vector.x * arrowSideOffset.y - vector.y * arrowSideOffset.x > 0f) ? (-1f) : 1f);
		m_arrow.localScale = localScale;
		int arrowCount = MajorBattleFieldMapLayout.GetArrowCount(p1, p2);
		bool flag = arrowCount == 2;
		if (flag && m_secondArrow == null)
		{
			m_secondArrow = Object.Instantiate(m_arrow, m_arrow.parent, worldPositionStays: false);
		}
		m_arrow.anchoredPosition = MajorBattleFieldMapLayout.GetArrowPosition(p1, arrowCount, 0) + arrowSideOffset;
		if (m_secondArrow != null)
		{
			m_secondArrow.anchoredPosition = MajorBattleFieldMapLayout.GetArrowPosition(p1, arrowCount, 1) + arrowSideOffset;
			m_secondArrow.localRotation = m_arrow.localRotation;
			m_secondArrow.localScale = m_arrow.localScale;
			m_secondArrow.gameObject.SetActive(flag);
		}
	}

	public void SetDisplayDirection(MajorBattleFieldRouteConnectivityConfig p1)
	{
		m_displayDirection = p1;
	}
}
