using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace zFrame.UI;

public class Joystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	[Flags]
	public enum EEKOGDKBJBJ
	{
		Horizontal = 1,
		Vertical = 2
	}

	public float maxRadius = 100f;

	[NMKPAEPOEJL]
	public EEKOGDKBJBJ activatedAxis = (EEKOGDKBJBJ)(-1);

	[SerializeField]
	private bool dynamic = true;

	[SerializeField]
	private Transform handle;

	[SerializeField]
	private Transform backGround;

	private Vector3 OAJEPFGMBPA;

	private Vector3 EGEICLKJJBG;

	private int CFINCANEPGB = int.MinValue;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	public bool JOLGEEEFOGF
	{
		get
		{
			return dynamic;
		}
		set
		{
			if (dynamic != value)
			{
				dynamic = value;
				FONJPOOHKJM();
			}
		}
	}

	private void FONJPOOHKJM()
	{
		if (!dynamic)
		{
			OAJEPFGMBPA = backGround.localPosition;
		}
		GetComponent<Image>().raycastTarget = dynamic;
		handle.GetComponent<Image>().raycastTarget = !dynamic;
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		backGround.GetComponent<CanvasGroup>().alpha = 1f;
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
			EGEICLKJJBG = IKDKPBFGCLO.position;
			if (dynamic)
			{
				EGEICLKJJBG.set_Item(2, IKDKPBFGCLO.pressEventCamera?.WorldToScreenPoint(backGround.position).z ?? backGround.position.z);
				backGround.position = IKDKPBFGCLO.pressEventCamera?.ScreenToWorldPoint(EGEICLKJJBG) ?? EGEICLKJJBG;
			}
			OnPointerDown.Invoke(IKDKPBFGCLO.position);
		}
	}

	private void OnDisable()
	{
		CBLMKHBIEGF();
	}

	private void CBLMKHBIEGF()
	{
		backGround.GetComponent<CanvasGroup>().alpha = 0.3f;
		backGround.localPosition = OAJEPFGMBPA;
		handle.localPosition = Vector3.zero;
		CFINCANEPGB = int.MinValue;
	}

	private void Awake()
	{
		OAJEPFGMBPA = backGround.localPosition;
	}

	private void Update()
	{
		OnValueChanged.Invoke(handle.localPosition / maxRadius);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CBLMKHBIEGF();
			OnPointerUp.Invoke(IKDKPBFGCLO.position);
		}
	}

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			Vector2 vector = IKDKPBFGCLO.position - (Vector2)EGEICLKJJBG;
			float num = Mathf.Clamp(Vector3.Magnitude(vector), 0f, maxRadius);
			Vector2 vector2 = new Vector2
			{
				x = (((activatedAxis & EEKOGDKBJBJ.Horizontal) != 0) ? (vector.normalized * num).x : 0f),
				y = (((activatedAxis & EEKOGDKBJBJ.Vertical) != 0) ? (vector.normalized * num).y : 0f)
			};
			handle.localPosition = vector2;
		}
	}
}
