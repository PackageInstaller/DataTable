using UnityEngine;

public class GPU_InstanceFish : MonoBehaviour
{
	private struct MatriceData
	{
		public Matrix4x4[] matrice;
	}

	public struct BoidData
	{
		public Vector3 position;

		public Vector3 scale;

		public Vector3 direction;

		public float speed;

		public float sinOffset;

		public float amplitude;

		public Vector3 lastFramePosition;
	}

	[Header("\ufffd\ufffdȾ")]
	public Mesh fishMesh;

	public Material fishMat;

	[Header("\ufffd\ufffd\ufffd\ufffd")]
	[Range(1f, 10f)]
	public int cylinderNumber = 1;

	[Range(1f, 1023f)]
	public int fishCount = 100;

	[Header("\ufffd\ufffd\ufffdɷ\ufffdΧ")]
	[Range(1f, 100f)]
	public float insideRadius = 5f;

	[Range(1f, 50f)]
	public float outRadius = 10f;

	[Range(1f, 50f)]
	public float height = 1f;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	[Range(0.1f, 50f)]
	public float baseSpeed = 1f;

	[Range(0.01f, 5f)]
	public float baseScale = 1f;

	[Range(0.1f, 5f)]
	public float baseSinFrequency = 1f;

	[Range(0.1f, 5f)]
	public float baseSinAmplitude = 1f;

	[Header("\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd")]
	[Range(0f, 1f)]
	public float baseSinOffsetRange = 1f;

	[Range(0f, 1f)]
	public float scaleDifference = 0.5f;

	[Range(0f, 1f)]
	public float speedDifference = 0.5f;

	[Range(0f, 1f)]
	public float amplitudeDifference = 0.5f;

	private MatriceData[] matriceGroup;

	private BoidData[] boidData;

	private Transform selfTransform;

	private void Start()
	{
		matriceGroup = new MatriceData[cylinderNumber];
		for (int i = 0; i < matriceGroup.Length; i++)
		{
			matriceGroup[i].matrice = new Matrix4x4[fishCount];
		}
		boidData = new BoidData[fishCount];
		selfTransform = transform;
		if (insideRadius >= outRadius)
		{
			outRadius = insideRadius + 0.1f;
		}
		InitFish();
	}

	private void OnValidate()
	{
		if (insideRadius >= outRadius)
		{
			outRadius = insideRadius + 0.1f;
		}
	}

	private void InitFish()
	{
		for (int i = 0; i < fishCount; i++)
		{
			float num = Random.Range(insideRadius, outRadius);
			Vector2 normalized = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
			normalized *= num;
			boidData[i].position = selfTransform.position + selfTransform.rotation * new Vector3(normalized.x, Random.Range(0f - height, height), normalized.y);
			boidData[i].scale = Vector3.one * Random.Range(1f - scaleDifference, 1f + scaleDifference);
			boidData[i].speed = baseSpeed * Random.Range(1f - speedDifference, 1f + speedDifference) * 10f;
			boidData[i].direction = Vector3.forward;
			boidData[i].sinOffset = Random.Range(0f, 6.283185f * baseSinOffsetRange);
			boidData[i].amplitude = Random.Range(1f - amplitudeDifference, 1f + amplitudeDifference);
		}
	}

	private void Update()
	{
		if (!fishMesh || !fishMat)
		{
			return;
		}
		for (int i = 0; i < fishCount; i++)
		{
			boidData[i].speed = baseSpeed;
			boidData[i].scale = Vector3.one * baseScale;
			boidData[i].position = Quaternion.AngleAxis((0f - Time.deltaTime) * boidData[i].speed, selfTransform.up) * (boidData[i].position - selfTransform.position) + selfTransform.position;
			boidData[i].direction = boidData[i].position - boidData[i].lastFramePosition;
			boidData[i].direction = boidData[i].direction.normalized;
			float num = Mathf.Sin(Time.time * baseSinFrequency + boidData[i].sinOffset);
			boidData[i].position += selfTransform.up * num * 0.01f * boidData[i].amplitude * baseSinAmplitude;
			boidData[i].direction += selfTransform.up * num * 0.2f * boidData[i].amplitude * baseSinAmplitude;
			boidData[i].direction = boidData[i].direction.normalized;
			for (int j = 0; j < matriceGroup.Length; j++)
			{
				matriceGroup[j].matrice[i] = Matrix4x4.TRS(selfTransform.up * height * 2f * j + boidData[i].position, Quaternion.LookRotation(boidData[i].direction, selfTransform.up), boidData[i].scale);
			}
			boidData[i].lastFramePosition = boidData[i].position;
		}
		for (int k = 0; k < matriceGroup.Length; k++)
		{
			Graphics.DrawMeshInstanced(fishMesh, 0, fishMat, matriceGroup[k].matrice);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Vector3 scale = new Vector3(insideRadius, height, insideRadius);
		Vector3 scale2 = new Vector3(outRadius, height, outRadius);
		for (int i = 0; i < cylinderNumber; i++)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireMesh(Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"), 0, transform.position + transform.up * height * 2f * i, transform.rotation, scale);
			Gizmos.color = Color.red;
			Gizmos.DrawWireMesh(Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"), 0, transform.position + transform.up * height * 2f * i, transform.rotation, scale2);
		}
	}
}
