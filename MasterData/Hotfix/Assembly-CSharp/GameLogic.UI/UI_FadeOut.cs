using UnityEngine;

namespace GameLogic.UI;

public class UI_FadeOut : MonoBehaviour
{
	public enum MotionMode
	{
		Clip,
		Postion
	}

	public GameObject uiObjRoot;

	public UIPanel uiObjMske;

	public MotionMode motionMode;

	public Vector2 maskForm;

	public Vector2 maskTo;

	public Vector3 PosForm;

	public Vector3 PosTo;

	public float openSpeed = 1f;

	public CallBack_UICmdEndCallBack callBackOpen;

	public CallBack_UICmdEndCallBack callBaclClose;

	private FadeOutState _State;

	private float _TimeOpen;

	private Vector4 _motionfrom;

	private Vector4 _motionto;

	private void Start()
	{
		if (!NGUITools.GetActive(uiObjRoot))
		{
			_State = FadeOutState.Close;
		}
		else
		{
			_State = FadeOutState.Open;
		}
	}

	private void Update()
	{
		if (_State == FadeOutState.MotionOpen)
		{
			MotionOpen();
		}
		else if (_State == FadeOutState.MotionClose)
		{
			MotionClose();
		}
	}

	public void Open()
	{
		if (!NGUITools.GetActive(uiObjRoot))
		{
			NGUITools.SetActive(uiObjRoot, state: true);
		}
		if (_State != FadeOutState.MotionOpen && _State != FadeOutState.Open)
		{
			_TimeOpen = 0f;
			_motionfrom = Vector4.zero;
			_motionfrom.z = maskForm.x;
			_motionfrom.w = maskForm.y;
			_motionto = Vector4.zero;
			_motionto.z = maskTo.x;
			_motionto.w = maskTo.y;
			_State = FadeOutState.MotionOpen;
		}
	}

	public void Clsoe()
	{
		if (NGUITools.GetActive(uiObjRoot) && _State != FadeOutState.MotionClose && _State != FadeOutState.Close)
		{
			_State = FadeOutState.MotionClose;
		}
	}

	private void MotionOpen()
	{
		_TimeOpen += Time.unscaledDeltaTime * openSpeed;
		uiObjMske.baseClipRegion = Vector4.Lerp(_motionfrom, _motionto, _TimeOpen);
		if (_TimeOpen >= 1f)
		{
			_State = FadeOutState.Open;
			if (callBackOpen != null)
			{
				callBackOpen();
			}
		}
	}

	private void MotionClose()
	{
		if (NGUITools.GetActive(uiObjRoot))
		{
			NGUITools.SetActive(uiObjRoot, state: false);
		}
		_State = FadeOutState.Close;
	}
}
