using System;
using Azur.Gameplay.Core.Asset;
using Lens.RenderPipeline.Splines;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;

public class FishTool : MonoBehaviour
{
	public enum RenderType
	{
		Spline,
		Sphere,
		Cylinder,
		Spiral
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

	[Header("渲染")]
	[SerializeField]
	public Mesh fishMesh;

	[SerializeField]
	public Material fishMat;

	public bool showGizmos = true;

	[Range(0f, 3f)]
	[Tooltip("0:不动 1:游动")]
	public int animIndex;

	[Header("数量")]
	[Range(1f, 1023f)]
	public int fishCount = 100;

	private int maxCount = 1023;

	[Header("基础参数")]
	[Range(0f, 50f)]
	public float baseSpeed = 8f;

	[Range(0.01f, 2f)]
	public float baseScale = 0.3f;

	[Range(0.1f, 5f)]
	public float baseSinFrequency = 1f;

	[Range(0.1f, 5f)]
	public float baseSinAmplitude = 1f;

	[Header("单体参数")]
	[Range(0f, 1f)]
	public float baseSinOffsetRange = 1f;

	[Range(0f, 1f)]
	public float scaleDifference = 0.5f;

	[Range(0f, 1f)]
	public float speedDifference = 0.3f;

	[Range(0f, 1f)]
	public float amplitudeDifference = 0.5f;

	[HideInInspector]
	public float insideRadius = 5f;

	[HideInInspector]
	public float outsideRadius = 20f;

	[HideInInspector]
	public float height = 20f;

	[HideInInspector]
	public AnimationCurve countCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[HideInInspector]
	public AnimationCurve radiusCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

	[HideInInspector]
	public float spiralRevolutions = 1f;

	[HideInInspector]
	public Vector2 spiralRange = new Vector2(8f, 4f);

	[HideInInspector]
	public RenderType renderType = RenderType.Cylinder;

	[HideInInspector]
	public bool refreshBoid;

	[HideInInspector]
	public SplinePath path;

	private NativeArray<Matrix4x4> matrice;

	private NativeArray<BoidData> boidDatas;

	private bool inited;

	private Transform selfTransform;

	private ComputeBuffer matricesBuffer;

	private Material mat;

	private void Start()
	{
		InitializeBoidData();
		inited = true;
	}

	private void InitializeBoidData()
	{
		matricesBuffer = new ComputeBuffer(maxCount, 64);
		GC.SuppressFinalize(matricesBuffer);
		matrice = NativeTagFactory.CreateArray<Matrix4x4>(maxCount, Allocator.Persistent, "FishTool", NativeArrayOptions.UninitializedMemory);
		boidDatas = NativeTagFactory.CreateArray<BoidData>(maxCount, Allocator.Persistent, "FishTool", NativeArrayOptions.UninitializedMemory);
		mat = AssetManager.Instance.Instantiate("FishTool", fishMat);
		mat.SetInt("_VAT_Anim_Index", animIndex);
		mat.SetFloat("_VAT_Anim_Matrix_Draw", 1f);
		selfTransform = transform;
		if (insideRadius >= outsideRadius)
		{
			outsideRadius = insideRadius + 0.1f;
		}
		switch (renderType)
		{
		case RenderType.Spline:
			InitFishSpline();
			break;
		case RenderType.Sphere:
			InitFishSphere();
			break;
		case RenderType.Spiral:
			InitFishSpiral();
			break;
		case RenderType.Cylinder:
			InitFishCylinder();
			break;
		}
	}

	private void OnValidate()
	{
		if (insideRadius >= outsideRadius)
		{
			outsideRadius = insideRadius + 0.1f;
		}
	}

	private void InitFishCylinder()
	{
		for (int i = 0; i < maxCount; i++)
		{
			float num = UnityEngine.Random.Range(0f, height);
			float time = num / height;
			float num2 = Mathf.Clamp01(countCurve.Evaluate(time));
			int num3 = 10;
			int num4 = 0;
			while (num2 <= UnityEngine.Random.value && num4 < num3)
			{
				num = UnityEngine.Random.Range(0f, height);
				time = num / height;
				num2 = Mathf.Clamp01(countCurve.Evaluate(time));
				num4++;
			}
			float f = UnityEngine.Random.Range(0f, 360f) * (MathF.PI / 180f);
			float y = num;
			float num5 = UnityEngine.Random.Range(insideRadius, Mathf.Lerp(insideRadius, outsideRadius, radiusCurve.Evaluate(time)));
			float x = num5 * Mathf.Cos(f);
			float z = num5 * Mathf.Sin(f);
			Vector3 position = new Vector3(x, y, z);
			BoidData value = boidDatas.get_Item(i);
			value.position = position;
			value.scale = Vector3.one * UnityEngine.Random.Range(1f - scaleDifference, 1f + scaleDifference);
			value.speed = UnityEngine.Random.Range(1f - speedDifference, 1f + speedDifference);
			value.direction = Vector3.forward;
			value.sinOffset = UnityEngine.Random.Range(0f, 6.283185f * baseSinOffsetRange);
			value.amplitude = UnityEngine.Random.Range(1f - amplitudeDifference, 1f + amplitudeDifference);
			boidDatas.set_Item(i, value);
		}
	}

	private void UpdateFishCylinder()
	{
		Bounds bounds = new Bounds(selfTransform.position, new Vector3(100f, 200f, 100f));
		for (int i = 0; i < fishCount; i++)
		{
			BoidData value = boidDatas.get_Item(i);
			float num = value.speed * baseSpeed;
			Vector3 s = value.scale * baseScale;
			value.position = Quaternion.AngleAxis((0f - Time.deltaTime) * num, selfTransform.up) * value.position;
			value.direction = value.position - value.lastFramePosition;
			value.direction = value.direction.normalized;
			float num2 = Mathf.Sin(Time.time * baseSinFrequency + value.sinOffset);
			value.position += selfTransform.up * num2 * 0.01f * value.amplitude * baseSinAmplitude;
			value.direction += selfTransform.up * num2 * 0.2f * value.amplitude * baseSinAmplitude;
			value.direction = value.direction.normalized;
			value.lastFramePosition = value.position;
			Matrix4x4 value2 = Matrix4x4.TRS(selfTransform.position + value.position, Quaternion.LookRotation(value.direction, selfTransform.up), s);
			boidDatas.set_Item(i, value);
			matrice.set_Item(i, value2);
		}
		matricesBuffer.SetData(matrice);
		mat.SetBuffer("_VAT_MatricesBuffer", matricesBuffer);
		Graphics.DrawMeshInstancedProcedural(fishMesh, 0, mat, bounds, fishCount);
	}

	private void InitFishSpiral()
	{
		for (int i = 0; i < fishCount; i++)
		{
			float num = UnityEngine.Random.Range(0f, height);
			_ = num / height;
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			float x = UnityEngine.Random.Range(0f - spiralRange.x, spiralRange.x) * insideUnitCircle.x;
			float z = UnityEngine.Random.Range(0f - spiralRange.y, spiralRange.y) * insideUnitCircle.y;
			Vector3 position = new Vector3(x, num, z);
			BoidData value = boidDatas.get_Item(i);
			value.position = position;
			value.scale = Vector3.one * UnityEngine.Random.Range(1f - scaleDifference, 1f + scaleDifference);
			value.speed = UnityEngine.Random.Range(1f - speedDifference, 1f + speedDifference);
			value.direction = Vector3.forward;
			value.sinOffset = UnityEngine.Random.Range(0f, 6.283185f * baseSinOffsetRange);
			value.amplitude = UnityEngine.Random.Range(1f - amplitudeDifference, 1f + amplitudeDifference);
			boidDatas.set_Item(i, value);
		}
	}

	private void UpdateFishSpiral()
	{
		Bounds bounds = new Bounds(selfTransform.position, new Vector3(100f, 200f, 100f));
		for (int i = 0; i < fishCount; i++)
		{
			BoidData value = boidDatas.get_Item(i);
			float num = value.speed * baseSpeed;
			Vector3 s = Vector3.one * baseScale;
			float num2 = Mathf.Lerp(insideRadius, outsideRadius, radiusCurve.Evaluate(value.position.y / height)) / (outsideRadius - insideRadius);
			float num3 = (num * num / num2 * Time.deltaTime * Time.deltaTime + value.position.y) % height;
			float num4 = num3 / height;
			float num5 = Mathf.Clamp01(countCurve.Evaluate(num4));
			float f = Mathf.Lerp(0f, MathF.PI * 2f * spiralRevolutions, num4);
			float num6 = Mathf.Lerp(insideRadius, outsideRadius, radiusCurve.Evaluate(num4)) + value.position.x * num5;
			float x = num6 * Mathf.Cos(f);
			float z = num6 * Mathf.Sin(f);
			Vector3 vector = new Vector3(x, num3, z);
			value.position.y = num3;
			value.direction = vector - value.lastFramePosition;
			value.direction = value.direction.normalized;
			value.lastFramePosition = vector;
			Vector3 normalized = Vector3.Cross(Vector3.Cross(value.direction, selfTransform.up), value.direction).normalized;
			float num7 = Mathf.Sin(Time.time * baseSinFrequency + value.sinOffset);
			vector += normalized * num7 * 1f * value.amplitude * baseSinAmplitude;
			vector += normalized * value.position.z * num5;
			Matrix4x4 value2 = Matrix4x4.TRS(selfTransform.position + vector, Quaternion.LookRotation(value.direction, selfTransform.up), s);
			boidDatas.set_Item(i, value);
			matrice.set_Item(i, value2);
		}
		matricesBuffer.SetData(matrice);
		mat.SetBuffer("_VAT_MatricesBuffer", matricesBuffer);
		Graphics.DrawMeshInstancedProcedural(fishMesh, 0, mat, bounds, fishCount);
	}

	private void InitFishSphere()
	{
		for (int i = 0; i < fishCount; i++)
		{
			new Vector3(0f, 0f, 0f);
			float num = UnityEngine.Random.Range(0f, outsideRadius);
			Vector3 position = UnityEngine.Random.onUnitSphere * num;
			BoidData value = boidDatas.get_Item(i);
			value.position = position;
			value.scale = Vector3.one * UnityEngine.Random.Range(1f - scaleDifference, 1f + scaleDifference);
			value.speed = UnityEngine.Random.Range(1f - speedDifference, 1f + speedDifference);
			value.direction = UnityEngine.Random.onUnitSphere;
			value.sinOffset = UnityEngine.Random.Range(0f, 6.283185f * baseSinOffsetRange);
			value.amplitude = UnityEngine.Random.Range(1f - amplitudeDifference, 1f + amplitudeDifference);
			boidDatas.set_Item(i, value);
		}
	}

	private void UpdateFishSphere()
	{
		Bounds bounds = new Bounds(selfTransform.position, new Vector3(100f, 200f, 100f));
		for (int i = 0; i < fishCount; i++)
		{
			BoidData value = boidDatas.get_Item(i);
			float num = value.speed * baseSpeed;
			Vector3 s = value.scale * baseScale;
			Vector3 position = value.position;
			Vector3 vector = value.direction;
			Vector3 normalized = position.normalized;
			if (Vector3.Magnitude(value.position) >= outsideRadius)
			{
				vector = Vector3.Reflect(vector, normalized).normalized;
			}
			Vector3 normalized2 = Vector3.Cross(normalized, vector).normalized;
			Vector3 vector2 = Vector3.Lerp(Vector3.Cross(normalized2, normalized), vector, 0.6f);
			value.position = vector2 * num * Time.deltaTime + value.position;
			value.direction = vector2.normalized;
			float num2 = Mathf.Sin(Time.time * baseSinFrequency + value.sinOffset);
			value.position += normalized2 * num2 * 0.01f * value.amplitude * baseSinAmplitude;
			value.lastFramePosition = value.position;
			Matrix4x4 value2 = Matrix4x4.TRS(selfTransform.position + value.position, Quaternion.LookRotation(value.direction, selfTransform.up), s);
			boidDatas.set_Item(i, value);
			matrice.set_Item(i, value2);
		}
		matricesBuffer.SetData(matrice);
		mat.SetBuffer("_VAT_MatricesBuffer", matricesBuffer);
		Graphics.DrawMeshInstancedProcedural(fishMesh, 0, mat, bounds, fishCount);
	}

	private void InitFishSpline()
	{
		for (int i = 0; i < fishCount; i++)
		{
			float y = UnityEngine.Random.Range(0f, 1f);
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			float x = UnityEngine.Random.Range(0f - spiralRange.x, spiralRange.x) * insideUnitCircle.x;
			float z = UnityEngine.Random.Range(0f - spiralRange.y, spiralRange.y) * insideUnitCircle.y;
			Vector3 position = new Vector3(x, y, z);
			BoidData value = boidDatas.get_Item(i);
			value.position = position;
			value.scale = Vector3.one * UnityEngine.Random.Range(1f - scaleDifference, 1f + scaleDifference);
			value.speed = UnityEngine.Random.Range(1f - speedDifference, 1f + speedDifference);
			value.direction = Vector3.forward;
			value.sinOffset = UnityEngine.Random.Range(0f, 6.283185f * baseSinOffsetRange);
			value.amplitude = UnityEngine.Random.Range(1f - amplitudeDifference, 1f + amplitudeDifference);
			boidDatas.set_Item(i, value);
		}
	}

	private void UpdateFishSpline()
	{
		Bounds bounds = new Bounds(selfTransform.position, new Vector3(100f, 200f, 100f));
		for (int i = 0; i < fishCount; i++)
		{
			BoidData value = boidDatas.get_Item(i);
			float num = value.speed * baseSpeed;
			Vector3 s = Vector3.one * baseScale;
			float num2 = (num * 0.0001f + value.position.y) % 1f;
			float num3 = Mathf.Clamp01(countCurve.Evaluate(num2));
			Mathf.Lerp(0f, MathF.PI * 2f * spiralRevolutions, num2);
			Vector3 position = path.GetPosition(num2);
			value.position.y = num2;
			value.direction = Vector3.Lerp(value.direction, position - value.lastFramePosition, 0.5f);
			float num4 = Mathf.Sin(Time.time * baseSinFrequency + value.sinOffset);
			value.direction = value.direction.normalized;
			value.lastFramePosition = position;
			Vector3 vector = Vector3.Cross(value.direction, selfTransform.up);
			Vector3 normalized = Vector3.Cross(vector, value.direction).normalized;
			position += normalized * value.position.z * num3 + vector * value.position.x * num3;
			Vector3 forward = value.direction + normalized * num4 * 0.02f * value.amplitude * baseSinAmplitude;
			position += normalized * num4 * 1f * value.amplitude * baseSinAmplitude;
			Matrix4x4 value2 = Matrix4x4.TRS(position, Quaternion.LookRotation(forward, selfTransform.up), s);
			boidDatas.set_Item(i, value);
			matrice.set_Item(i, value2);
		}
		matricesBuffer.SetData(matrice);
		mat.SetBuffer("_VAT_MatricesBuffer", matricesBuffer);
		Graphics.DrawMeshInstancedProcedural(fishMesh, 0, mat, bounds, fishCount);
	}

	private void OnDestroy()
	{
		if (inited)
		{
			ReleaseInternalMemory();
		}
	}

	private void ReleaseInternalMemory()
	{
		AssetManager.Instance.DestroyInstantiatedObj(mat);
		matrice.Dispose();
		boidDatas.Dispose();
		matricesBuffer.Dispose();
	}

	private void Update()
	{
		if ((bool)fishMesh && (bool)fishMat)
		{
			if (refreshBoid)
			{
				InitializeBoidData();
				refreshBoid = false;
			}
			switch (renderType)
			{
			case RenderType.Spline:
				UpdateFishSpline();
				break;
			case RenderType.Sphere:
				UpdateFishSphere();
				break;
			case RenderType.Spiral:
				UpdateFishSpiral();
				break;
			case RenderType.Cylinder:
				UpdateFishCylinder();
				break;
			}
		}
	}
}
