using UnityEngine;

[ExecuteInEditMode]
public class RotateY : MonoBehaviour
{
	public Vector3 rotateSpeed = new Vector3(0f, 12f, 0f);

	private void Update()
	{
		transform.eulerAngles += rotateSpeed;
	}
}
