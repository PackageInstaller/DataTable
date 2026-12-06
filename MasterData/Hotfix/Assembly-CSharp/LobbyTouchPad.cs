using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class LobbyTouchPad : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler, IPointerClickHandler
{
	[Serializable]
	public class Vector2Event : UnityEvent<Vector2>
	{
		public Vector2Event()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	[Serializable]
	public class FloatEvent : UnityEvent<float>
	{
		public FloatEvent()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	[Header("单指拖动增量（屏幕像素）")]
	public Vector2Event onDrag;

	[Header("双指缩放增量（>0 放大，<0 缩小）")]
	public FloatEvent onPinch;

	private List<int> LFEBEJGJDGC = new List<int>(2);

	private Vector2 DOLAKALEIDF;

	private bool BLJLIJGGMJA;

	private float PNEFPCPNPHN;

	private bool HGJAKCJODJG;

	private bool DHDGADNDEDH;

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (LFEBEJGJDGC.Remove(IKDKPBFGCLO.pointerId))
		{
			bool num = HGJAKCJODJG && LFEBEJGJDGC.Count == 1;
			if (LFEBEJGJDGC.Count < 2)
			{
				PNEFPCPNPHN = 0f;
				HGJAKCJODJG = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadPinch, 0f, null);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadPointerUp, IKDKPBFGCLO, null);
			if (num)
			{
				CAHBKBDHHFP();
			}
		}
	}

	private Touch? OKDLFKDFPCM(int CFINCANEPGB)
	{
		Touch[] touches = GFInput.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch value = touches[i];
			if (value.fingerId == CFINCANEPGB)
			{
				return value;
			}
		}
		return null;
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (!DHDGADNDEDH)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadClick, IKDKPBFGCLO.position, null);
		}
	}

	private float OBAFJJDEOEP()
	{
		if (LFEBEJGJDGC.Count < 2)
		{
			return 0f;
		}
		Touch? touch = OKDLFKDFPCM(LFEBEJGJDGC.get_Item(0));
		Touch? touch2 = OKDLFKDFPCM(LFEBEJGJDGC.get_Item(1));
		if (touch.HasValue && touch2.HasValue)
		{
			return Vector2.Distance(touch.Value.position, touch2.Value.position);
		}
		return PNEFPCPNPHN;
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (LFEBEJGJDGC.Count != 1 || LFEBEJGJDGC.get_Item(0) != IKDKPBFGCLO.pointerId || HGJAKCJODJG)
		{
			return;
		}
		Vector2 position = IKDKPBFGCLO.position;
		if (BLJLIJGGMJA)
		{
			DOLAKALEIDF = position;
			BLJLIJGGMJA = false;
			return;
		}
		Vector2 vector = position - DOLAKALEIDF;
		if (vector.magnitude > 0.01f)
		{
			DHDGADNDEDH = true;
		}
		onDrag?.Invoke(vector);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadDrag, vector, null);
		DOLAKALEIDF = position;
	}

	private void CAHBKBDHHFP()
	{
		Touch? touch = OKDLFKDFPCM(LFEBEJGJDGC.get_Item(0));
		BLJLIJGGMJA = !touch.HasValue;
		DOLAKALEIDF = (touch.HasValue ? touch.Value.position : Vector2.zero);
		PointerEventData sender = new PointerEventData(EventSystem.current)
		{
			pointerId = LFEBEJGJDGC.get_Item(0),
			position = DOLAKALEIDF,
			button = PointerEventData.InputButton.Left
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadPointerDown, sender, null);
	}

	private void Update()
	{
		if (LFEBEJGJDGC.Count == 2)
		{
			float num = OBAFJJDEOEP();
			if (PNEFPCPNPHN > 0f)
			{
				float num2 = num - PNEFPCPNPHN;
				onPinch?.Invoke(num2);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadPinch, num2, null);
			}
			PNEFPCPNPHN = num;
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (LFEBEJGJDGC.Count < 2 && !LFEBEJGJDGC.Contains(IKDKPBFGCLO.pointerId))
		{
			LFEBEJGJDGC.Add(IKDKPBFGCLO.pointerId);
			if (LFEBEJGJDGC.Count == 1)
			{
				DOLAKALEIDF = IKDKPBFGCLO.position;
				BLJLIJGGMJA = false;
				DHDGADNDEDH = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnTouchPadPointerDown, IKDKPBFGCLO, null);
			}
			else if (LFEBEJGJDGC.Count == 2)
			{
				PNEFPCPNPHN = OBAFJJDEOEP();
				HGJAKCJODJG = true;
				DHDGADNDEDH = true;
			}
		}
	}
}
