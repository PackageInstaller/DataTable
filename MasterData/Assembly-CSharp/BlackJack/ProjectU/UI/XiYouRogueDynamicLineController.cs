using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueDynamicLineController : UILineRenderer
{
	private List<Vector3> m_ctrPointList = new List<Vector3>();

	private XiYouRogueMapParam m_param;

	private float m_totalLength;

	private Dictionary<Vector2, float> m_curveLengthDic = new Dictionary<Vector2, float>();

	public int StartWayPointId { get; private set; }

	public int EndWayPointId { get; private set; }

	public Vector2 UpdateLine(int p1, int p2, Vector2 p3, Vector2 p4, System.Random p5, XiYouRogueMapParam p6, Vector2 p7)
	{
		StartWayPointId = p1;
		EndWayPointId = p2;
		m_param = p6;
		lineThickness = m_param.LineWidth;
		float p8 = Mathf.Abs(p3.x - p4.x);
		float p9 = Mathf.Abs(p3.y - p4.y);
		Vector2 vector = (p3 + p4) / 2f;
		p3 -= vector;
		p4 -= vector;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component == null)
		{
			return Vector2.zero;
		}
		component.anchoredPosition = vector;
		component.SetHeight(p9);
		Vector2 vector2 = new Vector2(Mathf.Max(p7.x - vector.x, GetRandomX(p8, 0f, p5)), GetRandomY(p3.y * m_param.LineCtrlPointPosYMinRandomRatio / 2f, p4.y * m_param.LineCtrlPointPosYMaxRandomRatio / 2f, p5));
		Vector2 vector3 = new Vector2(Mathf.Max(p7.y - vector.x, GetRandomX(p8, 0f, p5)), GetRandomY(vector2.y, p4.y * m_param.LineCtrlPointPosYMaxRandomRatio / 2f, p5));
		m_ctrPointList.Clear();
		m_ctrPointList.Add(p3);
		m_ctrPointList.Add(vector2);
		m_ctrPointList.Add(vector3);
		m_ctrPointList.Add(p4);
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i <= m_param.LineAccuracy; i++)
		{
			list.Add(GetBezierPoint((float)i * 1f / (float)m_param.LineAccuracy));
		}
		m_totalLength = 0f;
		m_curveLengthDic.Clear();
		for (int j = 0; j < list.Count - 1; j++)
		{
			m_curveLengthDic.set_Item(GetOffSetPointVector(list.get_Item(j)), m_totalLength);
			m_totalLength += (list.get_Item(j) - list.get_Item(j + 1)).magnitude;
		}
		m_curveLengthDic.set_Item(GetOffSetPointVector(list.Last()), m_totalLength);
		Points = list.ToArray();
		return new Vector2(vector2.x + vector.x, vector3.x + vector.x);
	}

	public void RefreshLine(bool p1, bool p2, bool p3)
	{
		CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
		if (!(component == null))
		{
			string p4 = "Normal";
			if (p3 & p1)
			{
				p4 = "Next";
			}
			else if (p2)
			{
				p4 = "Complete";
			}
			else if (!p1)
			{
				p4 = "Gray";
			}
			component.SetToUIStateExtra(p4);
		}
	}

	private Vector2 GetOffSetPointVector(Vector2 p1)
	{
		float num = ((!relativeSize) ? 1f : rectTransform.rect.width);
		float num2 = ((!relativeSize) ? 1f : rectTransform.rect.height);
		float num3 = (0f - rectTransform.pivot.x) * num;
		float num4 = (0f - rectTransform.pivot.y) * num2;
		return new Vector2(p1.x * num + num3, p1.y * num2 + num4);
	}

	private Vector3 GetBezierPoint(float p1)
	{
		Vector3 vector = m_ctrPointList.get_Item(0);
		Vector3 vector2 = m_ctrPointList.get_Item(1);
		Vector3 vector3 = m_ctrPointList.get_Item(2);
		Vector3 vector4 = m_ctrPointList.get_Item(3);
		Vector3 vector5 = vector + (vector2 - vector) * p1;
		Vector3 vector6 = vector2 + (vector3 - vector2) * p1;
		Vector3 vector7 = vector3 + (vector4 - vector3) * p1;
		Vector3 vector8 = vector5 + (vector6 - vector5) * p1;
		Vector3 vector9 = vector6 + (vector7 - vector6) * p1;
		return vector8 + (vector9 - vector8) * p1;
	}

	private float GetRandomX(float p1, float p2, System.Random p3)
	{
		float num = p1 / 2f * m_param.LineCtrlPointPosXRandomRatio;
		float t = (float)p3.Next(m_param.LineAccuracy) * 1f / (float)m_param.LineAccuracy;
		return Mathf.Lerp(p2 - num, p2 + num, t);
	}

	private float GetRandomY(float p1, float p2, System.Random p3)
	{
		float t = (float)p3.Next(m_param.LineAccuracy) * 1f / (float)m_param.LineAccuracy;
		return Mathf.Lerp(p1, p2, t);
	}

	protected override UIVertex[] CreateLineSegment(Vector2 p1, Vector2 p2, SegmentType p3, UIVertex[] p4 = null)
	{
		Vector2 vector = new Vector2(p1.y - p2.y, p2.x - p1.x).normalized * lineThickness / 2f;
		Vector2 zero = Vector2.zero;
		Vector2 zero2 = Vector2.zero;
		if (p4 != null)
		{
			zero = new Vector2(p4[3].position.x, p4[3].position.y);
			zero2 = new Vector2(p4[2].position.x, p4[2].position.y);
		}
		else
		{
			zero = p1 - vector;
			zero2 = p1 + vector;
		}
		Vector2 vector2 = p2 + vector;
		Vector2 vector3 = p2 - vector;
		switch (p3)
		{
		case SegmentType.Start:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.startUvs);
		case SegmentType.End:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.endUvs);
		case SegmentType.Full:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.fullUvs);
		default:
		{
			float t = m_curveLengthDic.get_Item(p1) / m_totalLength;
			float t2 = m_curveLengthDic.get_Item(p2) / m_totalLength;
			Vector2[] p5 = new Vector2[4]
			{
				new Vector2(UILineRenderer.UV_TOP_CENTER_LEFT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_LEFT.y, UILineRenderer.UV_BOTTOM_CENTER_LEFT.y, t)),
				new Vector2(UILineRenderer.UV_TOP_CENTER_RIGHT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_RIGHT.y, UILineRenderer.UV_BOTTOM_CENTER_RIGHT.y, t)),
				new Vector2(UILineRenderer.UV_BOTTOM_CENTER_RIGHT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_RIGHT.y, UILineRenderer.UV_BOTTOM_CENTER_RIGHT.y, t2)),
				new Vector2(UILineRenderer.UV_BOTTOM_CENTER_LEFT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_LEFT.y, UILineRenderer.UV_BOTTOM_CENTER_LEFT.y, t2))
			};
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, p5);
		}
		}
	}
}
