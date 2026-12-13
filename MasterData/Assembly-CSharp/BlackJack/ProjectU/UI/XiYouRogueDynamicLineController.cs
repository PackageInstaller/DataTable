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

	public Vector2 UpdateLine(int _1, int _1, Vector2 _1, Vector2 _1, System.Random _1, XiYouRogueMapParam _1, Vector2 _1)
	{
		StartWayPointId = _1;
		EndWayPointId = _1;
		m_param = _1;
		lineThickness = m_param.LineWidth;
		float num = Mathf.Abs(_1.x - _1.x);
		float num2 = Mathf.Abs(_1.y - _1.y);
		Vector2 vector = (_1 + _1) / 2f;
		_1 -= vector;
		_1 -= vector;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component == null)
		{
			return Vector2.zero;
		}
		component.anchoredPosition = vector;
		component.SetHeight(num2);
		Vector2 vector2 = new Vector2(Mathf.Max(_1.x - vector.x, GetRandomX(num, 0f, _1)), GetRandomY(_1.y * m_param.LineCtrlPointPosYMinRandomRatio / 2f, _1.y * m_param.LineCtrlPointPosYMaxRandomRatio / 2f, _1));
		Vector2 vector3 = new Vector2(Mathf.Max(_1.y - vector.x, GetRandomX(num, 0f, _1)), GetRandomY(vector2.y, _1.y * m_param.LineCtrlPointPosYMaxRandomRatio / 2f, _1));
		m_ctrPointList.Clear();
		m_ctrPointList.Add(_1);
		m_ctrPointList.Add(vector2);
		m_ctrPointList.Add(vector3);
		m_ctrPointList.Add(_1);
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

	public void RefreshLine(bool _1, bool _1, bool _1)
	{
		CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
		if (!(component == null))
		{
			string text = "Normal";
			if (_1 & _1)
			{
				text = "Next";
			}
			else if (_1)
			{
				text = "Complete";
			}
			else if (!_1)
			{
				text = "Gray";
			}
			component.SetToUIStateExtra(text);
		}
	}

	private Vector2 GetOffSetPointVector(Vector2 _1)
	{
		float num = ((!relativeSize) ? 1f : rectTransform.rect.width);
		float num2 = ((!relativeSize) ? 1f : rectTransform.rect.height);
		float num3 = (0f - rectTransform.pivot.x) * num;
		float num4 = (0f - rectTransform.pivot.y) * num2;
		return new Vector2(_1.x * num + num3, _1.y * num2 + num4);
	}

	private Vector3 GetBezierPoint(float _1)
	{
		Vector3 vector = m_ctrPointList.get_Item(0);
		Vector3 vector2 = m_ctrPointList.get_Item(1);
		Vector3 vector3 = m_ctrPointList.get_Item(2);
		Vector3 vector4 = m_ctrPointList.get_Item(3);
		Vector3 vector5 = vector + (vector2 - vector) * _1;
		Vector3 vector6 = vector2 + (vector3 - vector2) * _1;
		Vector3 vector7 = vector3 + (vector4 - vector3) * _1;
		Vector3 vector8 = vector5 + (vector6 - vector5) * _1;
		Vector3 vector9 = vector6 + (vector7 - vector6) * _1;
		return vector8 + (vector9 - vector8) * _1;
	}

	private float GetRandomX(float _1, float _1, System.Random _1)
	{
		float num = _1 / 2f * m_param.LineCtrlPointPosXRandomRatio;
		float t = (float)_1.Next(m_param.LineAccuracy) * 1f / (float)m_param.LineAccuracy;
		return Mathf.Lerp(_1 - num, _1 + num, t);
	}

	private float GetRandomY(float _1, float _1, System.Random _1)
	{
		float t = (float)_1.Next(m_param.LineAccuracy) * 1f / (float)m_param.LineAccuracy;
		return Mathf.Lerp(_1, _1, t);
	}

	protected override UIVertex[] CreateLineSegment(Vector2 _1, Vector2 _1, SegmentType _1, UIVertex[] _1 = null)
	{
		Vector2 vector = new Vector2(_1.y - _1.y, _1.x - _1.x).normalized * lineThickness / 2f;
		Vector2 zero = Vector2.zero;
		Vector2 zero2 = Vector2.zero;
		if (_1 != null)
		{
			zero = new Vector2(_1[3].position.x, _1[3].position.y);
			zero2 = new Vector2(_1[2].position.x, _1[2].position.y);
		}
		else
		{
			zero = _1 - vector;
			zero2 = _1 + vector;
		}
		Vector2 vector2 = _1 + vector;
		Vector2 vector3 = _1 - vector;
		switch (_1)
		{
		case SegmentType.Start:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.startUvs);
		case SegmentType.End:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.endUvs);
		case SegmentType.Full:
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, UILineRenderer.fullUvs);
		default:
		{
			float t = m_curveLengthDic.get_Item(_1) / m_totalLength;
			float t2 = m_curveLengthDic.get_Item(_1) / m_totalLength;
			Vector2[] array = new Vector2[4]
			{
				new Vector2(UILineRenderer.UV_TOP_CENTER_LEFT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_LEFT.y, UILineRenderer.UV_BOTTOM_CENTER_LEFT.y, t)),
				new Vector2(UILineRenderer.UV_TOP_CENTER_RIGHT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_RIGHT.y, UILineRenderer.UV_BOTTOM_CENTER_RIGHT.y, t)),
				new Vector2(UILineRenderer.UV_BOTTOM_CENTER_RIGHT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_RIGHT.y, UILineRenderer.UV_BOTTOM_CENTER_RIGHT.y, t2)),
				new Vector2(UILineRenderer.UV_BOTTOM_CENTER_LEFT.x, Mathf.Lerp(UILineRenderer.UV_TOP_CENTER_LEFT.y, UILineRenderer.UV_BOTTOM_CENTER_LEFT.y, t2))
			};
			return SetVbo(new Vector2[4] { zero, zero2, vector2, vector3 }, array);
		}
		}
	}
}
