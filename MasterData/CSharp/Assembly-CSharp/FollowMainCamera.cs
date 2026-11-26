using UnityEngine;

[ExecuteInEditMode]
public class FollowMainCamera : MonoBehaviour
{
	[HideInInspector]
	public Camera camera;

	private void LateUpdate()
	{
		Camera main = Camera.main;
		if (camera != null)
		{
			main = camera;
		}
		if (main != null)
		{
			transform.position = main.transform.position;
			transform.rotation = main.transform.rotation;
		}
	}
}
