using UnityEngine;

public class BuildCamera : HotBehaviour
{
	private Vector3 offsetPosition;

	public float distance;

	public float scrollspeed = 1f;

	public float rotateSpeed = 2f;

	public Transform BuildPoint;

	public Camera mainCamera;

	public float fieldOfViewMin = 20f;

	public float fieldOfviewMax = 100f;

	private bool isRotating;

	private Vector3 old1;

	private Vector3 old2;

	private void Start()
	{
	}

	public override void Update()
	{
		RotateView();
		ScrollView();
	}

	private void ScrollView()
	{
		distance = offsetPosition.magnitude;
		distance += Input.GetAxis("Mouse ScrollWheel") * scrollspeed;
		offsetPosition = offsetPosition.normalized * distance;
	}

	private void RotateView()
	{
		if (Input.GetMouseButtonDown(0))
		{
			isRotating = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			isRotating = false;
		}
		if (isRotating)
		{
			transform.RotateAround(BuildPoint.position, BuildPoint.up, rotateSpeed * Input.GetAxis("Mouse X"));
			Vector3 position = transform.position;
			Quaternion rotation = transform.rotation;
			transform.RotateAround(BuildPoint.position, transform.right, (0f - rotateSpeed) * Input.GetAxis("Mouse Y"));
			float x = transform.eulerAngles.x;
			if (x < 30f || x > 80f)
			{
				transform.position = position;
				transform.rotation = rotation;
			}
		}
		offsetPosition = transform.position - BuildPoint.position;
	}

	private void ScrollwheelScale()
	{
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		Vector3 a = touch.position;
		Vector3 b = touch2.position;
		float num = Mathf.Abs(a.x - b.x);
		float num2 = Mathf.Abs(a.y - b.y);
		if (touch2.phase == TouchPhase.Began)
		{
			old1 = a;
			old2 = b;
		}
		else if (touch.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved)
		{
			float num3 = Vector3.Distance(a, b);
			float num4 = Vector3.Distance(old1, old2);
			mainCamera.fieldOfView -= num3 - num4;
			mainCamera.fieldOfView = Mathf.Clamp(mainCamera.fieldOfView, fieldOfViewMin, fieldOfviewMax);
		}
	}
}
