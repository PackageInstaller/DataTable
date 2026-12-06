using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

public class CameraJoystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private int CFINCANEPGB = int.MinValue;

	private Vector2 ACEDCBDGEDK;

	private bool HGPABIMDCEM;

	public int minMovePixel = 4;

	private int BMAKJCOOAEO;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	void IDragHandler.OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB != IKDKPBFGCLO.pointerId)
		{
			return;
		}
		if (!HGPABIMDCEM)
		{
			if (IKDKPBFGCLO.delta.sqrMagnitude < (float)BMAKJCOOAEO)
			{
				return;
			}
			HGPABIMDCEM = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000058u, null);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1101003u, IKDKPBFGCLO.position);
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
			BMAKJCOOAEO = minMovePixel * minMovePixel;
		}
	}

	private void GCOIBHGFMOC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CFINCANEPGB = int.MinValue;
		HGPABIMDCEM = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(1101005u, null);
	}

	public void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000079u, GCOIBHGFMOC);
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1000079u, GCOIBHGFMOC);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			HGPABIMDCEM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(1101005u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000058u, null);
		}
	}
}
