using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF2.RichMan;

public class RichManCameraCtrlJoystick : JoystickBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler, IBeginDragHandler
{
	private int CFINCANEPGB = int.MinValue;

	private Vector2 ACEDCBDGEDK;

	private bool HGPABIMDCEM;

	public int minMovePixel = 4;

	private int BMAKJCOOAEO;

	public bool OCIOEKODNBC => CFINCANEPGB != int.MinValue;

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.InputCameraMoveBegin, IKDKPBFGCLO.position, null);
	}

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
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.InputCameraMoveStay, IKDKPBFGCLO.position, null);
	}

	void IPointerUpHandler.OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		if (CFINCANEPGB == IKDKPBFGCLO.pointerId)
		{
			CFINCANEPGB = int.MinValue;
			if (!HGPABIMDCEM)
			{
				APKKFIPLIFL(IKDKPBFGCLO);
			}
			HGPABIMDCEM = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.InputCameraMoveEnd, null, null);
		}
	}

	private void APKKFIPLIFL(PointerEventData DMLAAAJAFLL)
	{
		Singleton<EALCOLPADAD>.Instance.APKKFIPLIFL(DMLAAAJAFLL);
	}

	void IPointerDownHandler.OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.pointerId >= -1 && !OCIOEKODNBC)
		{
			CFINCANEPGB = IKDKPBFGCLO.pointerId;
			BMAKJCOOAEO = minMovePixel * minMovePixel;
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnPointerDown, null, null);
		}
	}
}
