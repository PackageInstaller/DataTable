using UnityEngine;

namespace VolumetricLightsDemo;

public class CubeGen : MonoBehaviour
{
	public int count;

	public float delay = 0.1f;

	private float last;

	private void Update()
	{
		if (!(Time.time - last < delay))
		{
			last = Time.time;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.position = transform.position;
			gameObject.transform.localScale = Vector3.one * Random.Range(0.5f, 1.5f);
			gameObject.transform.forward = Random.onUnitSphere;
			gameObject.AddComponent<Rigidbody>();
			if (--count < 0)
			{
				Object.Destroy(this);
			}
		}
	}
}
