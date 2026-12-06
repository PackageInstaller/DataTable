using UnityEngine;

public class ShakeAmplitudeAmplifiers : MonoBehaviour
{
	public Transform root;

	public Transform target;

	public Vector3 offset = Vector3.zero;

	public float scale = 1.2f;

	private void Update()
	{
		transform.position = root.position + (target.position - root.position) * scale + offset;
	}
}
