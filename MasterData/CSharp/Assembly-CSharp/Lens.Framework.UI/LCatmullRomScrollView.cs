using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LCatmullRomScrollView : ScrollRect
{
	public enum ViewLayout
	{
		DEFAULT,
		VERTICAL,
		HORIZONTAL
	}

	[SerializeField]
	private ViewLayout mContentLayoutMode = ViewLayout.VERTICAL;

	[SerializeField]
	private RectTransform[] m_controlPoints;

	[SerializeField]
	private int m_segmentsPerSegment = 2000;

	private RectTransform[] m_childObjects;

	private List<Vector3> points = new List<Vector3>();

	public ViewLayout ContentLayoutMode
	{
		get
		{
			return mContentLayoutMode;
		}
		set
		{
			mContentLayoutMode = value;
			UpdateContentLayout();
		}
	}

	private void UpdateContentLayout()
	{
		if (gameObject.activeSelf)
		{
			UpdateContentLayout(this);
		}
	}

	protected virtual void UpdateContentLayout(LCatmullRomScrollView view)
	{
		if (!(view.content == null))
		{
			switch (view.mContentLayoutMode)
			{
			case ViewLayout.DEFAULT:
				view.vertical = true;
				view.horizontal = true;
				break;
			case ViewLayout.VERTICAL:
				view.vertical = true;
				view.horizontal = false;
				break;
			case ViewLayout.HORIZONTAL:
				view.vertical = false;
				view.horizontal = true;
				break;
			}
		}
	}

	private new void Start()
	{
		base.Start();
		InitCell();
	}

	private void InitCell()
	{
		int num = m_segmentsPerSegment / content.childCount;
		int num2 = 0;
		for (int i = 0; i < m_segmentsPerSegment; i++)
		{
			float t = (float)i / (float)m_segmentsPerSegment;
			GetCutmullRomPoint(t);
			if (i % num == 0)
			{
				num2++;
			}
		}
		m_childObjects = new RectTransform[content.childCount];
		for (int j = 0; j < content.childCount; j++)
		{
			m_childObjects[j] = content.GetChild(j).GetComponent<RectTransform>();
		}
		points.Clear();
		int num3 = (m_controlPoints.Length - 3) * m_segmentsPerSegment;
		for (int k = 0; k < num3; k++)
		{
			float t2 = (float)k / (float)num3;
			Vector3 cutmullRomPoint = GetCutmullRomPoint(t2);
			points.Add(cutmullRomPoint);
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		base.OnDrag(eventData);
		RefreshCell();
	}

	public void RefreshCell()
	{
		for (int i = 0; i < m_childObjects.Length; i++)
		{
			Vector3 localPosition = m_childObjects[i].localPosition;
			float point = GetPoint(m_childObjects[i].position.y);
			Vector3 vector = content.InverseTransformPoint(new Vector3(point, m_childObjects[i].position.y, 0f));
			m_childObjects[i].localPosition = new Vector2(vector.x, localPosition.y);
		}
	}

	public Vector3 GetCutmullRomPoint(float t)
	{
		t = Mathf.Clamp01(t);
		int num = Mathf.FloorToInt(t * (float)(m_controlPoints.Length - 3));
		float num2 = t * (float)(m_controlPoints.Length - 3) - (float)num;
		int num3 = num;
		int num4 = num + 1;
		int num5 = num + 2;
		int num6 = num + 3;
		Vector3 position = m_controlPoints[num3].position;
		Vector3 position2 = m_controlPoints[num4].position;
		Vector3 position3 = m_controlPoints[num5].position;
		Vector3 position4 = m_controlPoints[num6].position;
		return 0.5f * ((-position + 3f * position2 - 3f * position3 + position4) * Mathf.Pow(num2, 3f) + (2f * position - 5f * position2 + 4f * position3 - position4) * Mathf.Pow(num2, 2f) + (-position + position3) * num2 + 2f * position2);
	}

	public float GetPoint(float y)
	{
		for (int i = 0; i < points.Count - 1; i++)
		{
			if (points.get_Item(i).y <= y && points.get_Item(i + 1).y >= y)
			{
				Vector3 a = points.get_Item(i);
				Vector3 b = points.get_Item(i + 1);
				return Vector3.Lerp(a, b, (y - a.y) / (b.y - a.y)).x;
			}
		}
		return 300f;
	}
}
