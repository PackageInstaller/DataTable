using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class SplineObjectsDrawer : MonoManualUpdate
{
	[Header("Base Setting")]
	public int count = 100;

	public Vector3 boundCenter = Vector3.zero;

	public Vector3 boundSize = Vector3.one * 20f;

	public bool updateBound;

	public Texture2D curveTex;

	public bool smallRange = true;

	public Mesh mesh;

	public Material material;

	[Range(0f, 1000f)]
	public int seed = 1;

	[Header("Realtime Points")]
	public bool useRealtimePoints;

	[Range(1f, 256f)]
	public int divCount = 30;

	public bool close;

	public List<Vector3> realtimePoints = new List<Vector3>();

	public List<float> realtimePointsShow = new List<float>();

	[Header("Overall Setting")]
	[Range(0f, 1f)]
	public float lengthRange = 0.5f;

	public ShadowCastingMode castShadow;

	public bool useSplineRotation;

	public bool useSplineScale;

	[Header("Individual Setting")]
	public float randomOffset = 1f;

	public Vector2 randomLifeTime = new Vector2(1f, 1f);

	public Vector2 randomSpeedRange = Vector2.one;

	public Vector3 randomRotation = Vector3.zero;

	public Vector2 randomRotationSpeed = Vector2.zero;

	public Vector2 randomSizeRange = Vector2.one;

	private Texture2D realtimeCurveTex;

	private List<Vector3> bakedPoints = new List<Vector3>();

	private const int realtimePointsCountMax = 20;

	private int realtimePointsCount = 20;

	private float maxWidth = 4096f;

	private int width = 1024;

	private int height = 4;

	private Matrix4x4 modelToWorldMatrix;

	private Matrix4x4 rotateMatrix;

	private Bounds bounds;

	private Bounds maxBounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(16384f, 16384f, 16384f));

	[HideInInspector]
	public MaterialPropertyBlock prop;

	private int _ModelToWorldMatrix = Shader.PropertyToID("_ModelToWorldMatrix");

	private int _WorldToModelMatrix = Shader.PropertyToID("_WorldToModelMatrix");

	private int _RotationMatrix = Shader.PropertyToID("_RotationMatrix");

	private int _SplineTex = Shader.PropertyToID("_SplineTex");

	private int _RandomOffset = Shader.PropertyToID("_RandomOffset");

	private int _RandomLifeTime = Shader.PropertyToID("_RandomLifeTime");

	private int _RandomSpeed = Shader.PropertyToID("_RandomSpeed");

	private int _RandomRotation = Shader.PropertyToID("_RandomRotation");

	private int _RandomRotationSpeed = Shader.PropertyToID("_RandomRotationSpeed");

	private int _RandomSize = Shader.PropertyToID("_RandomSize");

	private int _LengthRange = Shader.PropertyToID("_LengthRange");

	private int _Seed = Shader.PropertyToID("_Seed");

	private int _SmallRange = Shader.PropertyToID("_SmallRange");

	private int _RealtimePointCount = Shader.PropertyToID("_RealtimePointCount");

	private int _RealtimePointShow = Shader.PropertyToID("_RealtimePointShow");

	private const string _USE_SPLINE_ROTATION = "_USE_SPLINE_ROTATION";

	private const string _USE_SPLINE_SCALE = "_USE_SPLINE_SCALE";

	public override string ClassName => "SplineObjectsDrawer";

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => true;

	private bool CheckCurveTex()
	{
		if (curveTex == null)
		{
			return !useRealtimePoints;
		}
		return false;
	}

	protected override void OnEnable()
	{
		EnsureNativeFallbackDriver();
		if (!(mesh == null) && !(material == null) && !CheckCurveTex())
		{
			Init();
			RegisterToEveryFrameHost();
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<SplineObjectsDrawer, SplineObjectsDrawerFallbackDriver>(this);
	}

	internal void MonoUpdate()
	{
		if ((!Application.isPlaying || !Macro._OPEN_MANUALUPDATE) && !(mesh == null) && !(material == null) && !CheckCurveTex())
		{
			SetMaterialProperty();
			Graphics.DrawMeshInstancedProcedural(mesh, 0, material, maxBounds, count, prop, castShadow, receiveShadows: false, gameObject.layer);
		}
	}

	private void OnUpdate(float dt)
	{
		if (Macro._OPEN_MANUALUPDATE && !(mesh == null) && !(material == null) && !CheckCurveTex())
		{
			SetMaterialProperty();
			Graphics.DrawMeshInstancedProcedural(mesh, 0, material, maxBounds, count, prop, castShadow, receiveShadows: false, gameObject.layer);
		}
	}

	public override void ManualUpdate()
	{
		OnUpdate(Time.deltaTime);
	}

	protected override bool CheckDirty()
	{
		if (mesh != null && material != null)
		{
			return !CheckCurveTex();
		}
		return false;
	}

	private void Init()
	{
		if (!(mesh == null) && !(material == null) && !CheckCurveTex())
		{
			bounds = new Bounds(boundCenter, boundSize);
			prop = new MaterialPropertyBlock();
			realtimePointsShow.Clear();
			for (int i = 0; i < 20; i++)
			{
				realtimePointsShow.Add(1f);
			}
			SetMaterialProperty();
		}
	}

	private void CalculateBoundsInfo()
	{
		if ((bool)curveTex)
		{
			int num = curveTex.width;
			float num2 = (smallRange ? 256f : 4096f);
			Bounds bounds = default;
			for (int i = 0; i < num; i++)
			{
				Color pixel = curveTex.GetPixel(i, 0);
				Vector3 position = new Vector3(pixel.r, pixel.g, pixel.b) * 2f * num2 - Vector3.one * num2;
				position = transform.TransformPoint(position);
				if (i == 0)
				{
					bounds = new Bounds(position, Vector3.zero);
				}
				bounds.Encapsulate(position);
			}
			bounds.size += Vector3.one * (randomOffset + randomSizeRange.y) * 2f;
			this.bounds = bounds;
		}
		else
		{
			this.bounds = new Bounds(transform.position, Vector3.one * 20f);
		}
		boundCenter = this.bounds.center;
		boundSize = this.bounds.size;
	}

	private void SetMaterialProperty()
	{
		modelToWorldMatrix = transform.localToWorldMatrix;
		rotateMatrix = Matrix4x4.Rotate(transform.rotation).inverse;
		prop.SetMatrix(_ModelToWorldMatrix, modelToWorldMatrix);
		prop.SetMatrix(_WorldToModelMatrix, modelToWorldMatrix.inverse);
		prop.SetMatrix(_RotationMatrix, rotateMatrix);
		prop.SetFloat(_RandomOffset, randomOffset);
		prop.SetVector(_RandomLifeTime, randomLifeTime);
		prop.SetVector(_RandomSpeed, randomSpeedRange);
		prop.SetVector(_RandomRotation, randomRotation);
		prop.SetVector(_RandomRotationSpeed, randomRotationSpeed);
		prop.SetVector(_RandomSize, randomSizeRange);
		prop.SetFloat(_LengthRange, lengthRange);
		prop.SetInt(_Seed, seed);
		if (useRealtimePoints)
		{
			prop.SetTexture(_SplineTex, realtimeCurveTex);
		}
		else
		{
			prop.SetTexture(_SplineTex, curveTex);
		}
		prop.SetInt(_RealtimePointCount, realtimePointsCount);
		prop.SetFloatArray(_RealtimePointShow, realtimePointsShow);
		prop.SetInt(_SmallRange, smallRange ? 1 : 0);
		if (useSplineRotation)
		{
			material.EnableKeyword("_USE_SPLINE_ROTATION");
		}
		else
		{
			material.DisableKeyword("_USE_SPLINE_ROTATION");
		}
		if (useSplineScale)
		{
			material.EnableKeyword("_USE_SPLINE_SCALE");
		}
		else
		{
			material.DisableKeyword("_USE_SPLINE_SCALE");
		}
	}

	public void UpdateRealtimePoints(List<Vector3> pos, bool clo)
	{
		realtimePoints.Clear();
		for (int i = 0; i < pos.Count; i++)
		{
			realtimePoints.Add(pos.get_Item(i) - pos.get_Item(0));
		}
		transform.position = ((pos.Count > 0) ? pos.get_Item(0) : transform.position);
		close = clo;
		SplineObjectsDrawerUtility.Bake(realtimePoints, ref bakedPoints, divCount, close);
		if (realtimeCurveTex == null)
		{
			realtimeCurveTex = AssetManager.Instance.NewTexture2D("UpdateRealtimePoints", width, height, TextureFormat.RGBAFloat, mipChain: false, linear: true);
			realtimeCurveTex.filterMode = FilterMode.Bilinear;
			realtimeCurveTex.wrapMode = TextureWrapMode.Repeat;
		}
		for (int j = 0; j < width; j++)
		{
			float num = (float)j / (float)width;
			Vector3 position = GetPosition(num, wordSpace: false);
			position = SplineObjectsDrawerUtility.EncodeVec3(position, maxWidth);
			realtimeCurveTex.SetPixel(j, 0, new Color(position.x, position.y, position.z, num));
		}
		realtimeCurveTex.Apply();
		useRealtimePoints = true;
	}

	public void UpdateRealtimePointsShow(List<bool> show)
	{
		if (show != null || show.Count >= 1)
		{
			realtimePointsShow.Clear();
			realtimePointsCount = Mathf.Min(show.Count, Mathf.Min(realtimePoints.Count, 20));
			for (int i = 0; i < realtimePointsCount; i++)
			{
				realtimePointsShow.Add(show.get_Item(i) ? 1 : 0);
			}
		}
	}

	public Vector3 GetPosition(float t, bool wordSpace = true)
	{
		Vector3 vector = GetBakePoint(t);
		if (wordSpace)
		{
			vector = transform.TransformPoint(vector);
		}
		return vector;
	}

	public Vector3 GetBakePoint(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		Vector3 a = bakedPoints.get_Item(left);
		Vector3 b = bakedPoints.get_Item(right);
		return Vector3.Lerp(a, b, bakeIndex);
	}

	public float GetBakeIndex(float t, out int left, out int right)
	{
		t = SafeClamp(t);
		int num = bakedPoints.Count;
		float num2 = t * (float)(num - 1);
		int num3 = Mathf.FloorToInt(num2);
		int num4 = Mathf.Clamp(num3 + 1, 0, num - 1);
		float result = num2 - (float)num3;
		left = num3;
		right = num4;
		return result;
	}

	private float SafeClamp(float t)
	{
		if (close)
		{
			if (t < 0f)
			{
				t = (t % 1f + 1f) % 1f;
			}
			else if (t > 1f)
			{
				t %= 1f;
			}
		}
		else
		{
			t = Mathf.Clamp01(t);
		}
		return t;
	}

	private void OnDrawGizmos()
	{
		if (useRealtimePoints)
		{
			for (int i = 0; i < bakedPoints.Count - 1; i++)
			{
				Gizmos.DrawLine(bakedPoints.get_Item(i) + transform.position, bakedPoints.get_Item(i + 1) + transform.position);
			}
			for (int j = 0; j < realtimePoints.Count; j++)
			{
				Gizmos.DrawSphere(realtimePoints.get_Item(j) + transform.position, 0.2f);
			}
		}
	}

	protected override void OnDisable()
	{
		AssetManager.Instance.DestroyNewAsset(realtimeCurveTex);
		UnregisterFromEveryFrameHost();
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(realtimeCurveTex);
	}
}
