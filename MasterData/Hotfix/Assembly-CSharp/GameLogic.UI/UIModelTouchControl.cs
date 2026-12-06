using UnityEngine;

namespace GameLogic.UI;

public class UIModelTouchControl : MonoBehaviour
{
	private static readonly float _FACTOR_SCALE = 20f;

	public Transform uiTrans_cameraRoot;

	public Transform uiTrans_dragRoot;

	public float YMax;

	public float YMin;

	public float ScaleMax;

	public float ScaleMin;

	public void CallBack_drag(Vector2 in_delta)
	{
		if (Mathf.Abs(in_delta.x) > Mathf.Abs(in_delta.y))
		{
			doRotate(in_delta.x);
		}
	}

	public void CallBack_scale(float in_scaleChange)
	{
		float num = in_scaleChange * _FACTOR_SCALE;
		float z = uiTrans_cameraRoot.localPosition.z;
		z -= num;
		z = Mathf.Clamp(z, ScaleMax, ScaleMin);
		uiTrans_cameraRoot.localPosition = new Vector3(uiTrans_cameraRoot.localPosition.x, uiTrans_cameraRoot.localPosition.y, z);
	}

	public void Reset()
	{
		resetRotate();
		resetMove();
		resetScale();
	}

	private void resetRotate()
	{
		uiTrans_dragRoot.localRotation = Quaternion.identity;
	}

	private void resetMove()
	{
		uiTrans_cameraRoot.localPosition = Vector3.zero;
	}

	private void resetScale()
	{
		uiTrans_cameraRoot.localPosition = Vector3.zero;
	}

	private void doRotate(float in_deltaX)
	{
		uiTrans_dragRoot.Rotate(Vector3.up, -0.5f * in_deltaX);
	}

	private void doMove(float in_deltaY)
	{
		float value = uiTrans_cameraRoot.localPosition.y - in_deltaY;
		value = Mathf.Clamp(value, YMin, YMax);
		uiTrans_cameraRoot.localPosition = new Vector3(uiTrans_cameraRoot.localPosition.x, value, uiTrans_cameraRoot.localPosition.z);
	}
}
