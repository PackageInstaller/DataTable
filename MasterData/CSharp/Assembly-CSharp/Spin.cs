using UnityEngine;

[ExecuteAlways]
public class Spin : MonoBehaviour
{
	public float speed = 10f;

	public Vector3 rotationAxis;

	private void Update()
	{
		transform.Rotate(rotationAxis, speed * Time.deltaTime);
	}
}
