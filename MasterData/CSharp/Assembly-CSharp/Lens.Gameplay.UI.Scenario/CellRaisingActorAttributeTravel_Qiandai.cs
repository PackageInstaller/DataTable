using System;
using UnityEngine;

namespace Lens.Gameplay.UI.Scenario;

public class CellRaisingActorAttributeTravel_Qiandai : CellRaisingActorAttributeTravel
{
	protected const string RECT_MARK_POS = "rect_markPos";

	protected const string RECT_MARK_ROT = "rect_markRot";

	protected RectTransformBinderWrapVector2 m_markPos;

	protected RectTransformBinderWrapQuaternion m_markRot;

	private const float RADIUS_TRAVEL = 42f;

	public override void BindComponent()
	{
		base.BindComponent();
		m_markPos = new RectTransformBinderWrapVector2("rect_markPos", bind);
		m_markRot = new RectTransformBinderWrapQuaternion("rect_markRot", bind);
	}

	protected override void UpdatePreviewFill(float newFill)
	{
		base.UpdatePreviewFill(newFill);
		float num = -90f + newFill * 360f;
		float f = num * (MathF.PI / 180f);
		m_markPos.Value = new Vector2((0f - Mathf.Cos(f)) * 42f, Mathf.Sin(f) * 42f);
		m_markRot.Value = Quaternion.Euler(0f, 0f, 180f - num);
	}
}
