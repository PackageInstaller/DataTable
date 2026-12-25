using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactScrollRect : ScrollRect
{
	public float m_scaleFactor = 0.5f;

	public float m_minPos;

	public float m_fMaxPos = 1f;

	public const float m_scaleMin = 0.74f;

	public Transform ScaleTrans;

	public bool m_tweenPlaying;

	public ScrollRect m_bgRect;

	public Transform m_bgTran;

	public float m_bgScale = 0.7f;

	public bool EnableBgScrollRectNormal = true;

	private int m_touchNum;

	private Vector2 m_preNormation = Vector2.zero;

	private Vector2 m_preBgNormation = Vector2.zero;

	public void Init(ScrollRect p1, Transform p2, Transform p3)
	{
		m_bgRect = p1;
		m_bgTran = p2;
		ScaleTrans = p3;
		onValueChanged.AddListener(OnScrollValueChanged);
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		if (Input.touchCount <= 1)
		{
			m_preNormation = normalizedPosition;
			m_preBgNormation = m_bgRect.normalizedPosition;
			base.OnBeginDrag(p1);
		}
	}

	public override void OnDrag(PointerEventData p1)
	{
		if (Input.touchCount > 1)
		{
			m_touchNum = Input.touchCount;
		}
		else if (Input.touchCount == 1 && m_touchNum > 1)
		{
			m_touchNum = Input.touchCount;
			base.OnBeginDrag(p1);
		}
		else
		{
			base.OnDrag(p1);
		}
	}

	private void OnScrollValueChanged(Vector2 p1)
	{
		if (EnableBgScrollRectNormal)
		{
			m_bgRect.normalizedPosition = m_preBgNormation + (normalizedPosition - m_preNormation) * m_scaleFactor;
		}
	}

	private void Update()
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		float num = 0f;
		if (Math.Abs(axis) > 0.01f)
		{
			num = axis;
		}
		else if (Input.touchCount == 2)
		{
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			Vector2 vector3 = Vector2.zero;
			Vector2 vector4 = Vector2.zero;
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Moved)
				{
					if (i == 0)
					{
						vector = touch.deltaPosition;
					}
					else
					{
						vector2 = touch.deltaPosition;
					}
				}
				if (i == 0)
				{
					vector3 = touch.position;
				}
				else
				{
					vector4 = touch.position;
				}
			}
			float magnitude = (vector4 - vector3).magnitude;
			num = ((vector4 + vector2 - (vector3 + vector)).magnitude - magnitude) * 0.01f;
		}
		if (num != 0f && ScaleTrans != null)
		{
			Vector3 b = ScaleTrans.localScale + num * m_scaleFactor * Vector3.one;
			b.x = Mathf.Clamp(b.x, 0.74f, 1f);
			b.y = Mathf.Clamp(b.y, 0.74f, 1f);
			b.z = 1f;
			Vector3 localScale = Vector3.Lerp(ScaleTrans.localScale, b, 0.2f);
			ScaleTrans.localScale = localScale;
			bool flag = (horizontal = false);
			vertical = flag;
			if (m_bgTran != null)
			{
				m_bgTran.transform.localScale = localScale;
			}
		}
		else if (!vertical || !horizontal)
		{
			bool flag = (horizontal = true);
			vertical = flag;
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
	}
}
