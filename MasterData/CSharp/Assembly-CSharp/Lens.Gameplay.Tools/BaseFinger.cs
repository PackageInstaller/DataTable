using UnityEngine;

namespace Lens.Gameplay.Tools;

public class BaseFinger
{
	public int fingerId;

	public int clickCount;

	public Vector2 startPosition;

	public Vector2 position;

	public Vector2 deltaPosition;

	public float startActionTime;

	public float actionTime;

	public float deltaTime;

	public bool stayEnd;

	public float radius;

	public Camera camera;

	public GameObject go;

	public bool isOverUI;

	public virtual Gesture GetGesture(Gesture gesture = null)
	{
		if (gesture == null)
		{
			gesture = new Gesture();
		}
		gesture.fingerId = fingerId;
		gesture.clickCount = clickCount;
		gesture.startPosition = startPosition;
		gesture.position = position;
		gesture.deltaPosition = deltaPosition;
		gesture.actionTime = actionTime;
		gesture.deltaTime = deltaTime;
		gesture.isOverUI = isOverUI;
		gesture.radius = radius;
		gesture.camera = camera;
		gesture.go = go;
		return gesture;
	}
}
