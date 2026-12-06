using UnityEngine;

namespace VolumetricLightsDemo;

public class FenceGen : MonoBehaviour
{
	public int count;

	public float delay = 0.1f;

	public Vector3 step = new Vector3(0f, 0f, -2f);

	private float last;

	private Vector3 pos;

	private void Start()
	{
		pos = transform.position;
	}

	private void Update()
	{
		if (!(Time.time - last < delay))
		{
			last = Time.time;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.position = pos;
			pos += step;
			gameObject.transform.localScale = new Vector3(1f, 4f, 1f);
			if (--count < 0)
			{
				Object.Destroy(this);
			}
		}
	}
}
