using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GFInputField : InputField
{
	public Vector2 caretOffset;

	private Action OKCABOIJOLP;

	protected override void Awake()
	{
		base.Awake();
		if (KBEBLHEANKM.BAJCCPMCAIN())
		{
			gameObject.GGIKAPJFCNL<UGUIVietnameseInputBridge>();
		}
	}

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		if (OKCABOIJOLP != null)
		{
			OKCABOIJOLP();
		}
	}

	protected override void LateUpdate()
	{
		base.LateUpdate();
		if (Application.isPlaying)
		{
			Transform child = transform.GetChild(0);
			Vector3 localPosition = child.localPosition;
			localPosition.x += caretOffset.x;
			localPosition.y += caretOffset.y;
			child.localPosition = localPosition;
		}
	}

	public void FKMOPLFDHKC(Action JJKNCOLEFOO)
	{
		OKCABOIJOLP = JJKNCOLEFOO;
	}
}
