using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class ThunderHub : MonoBehaviour
{
	[Header("Reference")]
	public List<Mesh> cloudMesh;

	public List<Mesh> boltMesh;

	public List<ThunderItem> thunders;

	[Header("Spawn")]
	public float spawnHeight = 500f;

	public float spawnRadius = 500f;

	[Range(0f, 8f)]
	public int spawnRows = 3;

	[Range(0f, 8f)]
	public int spawnRayCount = 5;

	public bool spawnOffset;

	public Vector2 spawnScale = new Vector2(100f, 320f);

	[Header("Anim")]
	[Space(8f)]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve animCurve = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 0f),
			new Keyframe(1f, 1f)
		}
	};

	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve powerCurve = new AnimationCurve
	{
		keys = new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}
	};

	public Vector2 duration = new Vector2(1.5f, 2f);

	public Vector2 waitTime = new Vector2(2f, 10f);

	[Space(8f)]
	[SerializeField]
	[Min(0f)]
	public float lightIntensity = 1f;

	[SerializeField]
	[Curve(0f, 0f, 1f, 1f)]
	public AnimationCurve lightCurve = new AnimationCurve
	{
		keys = new Keyframe[4]
		{
			new Keyframe(0f, 0f),
			new Keyframe(0.3f, 1f),
			new Keyframe(0.3f, 1f),
			new Keyframe(1f, 0f)
		}
	};

	[SerializeField]
	[GradientUsage(true)]
	public Gradient coreColor = new Gradient
	{
		colorKeys = new GradientColorKey[3]
		{
			new GradientColorKey(new Color32(byte.MaxValue, 214, 127, 0), 0f),
			new GradientColorKey(new Color32(byte.MaxValue, 242, 127, 0), 0.5f),
			new GradientColorKey(new Color32(byte.MaxValue, 214, 127, 0), 1f)
		}
	};

	[SerializeField]
	[GradientUsage(true)]
	public Gradient glowColor = new Gradient
	{
		colorKeys = new GradientColorKey[2]
		{
			new GradientColorKey(new Color32(64, 92, 128, 0), 0f),
			new GradientColorKey(new Color32(64, 92, 128, 0), 1f)
		}
	};

	[Header("Params")]
	[Range(0f, 1f)]
	public float probability;

	public bool useLight;

	[Space(8f)]
	public bool debug;

	[SerializeField]
	[HideInInspector]
	private List<Vector3> spawnPoints;

	private float nextWaitTime;

	private float thunderWait;

	private int thunderLastIndex;

	private Transform camTrans;

	private float lightRange;

	private float lastRadius;

	private int lastRows;

	private float lastRayCount;

	public void Binding(Texture2D cloudTex, Texture2D boltTex)
	{
		CollectThunderItems();
		if (thunders != null && thunders.Count > 0)
		{
			ThunderItem thunderItem = thunders.get_Item(0);
			thunderItem.cloudRender.sharedMaterial.SetTexture("_Alpha", cloudTex);
			thunderItem.boltRender.sharedMaterial.SetTexture("_Alpha", boltTex);
		}
	}

	private void Start()
	{
		nextWaitTime = Random.Range(waitTime.x, waitTime.y);
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		using (new WeatherProfilerScope("Weather - Thunder Hub"))
		{
			UpdateLightEffect(probability);
		}
	}

	private void UpdateLightEffect(float probability)
	{
		UpdatePoints();
		if (camTrans == null)
		{
			if (Camera.main == null)
			{
				return;
			}
			camTrans = Camera.main.transform;
			lightRange = Camera.main.farClipPlane * 2f;
		}
		if (probability <= 0f)
		{
			return;
		}
		this.probability = probability;
		int count = thunders.Count;
		if (thunderWait < nextWaitTime)
		{
			thunderWait += TimeDefine.DeltaTime;
			return;
		}
		thunderWait = 0f;
		nextWaitTime = Random.Range(waitTime.x, waitTime.y);
		if (!(Random.Range(0f, 0.99f) > probability))
		{
			int index = (thunderLastIndex = (thunderLastIndex + 1) % count);
			ShowThunder(thunders.get_Item(index));
		}
	}

	private void UpdatePoints()
	{
		if (spawnPoints == null || lastRadius != spawnRadius || lastRows != spawnRows || lastRayCount != (float)spawnRayCount)
		{
			lastRadius = spawnRadius;
			lastRows = spawnRows;
			lastRayCount = spawnRayCount;
			spawnPoints = GetPointsInCircle(spawnRows, spawnRayCount, spawnRadius, spawnOffset);
		}
	}

	private void ShowThunder(ThunderItem thunder)
	{
		float num = Random.Range(0f, 1f);
		int num2 = Random.Range(0, Mathf.Max(boltMesh.Count, cloudMesh.Count));
		thunder.animCurve = animCurve;
		thunder.lightCurve = lightCurve;
		thunder.camTrans = camTrans;
		thunder.lightIntensity = lightIntensity;
		thunder.duration = Random.Range(duration.x, duration.y);
		thunder.coreColor = coreColor.Evaluate(num);
		thunder.glowColor = glowColor.Evaluate(num);
		thunder.lightRange = lightRange;
		thunder.powerCurve = powerCurve;
		thunder.useLight = useLight;
		thunder.boltFilter.sharedMesh = boltMesh.get_Item(num2 % boltMesh.Count);
		thunder.cloudFilter.sharedMesh = cloudMesh.get_Item(num2 % cloudMesh.Count);
		Vector3 localScale = Vector3.one * Random.Range(spawnScale.x, spawnScale.y) * spawnHeight;
		thunder.transform.localScale = localScale;
		thunder.transform.localPosition = GetThunderPoint(num);
		thunder.gameObject.SetActive(value: true);
	}

	public Vector3 GetThunderPoint(float f)
	{
		if (spawnPoints == null || spawnPoints.Count < 1)
		{
			return new Vector3(0f, spawnHeight, 0f);
		}
		int index = (int)(Mathf.Clamp01(f) * (float)(spawnPoints.Count - 1));
		Vector3 vector = spawnPoints.get_Item(index);
		return new Vector3(vector.x, spawnHeight, vector.y);
	}

	public static List<Vector3> GetPointsInCircle(int rows, int rayCount, float radius, bool offset)
	{
		List<Vector3> list = new List<Vector3>(128);
		Vector3 zero = Vector3.zero;
		list.Add(zero);
		for (int i = 0; i < rows; i++)
		{
			float num = (float)(i + 1) / (float)rows;
			for (int j = 0; j < rayCount * (i + 1); j++)
			{
				float num2 = 360f / (float)(rayCount * (i + 1)) * (float)j;
				if (offset && i % 2 == 0)
				{
					num2 += 360f / (float)(rayCount * (i + 1)) / 2f;
				}
				float x = num * Mathf.Cos(MathF.PI / 180f * num2);
				float z = num * Mathf.Sin(MathF.PI / 180f * num2);
				list.Add(new Vector3(x, 0f, z) * radius);
			}
		}
		return list;
	}

	[ContextMenu("CollectThunderItems")]
	private void CollectThunderItems()
	{
		ThunderItem[] componentsInChildren = gameObject.GetComponentsInChildren<ThunderItem>(includeInactive: true);
		thunders = new List<ThunderItem>(componentsInChildren);
		UpdatePoints();
	}
}
