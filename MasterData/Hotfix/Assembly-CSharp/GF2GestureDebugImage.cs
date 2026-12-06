using System;
using UnityEngine;

public class GF2GestureDebugImage : MonoBehaviour
{
	public int Index;

	public Vector2 TouchPos;

	public float realTouchSize = 200f;

	public Vector2 realTouchPos_1;

	public Vector2 realTouchPos_2;

	public int ClickCount;

	public int CurClickCount;

	public bool _isDown;

	private Action<bool, int> FGNHPJLEHHM;

	private Action<int> CBHBFCDKKIE;

	public void NLKENMHHMMI()
	{
		CBHBFCDKKIE?.Invoke(Index);
	}

	private bool JMNHIMOGGOP(Vector2 GPDEHDDBFLP)
	{
		bool num = GPDEHDDBFLP.x >= realTouchPos_1.x && GPDEHDDBFLP.y >= realTouchPos_1.y;
		bool flag = GPDEHDDBFLP.x <= realTouchPos_2.x && GPDEHDDBFLP.y <= realTouchPos_2.y;
		return num & flag;
	}

	public void LBLKBMOLPIP(Vector2 MGEGDOCHNPA)
	{
		TouchPos = MGEGDOCHNPA;
		Vector2 vector = new Vector2(TouchPos.x * (float)Screen.width, TouchPos.y * (float)Screen.height);
		realTouchPos_1 = new Vector2(vector.x - realTouchSize, vector.y - realTouchSize);
		realTouchPos_2 = new Vector2(vector.x + realTouchSize, vector.y + realTouchSize);
		_ = GF2GestureDebug.IMEHFOJFKKB.IsShowGestureLog;
	}

	private bool JMNHIMOGGOP(Vector3 GPDEHDDBFLP)
	{
		bool num = GPDEHDDBFLP.x >= realTouchPos_1.x && GPDEHDDBFLP.y >= realTouchPos_1.y;
		bool flag = GPDEHDDBFLP.x <= realTouchPos_2.x && GPDEHDDBFLP.y <= realTouchPos_2.y;
		return num & flag;
	}

	private void Update()
	{
		if (Input.touchCount == 0)
		{
			return;
		}
		Touch touch = Input.GetTouch(Input.touchCount - 1);
		if (touch.phase == TouchPhase.Began)
		{
			Vector3 gPDEHDDBFLP = touch.position;
			if (JMNHIMOGGOP(gPDEHDDBFLP))
			{
				JCFOHGPFPIK();
			}
			_ = GF2GestureDebug.IMEHFOJFKKB.IsShowGestureLog;
		}
		else if (touch.phase == TouchPhase.Ended)
		{
			Vector3 gPDEHDDBFLP2 = touch.position;
			if (JMNHIMOGGOP(gPDEHDDBFLP2))
			{
				NLKENMHHMMI();
			}
			_ = GF2GestureDebug.IMEHFOJFKKB.IsShowGestureLog;
		}
	}

	public void DIGOJDHEGMN(Action<bool, int> EKKHGACDHMG)
	{
		FGNHPJLEHHM = EKKHGACDHMG;
	}

	public void JJKOIHPNNIE(Action<int> GNLFFHHNAOP)
	{
		CBHBFCDKKIE = GNLFFHHNAOP;
	}

	public void EPDKAKLDBIC()
	{
		_isDown = false;
		CurClickCount = 0;
	}

	public bool IHAMJFLOMOM()
	{
		if (_isDown)
		{
			return CurClickCount >= ClickCount;
		}
		return false;
	}

	public void JCFOHGPFPIK()
	{
		_isDown = !_isDown;
		CurClickCount++;
		if (CurClickCount >= ClickCount)
		{
			FGNHPJLEHHM?.Invoke(_isDown, Index);
		}
	}
}
