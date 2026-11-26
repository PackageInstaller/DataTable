using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Tools.AraTrail;

[ExecuteInEditMode]
public class AraTrail : SubEffectBase
{
	public enum TrailAlignment
	{
		View,
		Velocity,
		Local
	}

	public enum TrailSpace
	{
		World,
		Self,
		Custom
	}

	public enum TrailSorting
	{
		OlderOnTop,
		NewerOnTop
	}

	public enum Timescale
	{
		Normal,
		Unscaled
	}

	public enum TextureMode
	{
		Stretch,
		Tile,
		WorldTile,
		DistributePerSegment,
		RepeatPerSegment
	}

	public struct CurveFrame(Vector3 position, Vector3 normal, Vector3 bitangent, Vector3 tangent)
	{
		public Vector3 position = position;

		public Vector3 normal = normal;

		public Vector3 bitangent = bitangent;

		public Vector3 tangent = tangent;

		public Vector3 Transport(Vector3 newTangent, Vector3 newPosition)
		{
			Vector3 vector = newPosition - position;
			float num = Vector3.Dot(vector, vector);
			Vector3 vector2 = normal - 2f / (num + 1E-05f) * Vector3.Dot(vector, normal) * vector;
			Vector3 vector3 = tangent - 2f / (num + 1E-05f) * Vector3.Dot(vector, tangent) * vector;
			Vector3 vector4 = newTangent - vector3;
			float num2 = Vector3.Dot(vector4, vector4);
			Vector3 rhs = vector2 - 2f / (num2 + 1E-05f) * Vector3.Dot(vector4, vector2) * vector4;
			Vector3 vector5 = Vector3.Cross(newTangent, rhs);
			normal = rhs;
			bitangent = vector5;
			tangent = newTangent;
			position = newPosition;
			return normal;
		}
	}

	public struct Point(Vector3 position, Vector3 velocity, Vector3 tangent, Vector3 normal, Color color, float thickness, float texcoord, float birthTime)
	{
		public Vector3 position = position;

		public Vector3 birthPos = position;

		public Vector3 velocity = velocity;

		public Vector3 tangent = tangent;

		public Vector3 normal = normal;

		public Color color = color;

		public float thickness = thickness;

		public float birthTime = birthTime;

		public float texcoord = texcoord;

		public bool discontinuous = false;

		public static float CatmullRom(float p0, float p1, float p2, float p3, float t)
		{
			float num = t * t;
			return 0.5f * (2f * p1 + (0f - p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * num + (0f - p0 + 3f * p1 - 3f * p2 + p3) * num * t);
		}

		public static Point operator +(Point p1, Point p2)
		{
			return new Point(p1.position + p2.position, p1.velocity + p2.velocity, p1.tangent + p2.tangent, p1.normal + p2.normal, p1.color + p2.color, p1.thickness + p2.thickness, p1.texcoord + p2.texcoord, p1.birthTime + p2.birthTime);
		}

		public static Point operator -(Point p1, Point p2)
		{
			return new Point(p1.position - p2.position, p1.velocity - p2.velocity, p1.tangent - p2.tangent, p1.normal - p2.normal, p1.color - p2.color, p1.thickness - p2.thickness, p1.texcoord - p2.texcoord, p1.birthTime - p2.birthTime);
		}

		public static Point operator *(Point p1, float factor)
		{
			return new Point(p1.position * factor, p1.velocity * factor, p1.tangent * factor, p1.normal * factor, p1.color * factor, p1.thickness * factor, p1.texcoord * factor, p1.birthTime * factor);
		}
	}

	public const float epsilon = 1E-05f;

	[Header("Overall")]
	[Tooltip("拖尾的横截面形状资源，如果不指定形状资源则使用简单带状拖尾。Trail cross-section asset, determines the shape of the emitted trail. If no asset is specified, the trail will be a simple strip.")]
	public TrailSection section;

	[Tooltip("生成模拟拖尾所使用的空间。Whether to use world or local space to generate and simulate the trail.")]
	public TrailSpace space = TrailSpace.Custom;

	[Tooltip("生成模拟拖尾所使用的自定义空间。Custom space to use when generating and simulating the trail")]
	public Transform customSpace;

	[Tooltip("是否使用常规时间尺度。Whether to use regular time.")]
	public Timescale timescale;

	[Tooltip("拖尾朝向：面向相机（view）/transform中的旋转（local）。How to align the trail geometry: facing the camera (view) of using the transform's rotation (local).")]
	public TrailAlignment alignment;

	[Tooltip("Determines the order in which trail points will be rendered.")]
	public TrailSorting sorting;

	[Tooltip("宽窄乘数，以米为单位。Thickness multiplier, in meters.")]
	public float thickness = 1f;

	[Tooltip("是否开启高质量转折角。Calculate accurate thickness at sharp corners.")]
	public bool highQualityCorners;

	[Range(0f, 12f)]
	public int cornerRoundness = 5;

	[Header("Length")]
	[Tooltip("随拖尾长度变化的宽窄曲线。How should the thickness of the curve evolve over its length. The horizontal axis is normalized length (in the [0,1] range) and the vertical axis is a thickness multiplier.")]
	public AnimationCurve thicknessOverLength = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Tooltip("随拖尾长度变化的颜色。How should vertex color evolve over the trail's length.")]
	public Gradient colorOverLength = new Gradient();

	[Tooltip("是否根据Color Over Length进行采样重映射。")]
	public bool useRemapGradientColor;

	[Tooltip("根据Color Over Length进行采样重映射的颜色结果，不可编辑。")]
	[SerializeField]
	private Gradient gradientColor = new Gradient();

	[Header("Time")]
	[Tooltip("随时间变化的宽窄曲线。How should the thickness of the curve evolve with its lifetime. The horizontal axis is normalized lifetime (in the [0,1] range) and the vertical axis is a thickness multiplier.")]
	public AnimationCurve thicknessOverTime = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Tooltip("随时间变化的颜色。How should vertex color evolve over the trail's lifetime.")]
	public Gradient colorOverTime = new Gradient();

	[Tooltip("是否使用额外的时间参数。默认不使用额外时间参数，直接使用lifetime控制随时间变化的参数。")]
	public bool useExtraTime;

	[Tooltip("额外的时间参数.用于控制随时间变化的相关参数。")]
	public float extraTime = 2f;

	[Header("Emission")]
	public bool emit = true;

	[Tooltip("Initial thickness of trail points when they are first spawned.")]
	public float initialThickness = 1f;

	[Tooltip("Initial color of trail points when they are first spawned.")]
	public Color initialColor = Color.white;

	[Tooltip("Initial velocity of trail points when they are first spawned.")]
	public Vector3 initialVelocity = Vector3.zero;

	[Tooltip("Minimum amount of time (in seconds) that must pass before spawning a new point.")]
	public float timeInterval = 0.025f;

	[Tooltip("Minimum distance (in meters) that must be left between consecutive points in the trail.")]
	public float minDistance = 0.05f;

	[Tooltip("Life Duration of the trail (in seconds).")]
	public float lifeTime = 2f;

	[Tooltip("是否开启时间曲线。")]
	public bool timeCurveOn;

	[Tooltip("How should the time of the curve evolve over its lifetime.")]
	public AnimationCurve timeCurve = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Header("Die")]
	[Tooltip("The trail's State")]
	public bool dieGradient;

	[Tooltip("Die Duration of the trail (in seconds).")]
	public float dieTime;

	[Tooltip("How should vertex color evolve over the trail's die lifetime.")]
	public Gradient dieColorOverTime = new Gradient();

	[Header("Physics")]
	[Tooltip("Toggles trail physics.")]
	public bool enablePhysics;

	[Tooltip("Amount of seconds pre-simulated before the trail appears. Useful when you want a trail to be already simulating when the game starts.")]
	public float warmup;

	[Tooltip("Gravity affecting the trail.")]
	public Vector3 gravity = Vector3.zero;

	[Tooltip("Amount of speed transferred from the transform to the trail. 0 means no velocity is transferred, 1 means 100% of the velocity is transferred.")]
	[Range(0f, 1f)]
	public float inertia;

	[Tooltip("Amount of temporal smoothing applied to the velocity transferred from the transform to the trail.")]
	[Range(0f, 1f)]
	public float velocitySmoothing = 0.75f;

	[Tooltip("Amount of damping applied to the trail's velocity. Larger values will slow down the trail more as time passes.")]
	[Range(0f, 1f)]
	public float damping = 0.75f;

	[Header("Rendering")]
	public Material[] materials = new Material[1];

	public ShadowCastingMode castShadows = ShadowCastingMode.On;

	public bool receiveShadows;

	public bool useLightProbes;

	[Range(-100f, 100f)]
	public int materialOrder;

	[Header("Texture")]
	[Tooltip("Quad mapping will send the shader an extra coordinate for each vertex, that can be used to correct UV distortion using tex2Dproj.")]
	public bool quadMapping;

	[Tooltip("How to apply the texture over the trail: stretch it all over its lenght, or tile it.")]
	public TextureMode textureMode;

	[Tooltip("Defines how many times are U coords repeated across the length of the trail.")]
	public float uvFactor = 1f;

	[Tooltip("Defines how many times are V coords repeated trough the width of the trail.")]
	public float uvWidthFactor = 1f;

	[Tooltip("When the texture mode is set to 'Tile', defines where to begin tiling from: 0 means the start of the trail, 1 means the end.")]
	[Range(0f, 1f)]
	public float tileAnchor = 1f;

	[Space(20f)]
	public float currentTime;

	[HideInInspector]
	public ElasticArray<Point> points = new ElasticArray<Point>(128);

	private ElasticArray<Point> renderablePoints = new ElasticArray<Point>(128);

	private List<int> discontinuities = new List<int>(3);

	private Mesh mesh_;

	private Vector3 velocity = Vector3.zero;

	private Vector3 prevPosition;

	private float accumTime;

	private float dispTime;

	private List<Vector3> vertices = new List<Vector3>(256);

	private List<Vector3> normals = new List<Vector3>(256);

	private List<Vector4> tangents = new List<Vector4>(256);

	private List<Vector4> uvs = new List<Vector4>(256);

	private List<Color> vertColors = new List<Color>(256);

	private List<int> tris = new List<int>(762);

	private Vector3 nextV = Vector3.zero;

	private Vector3 prevV = Vector3.zero;

	private Vector3 vertex = Vector3.zero;

	private Vector3 normal = Vector3.zero;

	private Vector3 bitangent = Vector3.zero;

	private Vector4 tangent = new Vector4(0f, 0f, 0f, 1f);

	private Vector4 texTangent = Vector4.zero;

	private Vector4 uv = Vector4.zero;

	private Color color;

	private float timeCounter;

	private bool timeStop;

	private float time = 2f;

	private float overTime = 2f;

	private float currentLifetime = 2f;

	private Gradient colorLifeTime = new Gradient();

	private GradientColorKey[] m_colorKeys = new GradientColorKey[8];

	private GradientAlphaKey[] m_alphaKeys = new GradientAlphaKey[8];

	private bool isDie;

	private Material[] m_materials = new Material[1];

	public Vector3 Velocity => velocity;

	private float DeltaTime
	{
		get
		{
			if (Application.isPlaying)
			{
				return TimeManager.localDeltaTime;
			}
			return Time.deltaTime;
		}
	}

	private float FixedDeltaTime
	{
		get
		{
			if (Application.isPlaying)
			{
				return TimeManager.fixedDeltaTime;
			}
			return Time.fixedDeltaTime;
		}
	}

	public Mesh mesh => mesh_;

	public Matrix4x4 worldToTrail
	{
		get
		{
			switch (space)
			{
			case TrailSpace.World:
				return Matrix4x4.identity;
			case TrailSpace.Self:
				return transform.worldToLocalMatrix;
			case TrailSpace.Custom:
				if (!(customSpace != null))
				{
					return Matrix4x4.identity;
				}
				return customSpace.worldToLocalMatrix;
			default:
				return Matrix4x4.identity;
			}
		}
	}

	public event Action onUpdatePoints;

	public void OnValidate()
	{
		time = Mathf.Max(time, 1E-05f);
		warmup = Mathf.Max(0f, warmup);
	}

	public void Awake()
	{
		Warmup();
		dispTime = 0f;
	}

	public void Start()
	{
		mesh_ = AssetManager.Instance.NewMesh("ara_trail_mesh");
		mesh_.MarkDynamic();
		UpdateInstancedMaterials();
		UpdateInstancedMaterialsQueue();
	}

	private new void OnEnable()
	{
		ResetCurrentTime();
		prevPosition = transform.position;
		velocity = Vector3.zero;
		dispTime = 0f;
		InitTrailProps();
	}

	private void OnDisable()
	{
		ResetCurrentTime();
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyNewAsset(mesh_);
		DestroyInstancedMaterials();
	}

	private void DestroyInstancedMaterials()
	{
		if (m_materials != null)
		{
			for (int num = m_materials.Length - 1; num >= 0; num--)
			{
				AssetManager.Instance.DestroyInstantiatedObj(m_materials[num]);
			}
		}
	}

	public void Clear()
	{
		points.Clear();
	}

	private void UpdateVelocity()
	{
		float deltaTime = DeltaTime;
		if (deltaTime > 0f)
		{
			velocity = Vector3.Lerp((transform.position - prevPosition) / deltaTime, velocity, velocitySmoothing);
		}
		prevPosition = transform.position;
	}

	private void LateUpdate()
	{
		UpdateTime();
		UpdateVelocity();
		EmissionStep(DeltaTime);
		SnapLastPointToTransform();
		UpdateTrailLifecycle();
		UpdatePointsLifecycle();
		UpdateTrailProps();
		UpdateTrailMesh(Camera.main);
		if (onUpdatePoints != null)
		{
			onUpdatePoints();
		}
	}

	private void UpdateTime()
	{
		if (!timeStop)
		{
			timeCounter += DeltaTime;
		}
	}

	public new void Pause()
	{
		timeStop = true;
	}

	public new void Resume()
	{
		timeStop = false;
	}

	public new void Play()
	{
		points.Clear();
		UseNormalGradient();
		accumTime = 0f;
		currentTime = 0f;
		timeStop = false;
	}

	protected override void UnBind()
	{
		UseDieGradient();
	}

	public float GetTime()
	{
		return lifeTime;
	}

	public void SetCustomSpaceTransform(Transform transCustomSpace)
	{
		customSpace = transCustomSpace;
	}

	private void UpdateTrailProps()
	{
		if (timeCurveOn)
		{
			float num = Mathf.Clamp01(currentTime / lifeTime);
			time = timeCurve.Evaluate(num);
		}
		else
		{
			time = currentLifetime;
		}
	}

	private void InitTrailProps()
	{
		UseNormalGradient();
	}

	public void UseNormalGradient()
	{
		isDie = false;
		currentLifetime = Mathf.Max(1E-05f, lifeTime);
		colorLifeTime = colorOverTime;
	}

	public void RefreshLifetime(float dieT, float lifeT)
	{
		if (isDie)
		{
			dieTime = dieT;
			overTime = (currentLifetime = Mathf.Max(1E-05f, dieTime));
		}
		else
		{
			lifeTime = lifeT;
			currentLifetime = Mathf.Max(1E-05f, lifeTime);
		}
		RecordLife();
	}

	public void UseDieGradient()
	{
		if (dieGradient)
		{
			isDie = true;
			currentTime = 0f;
			currentLifetime = Mathf.Max(1E-05f, dieTime);
			colorLifeTime = dieColorOverTime;
		}
	}

	private void EmissionStep(float time)
	{
		if (timeStop)
		{
			return;
		}
		accumTime += time;
		if (emit)
		{
			Vector3 vector = worldToTrail.MultiplyPoint3x4(transform.position);
			if (points.Count <= 2 || (Vector3.Distance(vector, points[points.Count - 2].position) >= minDistance && accumTime >= timeInterval))
			{
				int index = Mathf.Max(points.Count - 1, 0);
				Point value = points[index];
				value.birthPos = value.position;
				value.birthTime = value.birthTime;
				points[index] = value;
				EmitPoint(vector);
				accumTime = 0f;
			}
		}
	}

	private void Warmup()
	{
		if (!Application.isPlaying || !enablePhysics)
		{
			return;
		}
		for (float num = warmup; num > FixedDeltaTime; num -= FixedDeltaTime)
		{
			PhysicsStep(FixedDeltaTime);
			EmissionStep(FixedDeltaTime);
			SnapLastPointToTransform();
			UpdatePointsLifecycle();
			if (onUpdatePoints != null)
			{
				onUpdatePoints();
			}
		}
	}

	private void PhysicsStep(float timestep)
	{
		float num = Mathf.Pow(1f - Mathf.Clamp01(damping), timestep);
		for (int i = 0; i < points.Count; i++)
		{
			Point value = points[i];
			value.velocity += gravity * timestep;
			value.velocity *= num;
			value.position += value.velocity * timestep;
			points[i] = value;
		}
	}

	private void FixedUpdate()
	{
		if (enablePhysics)
		{
			PhysicsStep(FixedDeltaTime);
		}
	}

	public void EmitPoint(Vector3 position)
	{
		float texcoord = 0f;
		if (points.Count > 0)
		{
			texcoord = points[points.Count - 1].texcoord + Vector3.Distance(position, points[points.Count - 1].position);
		}
		points.Add(new Point(position, initialVelocity + velocity * inertia, transform.right, transform.forward, initialColor, initialThickness, texcoord, timeCounter));
	}

	private void SnapLastPointToTransform()
	{
		if (points.Count <= 0)
		{
			return;
		}
		Point value = points[points.Count - 1];
		if (!emit)
		{
			value.discontinuous = true;
		}
		if (!value.discontinuous)
		{
			value.position = worldToTrail.MultiplyPoint3x4(transform.position);
			value.normal = transform.forward;
			value.tangent = transform.right;
			if (points.Count > 1)
			{
				value.texcoord = points[points.Count - 2].texcoord + Vector3.Distance(value.position, points[points.Count - 2].position);
			}
		}
		points[points.Count - 1] = value;
	}

	private void UpdateTrailLifecycle()
	{
		currentTime += DeltaTime;
	}

	public void ResetCurrentTime()
	{
		currentTime = 0f;
	}

	public void RecordLife()
	{
		for (int num = points.Count - 1; num >= 0; num--)
		{
			Point point = points[num];
			if (timeCounter - point.birthTime > time)
			{
				points.RemoveAt(num);
			}
		}
	}

	private void UpdatePointsLifecycle()
	{
		for (int num = points.Count - 1; num >= 0; num--)
		{
			Point point = points[num];
			if (timeCounter - point.birthTime > time)
			{
				dispTime += DeltaTime;
				for (int i = 0; i < num; i++)
				{
					Point point2 = points[Mathf.Min(i + 1, points.Count - 1)];
					Point point3 = points[Mathf.Min(i, points.Count - 1)];
					dispTime -= point2.birthTime - point3.birthTime;
				}
				Point value = points[Mathf.Min(num, points.Count - 1)];
				Point point4 = points[Mathf.Min(num + 1, points.Count - 1)];
				float num2 = Mathf.Clamp01(dispTime / (point4.birthTime - value.birthTime));
				value.position = value.birthPos + (point4.birthPos - value.birthPos) * num2;
				value.tangent += (point4.tangent - value.tangent) * num2;
				value.normal += (point4.normal - value.normal) * num2;
				points[num] = value;
				if (dispTime / (point4.birthTime - value.birthTime) >= 1f)
				{
					points.RemoveAt(num);
					dispTime = 0f;
				}
				for (int num3 = num - 1; num3 >= 0; num3--)
				{
					points.RemoveAt(num3);
				}
				break;
			}
		}
	}

	private void ClearMeshData()
	{
		if (mesh_ != null)
		{
			mesh_.Clear();
		}
		vertices.Clear();
		normals.Clear();
		tangents.Clear();
		uvs.Clear();
		vertColors.Clear();
		tris.Clear();
	}

	private void CommitMeshData()
	{
		mesh_.SetVertices(vertices);
		mesh_.SetNormals(normals);
		mesh_.SetTangents(tangents);
		mesh_.SetColors(vertColors);
		mesh_.SetUVs(0, uvs);
		mesh_.SetTriangles(tris, 0, calculateBounds: true);
	}

	private void RenderMesh(Camera cam)
	{
		Matrix4x4 inverse = worldToTrail.inverse;
		for (int i = 0; i < m_materials.Length; i++)
		{
			Graphics.DrawMesh(mesh_, inverse, m_materials[i], gameObject.layer, null, 0, null, castShadows, receiveShadows, null, useLightProbes);
		}
	}

	public void UpdateInstancedMaterials()
	{
		if (m_materials != null && m_materials.Length != materials.Length)
		{
			m_materials = new Material[materials.Length];
		}
		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i] != null)
			{
				m_materials[i] = AssetManager.Instance.Instantiate("AraTrail", materials[i]);
			}
			else
			{
				m_materials[i] = null;
			}
		}
	}

	public void UpdateInstancedMaterialsQueue()
	{
		if (m_materials == null || materials == null)
		{
			return;
		}
		for (int i = 0; i < m_materials.Length; i++)
		{
			if (materials[i] != null && m_materials[i] != null)
			{
				m_materials[i].renderQueue = materials[i].renderQueue + materialOrder;
			}
		}
	}

	public float GetLength(ElasticArray<Point> input)
	{
		float num = 0f;
		for (int i = 0; i < input.Count - 1; i++)
		{
			num += Vector3.Distance(input[i].position, input[i + 1].position);
		}
		return num;
	}

	public int GetPointsCount()
	{
		return points.Count;
	}

	public void SetPosition(int index, Vector3 position)
	{
		Point value = points[index];
		value.position = position;
		points[index] = value;
	}

	public void SetPositions(List<Vector3> positions)
	{
		int num = Mathf.Min(positions.Count, points.Count);
		for (int i = 0; i < num; i++)
		{
			Point value = points[i];
			value.position = positions.get_Item(i);
			points[i] = value;
		}
	}

	public void ChangeSpace(Transform to)
	{
		if (to != null)
		{
			for (int i = 0; i < points.Count; i++)
			{
				Vector3 point = worldToTrail.inverse.MultiplyPoint3x4(points[i].position);
				Vector3 point2 = worldToTrail.inverse.MultiplyPoint3x4(points[i].birthPos);
				Point value = points[i];
				value.position = to.worldToLocalMatrix.MultiplyPoint3x4(point);
				value.birthPos = to.worldToLocalMatrix.MultiplyPoint3x4(point2);
				points[i] = value;
			}
		}
		else
		{
			for (int j = 0; j < points.Count; j++)
			{
				Vector3 point = worldToTrail.inverse.MultiplyPoint3x4(points[j].position);
				Vector3 point2 = worldToTrail.inverse.MultiplyPoint3x4(points[j].birthPos);
				Point value = points[j];
				value.position = point;
				value.birthPos = point2;
				points[j] = value;
			}
		}
	}

	private ElasticArray<Point> GetRenderablePoints(int start, int end)
	{
		renderablePoints.Clear();
		for (int i = start; i <= end; i++)
		{
			renderablePoints.Add(points[i]);
		}
		return renderablePoints;
	}

	private CurveFrame InitializeCurveFrame(Vector3 point, Vector3 nextPoint)
	{
		Vector3 vector = nextPoint - point;
		if (Mathf.Approximately(Mathf.Abs(Vector3.Dot(vector.normalized, transform.forward)), 1f))
		{
			vector += transform.right * 0.01f;
		}
		return new CurveFrame(point, transform.forward, transform.up, vector);
	}

	private void UpdateTrailMesh(Camera cam)
	{
		if (cam == null)
		{
			return;
		}
		ClearMeshData();
		if (points.Count <= 1)
		{
			return;
		}
		Vector3 localCamPosition = worldToTrail.MultiplyPoint3x4(cam.transform.position);
		discontinuities.Clear();
		for (int i = 0; i < points.Count; i++)
		{
			if (points[i].discontinuous || i == points.Count - 1)
			{
				discontinuities.Add(i);
			}
		}
		int start = 0;
		for (int j = 0; j < discontinuities.Count; j++)
		{
			UpdateSegmentMesh(start, discontinuities.get_Item(j), localCamPosition);
			start = discontinuities.get_Item(j) + 1;
		}
		CommitMeshData();
		RenderMesh(cam);
	}

	private void UpdateSegmentMesh(int start, int end, Vector3 localCamPosition)
	{
		ElasticArray<Point> elasticArray = GetRenderablePoints(start, end);
		if (sorting == TrailSorting.NewerOnTop)
		{
			elasticArray.Reverse();
		}
		Point[] data = elasticArray.Data;
		if (elasticArray.Count <= 1)
		{
			return;
		}
		float num = Mathf.Max(GetLength(elasticArray), 1E-05f);
		float num2 = 0f;
		float num3 = ((textureMode == TextureMode.Stretch) ? 0f : ((0f - uvFactor) * num * tileAnchor));
		num3 = ((textureMode == TextureMode.DistributePerSegment) ? 0f : num3);
		if (sorting == TrailSorting.NewerOnTop)
		{
			num3 = 1f - num3;
		}
		CurveFrame frame = InitializeCurveFrame(data[elasticArray.Count - 1].position, data[elasticArray.Count - 2].position);
		int va = 1;
		int vb = 0;
		for (int num4 = elasticArray.Count - 1; num4 >= 0; num4--)
		{
			int num5 = Mathf.Max(num4 - 1, 0);
			int num6 = Mathf.Min(num4 + 1, elasticArray.Count - 1);
			nextV = data[num5].position - data[num4].position;
			prevV = data[num4].position - data[num6].position;
			nextV = data[num5].position - data[num4].position;
			prevV = data[num4].position - data[num6].position;
			float num7 = ((num5 == num4) ? prevV.magnitude : nextV.magnitude);
			nextV = data[num5].birthPos - data[num4].birthPos;
			prevV = data[num4].birthPos - data[num6].birthPos;
			nextV.Normalize();
			prevV.Normalize();
			if (alignment == TrailAlignment.Local)
			{
				tangent = data[num4].tangent.normalized;
			}
			else
			{
				tangent.x = (nextV.x + prevV.x) * 0.5f;
				tangent.y = (nextV.y + prevV.y) * 0.5f;
				tangent.z = (nextV.z + prevV.z) * 0.5f;
			}
			normal = data[num4].normal;
			if (alignment != TrailAlignment.Local)
			{
				normal = ((alignment == TrailAlignment.View) ? (localCamPosition - data[num4].position) : frame.Transport(tangent, data[num4].position));
			}
			normal.Normalize();
			if (alignment == TrailAlignment.Velocity)
			{
				bitangent = frame.bitangent;
			}
			else
			{
				bitangent.x = tangent.y * normal.z - tangent.z * normal.y;
				bitangent.y = tangent.z * normal.x - tangent.x * normal.z;
				bitangent.z = tangent.x * normal.y - tangent.y * normal.x;
			}
			bitangent.Normalize();
			float num8 = ((sorting == TrailSorting.OlderOnTop) ? (num2 / num) : ((num - num2) / num));
			float num9 = ((!useExtraTime || isDie) ? Mathf.Clamp01(currentTime / currentLifetime) : Mathf.Clamp01(currentTime / extraTime));
			num2 += num7;
			if (useRemapGradientColor)
			{
				color = data[num4].color * colorLifeTime.Evaluate(num9) * gradientColor.Evaluate(num8);
			}
			else
			{
				color = data[num4].color * colorLifeTime.Evaluate(num9) * colorOverLength.Evaluate(num8);
			}
			float sectionThickness = 0.5f * thickness * data[num4].thickness * thicknessOverTime.Evaluate(num9) * thicknessOverLength.Evaluate(num8);
			if (textureMode == TextureMode.WorldTile)
			{
				num3 = tileAnchor + data[num4].texcoord * uvFactor;
			}
			if (textureMode == TextureMode.RepeatPerSegment)
			{
				num3 = tileAnchor + (float)num4 * uvFactor;
			}
			if (section != null)
			{
				AppendSection(data, ref frame, num4, elasticArray.Count, sectionThickness, num3);
			}
			else
			{
				AppendFlatTrail(data, ref frame, num4, elasticArray.Count, sectionThickness, num3, ref va, ref vb);
			}
			float num10 = ((textureMode == TextureMode.Stretch) ? (num7 / num) : num7);
			num10 = ((textureMode == TextureMode.DistributePerSegment) ? (1f / (float)Mathf.Max(elasticArray.Count - 1, 1)) : num10);
			num3 += uvFactor * ((sorting == TrailSorting.NewerOnTop) ? (0f - num10) : num10);
		}
	}

	private void AppendSection(Point[] data, ref CurveFrame frame, int i, int count, float sectionThickness, float vCoord)
	{
		int segments = section.Segments;
		int num = segments + 1;
		for (int j = 0; j <= segments; j++)
		{
			normal.x = (section.vertices.get_Item(j).x * bitangent.x + section.vertices.get_Item(j).y * tangent.x) * sectionThickness;
			normal.y = (section.vertices.get_Item(j).x * bitangent.y + section.vertices.get_Item(j).y * tangent.y) * sectionThickness;
			normal.z = (section.vertices.get_Item(j).x * bitangent.z + section.vertices.get_Item(j).y * tangent.z) * sectionThickness;
			vertex.x = data[i].position.x + normal.x;
			vertex.y = data[i].position.y + normal.y;
			vertex.z = data[i].position.z + normal.z;
			texTangent.x = 0f - (normal.y * frame.tangent.z - normal.z * frame.tangent.y);
			texTangent.y = 0f - (normal.z * frame.tangent.x - normal.x * frame.tangent.z);
			texTangent.z = 0f - (normal.x * frame.tangent.y - normal.y * frame.tangent.x);
			texTangent.w = 1f;
			uv.x = (float)j / (float)segments * uvWidthFactor;
			uv.y = vCoord;
			uv.z = 0f;
			uv.w = 1f;
			vertices.Add(vertex);
			normals.Add(normal);
			tangents.Add(texTangent);
			uvs.Add(uv);
			vertColors.Add(color);
			if (j < segments && i < count - 1)
			{
				tris.Add(i * num + j);
				tris.Add(i * num + (j + 1));
				tris.Add((i + 1) * num + j);
				tris.Add(i * num + (j + 1));
				tris.Add((i + 1) * num + (j + 1));
				tris.Add((i + 1) * num + j);
			}
		}
	}

	private void AppendFlatTrail(Point[] data, ref CurveFrame frame, int i, int count, float sectionThickness, float vCoord, ref int va, ref int vb)
	{
		bool num = highQualityCorners && alignment != TrailAlignment.Local;
		Quaternion quaternion = Quaternion.identity;
		Vector3 vector = Vector3.zero;
		float num2 = 0f;
		float num3 = sectionThickness;
		Vector3 vector2 = bitangent;
		if (num)
		{
			Vector3 vector3 = ((i == 0) ? bitangent : Vector3.Cross(nextV, Vector3.Cross(bitangent, tangent)).normalized);
			if (cornerRoundness > 0)
			{
				vector2 = ((i == count - 1) ? (-bitangent) : Vector3.Cross(prevV, Vector3.Cross(bitangent, tangent)).normalized);
				num2 = ((i == 0 || i == count - 1) ? 1f : Mathf.Sign(Vector3.Dot(nextV, -vector2)));
				float num4 = ((i == 0 || i == count - 1) ? MathF.PI : Mathf.Acos(Mathf.Clamp(Vector3.Dot(vector3, vector2), -1f, 1f)));
				quaternion = Quaternion.AngleAxis(57.29578f * num4 / (float)cornerRoundness, normal * num2);
				vector = vector2 * sectionThickness * num2;
			}
			if (vector3.sqrMagnitude > 0.1f)
			{
				num3 = sectionThickness / Mathf.Max(Vector3.Dot(bitangent, vector3), 0.15f);
			}
		}
		if (num && cornerRoundness > 0)
		{
			if (num2 > 0f)
			{
				vertices.Add(data[i].position + vector2 * sectionThickness);
				vertices.Add(data[i].position - bitangent * num3);
			}
			else
			{
				vertices.Add(data[i].position + bitangent * num3);
				vertices.Add(data[i].position - vector2 * sectionThickness);
			}
		}
		else
		{
			vertices.Add(data[i].position + bitangent * num3);
			vertices.Add(data[i].position - bitangent * num3);
		}
		normals.Add(normal);
		normals.Add(normal);
		tangents.Add(tangent);
		tangents.Add(tangent);
		vertColors.Add(color);
		vertColors.Add(color);
		if (quadMapping)
		{
			uv.Set(vCoord * sectionThickness, (sorting == TrailSorting.NewerOnTop) ? (uvWidthFactor * sectionThickness) : 0f, 0f, sectionThickness);
			uvs.Add(uv);
			uv.Set(vCoord * sectionThickness, (sorting == TrailSorting.NewerOnTop) ? 0f : (uvWidthFactor * sectionThickness), 0f, sectionThickness);
			uvs.Add(uv);
		}
		else
		{
			uv.Set(vCoord, (sorting == TrailSorting.NewerOnTop) ? uvWidthFactor : 0f, 0f, 1f);
			uvs.Add(uv);
			uv.Set(vCoord, (sorting == TrailSorting.NewerOnTop) ? 0f : uvWidthFactor, 0f, 1f);
			uvs.Add(uv);
		}
		if (i < count - 1)
		{
			int num5 = vertices.Count - 1;
			tris.Add(num5);
			tris.Add(va);
			tris.Add(vb);
			tris.Add(vb);
			tris.Add(num5 - 1);
			tris.Add(num5);
		}
		va = vertices.Count - 1;
		vb = vertices.Count - 2;
		if (!num || cornerRoundness <= 0)
		{
			return;
		}
		for (int j = 0; j <= cornerRoundness; j++)
		{
			vertices.Add(data[i].position + vector);
			normals.Add(normal);
			tangents.Add(tangent);
			vertColors.Add(color);
			uv.Set(vCoord, (!(num2 > 0f)) ? 1 : 0, 0f, 1f);
			uvs.Add(uv);
			int num6 = vertices.Count - 1;
			tris.Add(num6);
			tris.Add(va);
			tris.Add(vb);
			if (num2 > 0f)
			{
				vb = num6;
			}
			else
			{
				va = num6;
			}
			vector = quaternion * vector;
		}
	}
}
