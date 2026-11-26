using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[DisallowMultipleComponent]
public class UICameraProjectionSwitcher : MonoBehaviour
{
	private const bool c_useInputManager = false;

	[SerializeField]
	private Camera uiCamera;

	private bool _keyHooked;

	private void Reset()
	{
		uiCamera = gameObject.GetComponent<Camera>();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F4))
		{
			ToggleProjection();
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void HookKeyboard(bool willHook)
	{
		if (Application.isPlaying)
		{
			if (willHook)
			{
				InputManager.HookKey(EInputKeyType.EMainNumberF4, OnFKey);
				_keyHooked = true;
			}
			else
			{
				InputManager.UnhookKey(EInputKeyType.EMainNumberF4, OnFKey);
				_keyHooked = false;
			}
		}
	}

	private void OnFKey(bool ispress)
	{
		if (ispress)
		{
			ToggleProjection();
		}
	}

	private void ToggleProjection()
	{
		if ((bool)uiCamera)
		{
			if (uiCamera.orthographic)
			{
				SwitchToPerspective();
			}
			else
			{
				SwitchToOrthographic();
			}
			WorldAdapter.ShowFlyMsg("UI相机切换为 " + (uiCamera.orthographic ? "正交" : "透视"));
		}
	}

	private void SwitchToOrthographic()
	{
		uiCamera.orthographic = true;
		uiCamera.orthographicSize = 960f;
		uiCamera.farClipPlane = 1000f;
		uiCamera.nearClipPlane = -1000f;
	}

	private void SwitchToPerspective()
	{
		uiCamera.orthographic = false;
		uiCamera.fieldOfView = 30f;
		uiCamera.nearClipPlane = 0.01f;
		uiCamera.farClipPlane = 1000f;
	}
}
