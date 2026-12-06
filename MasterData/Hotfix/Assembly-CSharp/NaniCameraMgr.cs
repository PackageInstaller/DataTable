using Framework.Helper;
using GameLogic.Helper;
using InputWrapper;
using UnityEngine;

public class NaniCameraMgr : MonoBehaviour
{
	[Header("通用点击")]
	public GameObject uiObj_click;

	private Camera _uiCamera;

	private void Awake()
	{
		Misc.SetLayer(uiObj_click, 6);
		_uiCamera = GetComponent<Camera>();
	}

	private void OnEnable()
	{
		GLMisc.SetActive(uiObj_click, in_enable: false);
	}

	private void Update()
	{
		if (UnityEngine.Input.GetMouseButtonDown(0))
		{
			setClick();
		}
	}

	private void setClick()
	{
		if (_uiCamera != null && InputWrapper.Input.touchCount > 0)
		{
			GLMisc.SetActive(uiObj_click, in_enable: false);
			GLMisc.SetActive(uiObj_click, in_enable: true);
			Vector2 rawPosition = InputWrapper.Input.GetTouch(0).rawPosition;
			Vector3 position = _uiCamera.ScreenToWorldPoint(new Vector3(rawPosition.x, rawPosition.y, 0f));
			uiObj_click.transform.position = position;
		}
	}
}
