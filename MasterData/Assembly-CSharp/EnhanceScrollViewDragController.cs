using UnityEngine;

public class EnhanceScrollViewDragController : MonoBehaviour
{
	private Vector2 lastPosition = Vector2.zero;

	private Vector2 cachedPosition = Vector2.zero;

	private GameObject dragTarget;

	private Camera targetCamera;

	private int rayCastMask;

	private bool dragStart;

	public void SetTargetCameraAndMask(Camera _1, int _1)
	{
		targetCamera = _1;
		rayCastMask = _1;
	}

	private void Update()
	{
		if (!(targetCamera == null))
		{
			ProcessTouchInput();
		}
	}

	private void ProcessMouseInput()
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (targetCamera == null)
			{
				return;
			}
			dragTarget = RayCast(targetCamera, Input.mousePosition);
			lastPosition.x = Input.mousePosition.x;
			lastPosition.y = Input.mousePosition.y;
		}
		if (Input.GetMouseButton(0))
		{
			if (dragTarget == null)
			{
				return;
			}
			cachedPosition.x = Input.mousePosition.x;
			cachedPosition.y = Input.mousePosition.y;
			Vector2 vector = cachedPosition - lastPosition;
			if (!dragStart && vector.sqrMagnitude != 0f)
			{
				dragStart = true;
			}
			lastPosition = cachedPosition;
		}
		if (Input.GetMouseButtonUp(0))
		{
			dragTarget = null;
			dragStart = false;
		}
	}

	private void ProcessTouchInput()
	{
		if (Input.touchCount <= 0)
		{
			return;
		}
		Touch touch = Input.GetTouch(0);
		if (touch.phase == TouchPhase.Began)
		{
			if (!(targetCamera == null))
			{
				dragTarget = RayCast(targetCamera, Input.mousePosition);
			}
		}
		else if (touch.phase == TouchPhase.Moved)
		{
			if (!(dragTarget == null) && !dragStart && touch.deltaPosition.sqrMagnitude != 0f)
			{
				dragStart = true;
			}
		}
		else if (touch.phase == TouchPhase.Ended)
		{
			dragTarget = null;
			dragStart = false;
		}
	}

	public GameObject RayCast(Camera _1, Vector3 _1)
	{
		Vector3 vector = _1.ScreenToViewportPoint(_1);
		if (float.IsNaN(vector.x) || float.IsNaN(vector.y))
		{
			return null;
		}
		if (vector.x < 0f || vector.x > 1f || vector.y < 0f || vector.y > 1f)
		{
			return null;
		}
		Ray ray = _1.ScreenPointToRay(_1);
		float maxDistance = 100f;
		RaycastHit[] array = Physics.RaycastAll(ray, maxDistance, rayCastMask);
		if (array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject = array[i].collider.gameObject;
				if (!(gameObject.GetComponent<UDragEnhanceView>() == null))
				{
					return gameObject;
				}
			}
		}
		return null;
	}
}
