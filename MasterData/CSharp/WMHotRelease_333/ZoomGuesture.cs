using UnityEngine;

public class ZoomGuesture : SmoothHotBehaviour
{
	private GameCamera _cameraCtrl;

	public static float zoom = 0.015f;

	private Touch oldTouch1;

	private Touch oldTouch2;

	public bool enableScale;

	private int _lastTouchCount;

	public void Init(GameCamera cameraCtrl)
	{
		_cameraCtrl = cameraCtrl;
	}

	protected override void SmoothUpdate(float deltaTime)
	{
		if (!enableScale)
		{
			return;
		}
		float num = 0f;
		if (!HotApp.inst.IsEditor && (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID || WMUtilPlatform.OSPlatform == WMOSPlatform.IOS))
		{
			if (Input.touchCount <= 1)
			{
				_lastTouchCount = Input.touchCount;
				return;
			}
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (_lastTouchCount <= 1)
			{
				oldTouch2 = touch2;
				oldTouch1 = touch;
				_lastTouchCount = 2;
				return;
			}
			float num2 = Vector2.Distance(oldTouch1.position, oldTouch2.position);
			float num3 = Vector2.Distance(touch.position, touch2.position);
			float num4 = num3 - num2;
			num = num4 * zoom;
			oldTouch1 = touch;
			oldTouch2 = touch2;
		}
		else
		{
			Vector3 mousePosition = Input.mousePosition;
			if (mousePosition.x < 0f || mousePosition.y < 0f || mousePosition.x > (float)Screen.width || mousePosition.y > (float)Screen.height)
			{
				return;
			}
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (axis < 0f)
			{
				num = -2f;
			}
			else
			{
				num = ((axis != 0f) ? 2f : 0f);
			}
		}
		if (num != 0f)
		{
			_cameraCtrl.AddDistance(num);
		}
	}
}
