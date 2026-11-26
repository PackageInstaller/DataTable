using UnityEngine;

[ExecuteInEditMode]
public class Billboard : MonoBehaviour
{
	public Transform camera;

	public bool LockY = true;

	private void OnEnable()
	{
		camera = Camera.main?.transform;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if ((bool)camera)
		{
			transform.LookAt(camera);
		}
		if (LockY)
		{
			Vector3 eulerAngles = transform.eulerAngles;
			eulerAngles.x = 0f;
			eulerAngles.z = 0f;
			transform.eulerAngles = eulerAngles;
		}
	}
}
