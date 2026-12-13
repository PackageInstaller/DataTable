using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIScale : MonoBehaviour
{
	public float ScaleFactor = 0.5f;

	public Transform ScaleTarget;

	public ScrollRect DisableScrollRc;

	private bool Scaling;

	private void Update()
	{
		if (ScaleTarget == null)
		{
			return;
		}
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
		else
		{
			Scaling = false;
		}
		if (num != 0f)
		{
			Vector3 b = ScaleTarget.localScale + num * ScaleFactor * Vector3.one;
			b.x = Mathf.Clamp(b.x, 0.5f, 1.5f);
			b.y = Mathf.Clamp(b.y, 0.5f, 1.5f);
			b.z = 1f;
			ScaleTarget.localScale = Vector3.Lerp(ScaleTarget.localScale, b, 0.2f);
			if (DisableScrollRc != null)
			{
				DisableScrollRc.enabled = false;
			}
			Scaling = true;
		}
		else if (!Scaling && DisableScrollRc != null)
		{
			DisableScrollRc.enabled = true;
		}
	}
}
