using UnityEngine;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class CircleClickArea : MonoBehaviour, ICanvasRaycastFilter
{
	[Tooltip("点击检测半径")]
	public float customRadius = 100f;

	private RectTransform rectTransform;

	private void Awake()
	{
		rectTransform = transform as RectTransform;
	}

	public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		if (rectTransform == null)
		{
			rectTransform = transform as RectTransform;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint);
		Vector2 center = rectTransform.rect.center;
		float num = Vector2.Distance(localPoint, center);
		float num2 = customRadius;
		return num <= num2;
	}
}
