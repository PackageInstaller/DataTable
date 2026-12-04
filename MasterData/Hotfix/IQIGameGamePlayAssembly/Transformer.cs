using UnityEngine;

[AddComponentMenu("Base/Transformer")]
public class Transformer : MonoBehaviour
{
	public enum transType
	{
		Transform,
		sinTransform,
		randomTransform
	}

	[Header("v1.3")]
	public float delay;

	public float life;

	public transType transformType;

	[Header("Transform")]
	public Vector3 moveSpeed = new Vector3(0f, 0f, 0f);

	public Vector3 rotateSpeed = new Vector3(0f, 0f, 0f);

	public Vector3 scaleSpeed = new Vector3(0f, 0f, 0f);

	[Header("Sin Transform")]
	public Vector3 sinRange = new Vector3(0f, 0f, 0f);

	public float sinFrequency = 5f;

	[Header("Random Transform")]
	public Vector3 randomRange = new Vector3(0f, 0f, 0f);

	public float randomFrequency = 1f;

	private Transform myTransform;

	private float tempTimer;

	private void Start()
	{
		myTransform = transform;
		tempTimer = 1f / randomFrequency;
		if (delay > 0f)
		{
			gameObject.SetActive(value: false);
			Invoke("JasonCreate", delay);
		}
		if (life > 0f)
		{
			Invoke("JasonDelete", life);
		}
	}

	private void Update()
	{
		if (transformType == transType.Transform)
		{
			if (moveSpeed != Vector3.zero)
			{
				myTransform.Translate(moveSpeed * Time.deltaTime, Space.Self);
				return;
			}
			if (rotateSpeed != Vector3.zero)
			{
				myTransform.Rotate(rotateSpeed * Time.deltaTime, Space.Self);
			}
			if (scaleSpeed != Vector3.zero)
			{
				myTransform.localScale += scaleSpeed;
			}
		}
		else if (transformType == transType.sinTransform)
		{
			float x = Mathf.Sin(Time.time * sinFrequency) * sinRange.x;
			float y = Mathf.Sin(Time.time * sinFrequency) * sinRange.y;
			float z = Mathf.Sin(Time.time * sinFrequency) * sinRange.z;
			if (sinRange != Vector3.zero)
			{
				myTransform.localPosition = new Vector3(x, y, z);
			}
		}
		else if (transformType == transType.randomTransform)
		{
			float x2 = Random.Range(0f - randomRange.x, randomRange.x);
			float y2 = Random.Range(0f - randomRange.y, randomRange.y);
			float z2 = Random.Range(0f - randomRange.z, randomRange.z);
			tempTimer -= Time.deltaTime;
			if (randomRange != Vector3.zero && tempTimer <= 0f)
			{
				myTransform.localPosition = new Vector3(x2, y2, z2);
				tempTimer = 1f / randomFrequency;
			}
		}
	}

	private void JasonCreate()
	{
		gameObject.SetActive(value: true);
	}

	private void JasonDelete()
	{
		Object.Destroy(gameObject);
	}
}
