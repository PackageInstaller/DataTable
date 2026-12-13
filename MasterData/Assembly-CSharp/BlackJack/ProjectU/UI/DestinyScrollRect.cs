using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyScrollRect : ScrollRect
{
	public float ScaleFactor = 0.5f;

	public float FMinPos;

	public float FMaxPos = 1f;

	private int touchNum;

	public Transform ScaleTrans;

	public bool TweenPlaying;

	private float preX;

	private float preY;

	public override void OnBeginDrag(PointerEventData _1)
	{
		if (Input.touchCount <= 1)
		{
			base.OnBeginDrag(_1);
		}
	}

	public override void OnDrag(PointerEventData _1)
	{
		if (Input.touchCount > 1)
		{
			touchNum = Input.touchCount;
		}
		else if (Input.touchCount == 1 && touchNum > 1)
		{
			touchNum = Input.touchCount;
			base.OnBeginDrag(_1);
		}
		else
		{
			base.OnDrag(_1);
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
			Vector3 b = ScaleTrans.localScale + num * ScaleFactor * Vector3.one;
			b.x = Mathf.Clamp(b.x, 0.4f, 1f);
			b.y = Mathf.Clamp(b.y, 0.4f, 1f);
			b.z = 1f;
			ScaleTrans.localScale = Vector3.Lerp(ScaleTrans.localScale, b, 0.2f);
			bool flag = (horizontal = false);
			vertical = flag;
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
		if (!TweenPlaying)
		{
			horizontalNormalizedPosition = Mathf.Clamp(horizontalNormalizedPosition, FMinPos, FMaxPos);
		}
	}
}
