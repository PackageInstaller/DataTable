using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingJoystick : Joystick
{
	private Camera camera;

	protected override void Start()
	{
		camera = GameObject.Find("[UI Camera]").GetComponent<Camera>();
		base.Start();
		background.gameObject.SetActive(value: false);
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, Input.mousePosition, camera, out var localPoint);
		background.anchoredPosition = localPoint;
		background.gameObject.SetActive(value: true);
		base.OnPointerDown(eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		background.gameObject.SetActive(value: false);
		base.OnPointerUp(eventData);
	}
}
