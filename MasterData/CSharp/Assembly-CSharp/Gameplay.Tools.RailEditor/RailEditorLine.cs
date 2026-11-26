using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Lens.Framework.Extension;
using Lens.Gameplay.World.Tools;
using Lens.RenderPipeline.Splines;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace Gameplay.Tools.RailEditor;

[ExecuteAlways]
public class RailEditorLine : MonoBehaviour, ISerializationCallbackReceiver
{
	[NonSerialized]
	public List<RailEditorControlPoints> m_ControlPoints = new List<RailEditorControlPoints>();

	private List<RailGeneratedObjectConfig> m_ObjectConfigs = new List<RailGeneratedObjectConfig>();

	private RailConnectionEffectType m_ConnectionEffectType;

	[NonSerialized]
	private bool m_PendingVisualRefresh;

	[NonSerialized]
	private List<RailLineEditorConfigBase> m_LastConfigs;

	private const string kAssistRootName = "__AssistSplines__";

	private const string kPlayableDisplayRootName = "__PlayableDisplay__";

	[NonSerialized]
	private RailSplineContainer m_AssistContainer;

	[NonSerialized]
	private bool m_AssistSignatureInitialized;

	[NonSerialized]
	private int m_LastAssistSignature;

	[NonSerialized]
	private bool m_GenerateSignatureInitialized;

	[NonSerialized]
	private int m_LastGenerateSignature;

	private List<RailGeneratedObjectType> m_ShowGenerateObjectTypes = new List<RailGeneratedObjectType>();

	[HideInInspector]
	public float speed;

	[HideInInspector]
	public int mainRailId = -1;

	private float m_Radius;

	private RailRangeMode m_Mode;

	private List<ConnectTrack> m_Tracks = new List<ConnectTrack>();

	private bool isReallyConnected;

	private List<RailPlayableDisplayConfig> m_DisplayConfig = new List<RailPlayableDisplayConfig>();

	private Rail m_Data;

	[HideInInspector]
	public int id;

	[HideInInspector]
	public string description = string.Empty;

	[HideInInspector]
	public string effectPath = string.Empty;

	[HideInInspector]
	public string mark = string.Empty;

	private bool m_ShowAssistLines;

	private bool m_ShowHorizonLines;

	[NonSerialized]
	private bool m_ShowControlPointForward;

	[NonSerialized]
	private string m_ControlPointForwardPrefabPath = "Assets/Scripts/Gameplay/Tools/RailEditor/Prefabs/originDirection.prefab";

	[NonSerialized]
	private float m_ControlPointForwardScale = 1f;

	private bool m_LastShowAssistLines;

	private bool m_LastShowHorizonLines;

	private bool m_LastShowControlPointForward;

	private HashSet<RailGeneratedObjectType> m_LastGenerateObjectTypes = new HashSet<RailGeneratedObjectType>();

	private List<UnityEngine.Splines.Spline> m_AssistLines = new List<UnityEngine.Splines.Spline>();

	[NonSerialized]
	private Transform m_GeneratedRoot;

	[NonSerialized]
	private MaterialPropertyBlock m_Mpb;

	private const string kGeneratedRootName = "__GeneratedObjects__";

	private const string kControlPointForwardRootName = "__ControlPointForwardPrefabs__";

	[NonSerialized]
	private Transform m_ControlPointForwardRoot;

	[NonSerialized]
	private Transform m_PlayableDisplayRoot;

	[NonSerialized]
	private bool m_ControlPointForwardSignatureInitialized;

	[NonSerialized]
	private int m_LastControlPointForwardSignature;

	private static readonly int kColorId = Shader.PropertyToID("_Color");

	private static readonly int kBaseColorId = Shader.PropertyToID("_BaseColor");

	public Rail Data => m_Data;

	public float radius
	{
		get
		{
			return m_Radius;
		}
		set
		{
			m_Radius = value;
			RequestVisualRefresh();
		}
	}

	public bool showAssistLine
	{
		get
		{
			return m_ShowAssistLines;
		}
		set
		{
			m_ShowAssistLines = value;
			RequestVisualRefresh();
		}
	}

	public List<RailGeneratedObjectType> showGenerateObjectType
	{
		get
		{
			return m_ShowGenerateObjectTypes;
		}
		set
		{
			m_ShowGenerateObjectTypes = ((value != null) ? new List<RailGeneratedObjectType>(new HashSet<RailGeneratedObjectType>(value)) : new List<RailGeneratedObjectType>());
			RequestVisualRefresh();
		}
	}

	public bool showHorizonAssistLine
	{
		get
		{
			return m_ShowHorizonLines;
		}
		set
		{
			m_ShowHorizonLines = value;
			RequestVisualRefresh();
		}
	}

	public bool showControlPointForward
	{
		get
		{
			return m_ShowControlPointForward;
		}
		set
		{
			m_ShowControlPointForward = value;
			ShowControlPointForwardPrefabs(value);
		}
	}

	public string controlPointForwardPrefabPath
	{
		get
		{
			return m_ControlPointForwardPrefabPath;
		}
		set
		{
			m_ControlPointForwardPrefabPath = value ?? string.Empty;
			if (m_ShowControlPointForward)
			{
				ShowControlPointForwardPrefabs(value: true);
			}
		}
	}

	public float controlPointForwardScale
	{
		get
		{
			return m_ControlPointForwardScale;
		}
		set
		{
			m_ControlPointForwardScale = Mathf.Max(0.01f, value);
			if (m_ShowControlPointForward)
			{
				ShowControlPointForwardPrefabs(value: true);
			}
		}
	}

	public bool showGenerateObjects
	{
		get
		{
			if (m_ShowGenerateObjectTypes != null)
			{
				return m_ShowGenerateObjectTypes.Count > 0;
			}
			return false;
		}
		set
		{
			if (value)
			{
				Array values = Enum.GetValues(typeof(RailGeneratedObjectType));
				m_ShowGenerateObjectTypes = new List<RailGeneratedObjectType>(values.Length);
				foreach (RailGeneratedObjectType item in values)
				{
					m_ShowGenerateObjectTypes.Add(item);
				}
				RequestVisualRefresh();
			}
			else
			{
				m_ShowGenerateObjectTypes.Clear();
				RequestVisualRefresh();
			}
		}
	}

	public bool isClosed
	{
		get
		{
			if (gameObject == null)
			{
				return false;
			}
			return gameObject.GetOrAddComponent<RailSplineContainer>().Spline.Closed;
		}
		set
		{
			if (!(gameObject == null))
			{
				gameObject.GetOrAddComponent<RailSplineContainer>().Spline.Closed = value;
				RequestVisualRefresh();
			}
		}
	}

	private void OnEnable()
	{
		UnityEngine.Splines.Spline.Changed += OnAnySplineChanged;
		RequestVisualRefresh();
	}

	private void OnDisable()
	{
		UnityEngine.Splines.Spline.Changed -= OnAnySplineChanged;
	}

	private void Update()
	{
		PollVisualSourceChanges();
		if (m_PendingVisualRefresh)
		{
			RefreshVisualsFromMainSpline();
			bool flag = m_ShowGenerateObjectTypes != null && m_ShowGenerateObjectTypes.Count > 0;
			if (!m_ShowAssistLines && !flag)
			{
				_ = m_ShowControlPointForward;
				m_PendingVisualRefresh = false;
			}
			else
			{
				m_PendingVisualRefresh = false;
			}
		}
	}

	private void OnAnySplineChanged(UnityEngine.Splines.Spline spline, int index, SplineModification modificationType)
	{
		if (isActiveAndEnabled)
		{
			RailSplineContainer component = gameObject.GetComponent<RailSplineContainer>();
			if (!(component == null) && component.Spline != null && component.Spline == spline)
			{
				RequestVisualRefresh();
			}
		}
	}

	private void RequestVisualRefresh()
	{
		m_PendingVisualRefresh = true;
	}

	private void RefreshVisualsFromMainSpline()
	{
		ShowAssistLines(m_ShowAssistLines || m_ShowHorizonLines, m_ShowHorizonLines && !m_ShowAssistLines);
		ShowControlPointForwardPrefabs(m_ShowControlPointForward);
		ShowGenerateObjects(m_ShowGenerateObjectTypes.ToArray());
		ShowPlayableDisplayObjects();
		UpdateLineRenderer();
	}

	public void OnBeforeSerialize()
	{
	}

	public void MarkVisualDirty()
	{
		RequestVisualRefresh();
	}

	private void OnValidate()
	{
		m_AssistSignatureInitialized = false;
		m_GenerateSignatureInitialized = false;
		m_ControlPointForwardSignatureInitialized = false;
		RequestVisualRefresh();
	}

	private void PollVisualSourceChanges()
	{
		if (m_ShowAssistLines)
		{
			int num = BuildAssistSignature();
			if (!m_AssistSignatureInitialized || num != m_LastAssistSignature)
			{
				m_AssistSignatureInitialized = true;
				m_LastAssistSignature = num;
				RequestVisualRefresh();
			}
		}
		else
		{
			m_AssistSignatureInitialized = false;
		}
		if (m_ShowGenerateObjectTypes != null && m_ShowGenerateObjectTypes.Count > 0)
		{
			int num2 = BuildGenerateSignature();
			if (!m_GenerateSignatureInitialized || num2 != m_LastGenerateSignature)
			{
				m_GenerateSignatureInitialized = true;
				m_LastGenerateSignature = num2;
				RequestVisualRefresh();
			}
		}
		else
		{
			m_GenerateSignatureInitialized = false;
		}
		if (m_ShowControlPointForward)
		{
			int num3 = BuildControlPointForwardSignature();
			if (!m_ControlPointForwardSignatureInitialized || num3 != m_LastControlPointForwardSignature)
			{
				m_ControlPointForwardSignatureInitialized = true;
				m_LastControlPointForwardSignature = num3;
				RequestVisualRefresh();
			}
		}
		else
		{
			m_ControlPointForwardSignatureInitialized = false;
		}
	}

	private int BuildAssistSignature()
	{
		List<RailEditorControlPoints> controlPointsOrdered = GetControlPointsOrdered();
		int num = 17;
		num = num * 31 + (controlPointsOrdered?.Count ?? 0);
		if (controlPointsOrdered != null)
		{
			for (int i = 0; i < controlPointsOrdered.Count; i++)
			{
				RailEditorControlPoints railEditorControlPoints = controlPointsOrdered.get_Item(i);
				if (railEditorControlPoints == null)
				{
					num *= 31;
					continue;
				}
				num = num * 31 + railEditorControlPoints.GetInstanceID();
				num = num * 31 + railEditorControlPoints.radius.GetHashCode();
			}
		}
		return num;
	}

	private void ClearAssistLinesContainer()
	{
		m_AssistLines.Clear();
		Transform transform = base.transform.Find("__AssistSplines__");
		if (transform == null)
		{
			m_AssistContainer = null;
			return;
		}
		UnityEngine.Object.Destroy(transform.gameObject);
		m_AssistContainer = null;
	}

	private RailSplineContainer GetOrCreateAssistContainer()
	{
		if (m_AssistContainer != null)
		{
			return m_AssistContainer;
		}
		Transform transform = base.transform.Find("__AssistSplines__");
		GameObject gameObject;
		if (transform == null)
		{
			gameObject = new GameObject("__AssistSplines__");
			Transform transform2 = gameObject.transform;
			transform2.SetParent(base.transform, worldPositionStays: false);
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
		}
		else
		{
			gameObject = transform.gameObject;
		}
		m_AssistContainer = gameObject.GetComponent<RailSplineContainer>();
		if (m_AssistContainer == null)
		{
			m_AssistContainer = gameObject.AddComponent<RailSplineContainer>();
		}
		return m_AssistContainer;
	}

	private static bool IsEvenGenerate(RailGeneratedObjectConfig cfg)
	{
		if (cfg != null)
		{
			return cfg.separateType == RailGeneratedSeparateType.Even;
		}
		return false;
	}

	private void ClearGeneratedObjects()
	{
		Transform transform = base.transform.Find("__GeneratedObjects__");
		if (transform != null)
		{
			transform.SetParent(null);
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		m_GeneratedRoot = null;
	}

	private Transform GetOrCreateGeneratedRoot()
	{
		if (m_GeneratedRoot != null)
		{
			return m_GeneratedRoot;
		}
		Transform transform = base.transform.Find("__GeneratedObjects__");
		if (transform == null)
		{
			transform = new GameObject("__GeneratedObjects__").transform;
			transform.SetParent(base.transform, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
		m_GeneratedRoot = transform;
		return transform;
	}

	private GameObject CreateColoredCube(Vector3 worldPos, Color color, Transform parent)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		gameObject.name = "GenCube";
		gameObject.transform.SetParent(parent, worldPositionStays: true);
		gameObject.transform.position = worldPos;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one * 0.2f;
		Renderer component = gameObject.GetComponent<Renderer>();
		if (component != null)
		{
			if (m_Mpb == null)
			{
				m_Mpb = new MaterialPropertyBlock();
			}
			component.GetPropertyBlock(m_Mpb);
			m_Mpb.SetColor(kColorId, color);
			m_Mpb.SetColor(kBaseColorId, color);
			component.SetPropertyBlock(m_Mpb);
		}
		return gameObject;
	}

	private Vector3 EvalWorldPos(RailSplineContainer container, float t)
	{
		float3 float5 = container.EvaluatePosition(t);
		return new Vector3(float5.x, float5.y, float5.z);
	}

	private static Vector3 EvalWorldPos(RailLineRenderer lineRenderer, float t)
	{
		return lineRenderer.GetPosition(t);
	}

	private Vector3 EvalWorldPosWithLocalOffset(RailSplineContainer container, UnityEngine.Splines.Spline spline, float t, Vector3 localOffset)
	{
		spline.Evaluate(t, out var position, out var tangent, out var upVector);
		Vector3 vector = new Vector3(position.x, position.y, position.z);
		Vector3 vector2 = new Vector3(tangent.x, tangent.y, tangent.z).normalized;
		Vector3 vector3 = new Vector3(upVector.x, upVector.y, upVector.z).normalized;
		if (vector2.sqrMagnitude < 1E-06f)
		{
			vector2 = Vector3.forward;
		}
		if (vector3.sqrMagnitude < 1E-06f)
		{
			vector3 = Vector3.up;
		}
		Vector3 vector4 = Vector3.Cross(vector3, vector2).normalized;
		if (vector4.sqrMagnitude < 1E-06f)
		{
			vector4 = Vector3.right;
		}
		return vector + vector4 * localOffset.x + vector3 * localOffset.y + vector2 * localOffset.z;
	}

	private Vector3 EvalFinalWorldPos(RailGeneratedObjectConfig cfg, RailSplineContainer container, UnityEngine.Splines.Spline spline, float t)
	{
		if (cfg.offsetMode == RailGeneratedOffsetMode.LocalToSpline)
		{
			return EvalWorldPosWithLocalOffset(container, spline, t, cfg.m_PositionOffset);
		}
		return EvalWorldPos(container, t) + cfg.m_PositionOffset;
	}

	private void GenerateSingle(RailGeneratedObjectConfig cfg, RailSplineContainer container, UnityEngine.Splines.Spline spline, Transform root)
	{
		if (cfg != null && !(container == null) && spline != null && spline.Count > 0)
		{
			int num = Mathf.Max(1, spline.Closed ? spline.Count : (spline.Count - 1));
			float t = (float)Mathf.Clamp(cfg.m_ControlPointStartIndex, 0, spline.Count - 1) / (float)num;
			CreateColoredCube(EvalFinalWorldPos(cfg, container, spline, t), cfg.color, root);
		}
	}

	private void GenerateEven(RailGeneratedObjectConfig cfg, RailSplineContainer container, UnityEngine.Splines.Spline spline, Transform root)
	{
		if (cfg == null || container == null || spline == null)
		{
			return;
		}
		if (spline.Count < 2)
		{
			GenerateSingle(cfg, container, spline, root);
			return;
		}
		int num = Mathf.Max(0, cfg.totalCount);
		if (num == 0)
		{
			return;
		}
		int num2 = (spline.Closed ? spline.Count : (spline.Count - 1));
		int num3 = Mathf.Clamp(cfg.m_ControlPointStartIndex, 0, spline.Count - 1);
		int num4 = Mathf.Clamp(cfg.m_ControlPointEndIndex, 0, spline.Count - 1);
		if (num4 < num3)
		{
			int num5 = num4;
			int num6 = num3;
			num3 = num5;
			num4 = num6;
		}
		float num7 = (float)num3 / (float)num2;
		float b = (float)num4 / (float)num2;
		if (Mathf.Approximately(num7, b))
		{
			CreateColoredCube(EvalFinalWorldPos(cfg, container, spline, num7), cfg.color, root);
		}
		else if (num >= 2)
		{
			for (int i = 0; i < num; i++)
			{
				float t = ((num > 1) ? ((float)i / (float)(num - 1)) : 0f);
				float t2 = Mathf.Lerp(num7, b, t);
				CreateColoredCube(EvalFinalWorldPos(cfg, container, spline, t2), cfg.color, root);
			}
		}
		else
		{
			CreateColoredCube(EvalFinalWorldPos(cfg, container, spline, num7), cfg.color, root);
		}
	}

	private int BuildGenerateSignature()
	{
		int num = 37;
		num = num * 31 + (m_ShowGenerateObjectTypes?.Count ?? 0);
		if (m_ShowGenerateObjectTypes != null)
		{
			foreach (RailGeneratedObjectType showGenerateObjectType in m_ShowGenerateObjectTypes)
			{
				num = (int)(num * 31 + showGenerateObjectType);
			}
		}
		num = num * 31 + (m_ObjectConfigs?.Count ?? 0);
		if (m_ObjectConfigs != null)
		{
			for (int i = 0; i < m_ObjectConfigs.Count; i++)
			{
				RailGeneratedObjectConfig railGeneratedObjectConfig = m_ObjectConfigs.get_Item(i);
				if (railGeneratedObjectConfig == null)
				{
					num *= 31;
					continue;
				}
				num = (int)(num * 31 + railGeneratedObjectConfig.objectType);
				num = (int)(num * 31 + railGeneratedObjectConfig.separateType);
				num = num * 31 + railGeneratedObjectConfig.m_ControlPointStartIndex;
				num = num * 31 + railGeneratedObjectConfig.m_ControlPointEndIndex;
				num = num * 31 + railGeneratedObjectConfig.totalCount.GetHashCode();
				num = num * 31 + railGeneratedObjectConfig.m_PositionOffset.GetHashCode();
				num = (int)(num * 31 + railGeneratedObjectConfig.offsetMode);
				num = num * 31 + railGeneratedObjectConfig.color.GetHashCode();
			}
		}
		return num;
	}

	public void ShowGenerateObjects(params RailGeneratedObjectType[] types)
	{
		ClearGeneratedObjects();
		if (types == null || types.Length == 0 || m_ObjectConfigs == null || m_ObjectConfigs.Count == 0)
		{
			return;
		}
		RailSplineContainer orAddComponent = gameObject.GetOrAddComponent<RailSplineContainer>();
		UnityEngine.Splines.Spline spline = ((orAddComponent != null) ? orAddComponent.Spline : null);
		if (orAddComponent == null || spline == null)
		{
			return;
		}
		HashSet<RailGeneratedObjectType> hashSet = new HashSet<RailGeneratedObjectType>(types);
		Transform orCreateGeneratedRoot = GetOrCreateGeneratedRoot();
		for (int i = 0; i < m_ObjectConfigs.Count; i++)
		{
			RailGeneratedObjectConfig railGeneratedObjectConfig = m_ObjectConfigs.get_Item(i);
			if (railGeneratedObjectConfig != null && hashSet.Contains(railGeneratedObjectConfig.objectType))
			{
				if (IsEvenGenerate(railGeneratedObjectConfig))
				{
					GenerateEven(railGeneratedObjectConfig, orAddComponent, spline, orCreateGeneratedRoot);
				}
				else
				{
					GenerateSingle(railGeneratedObjectConfig, orAddComponent, spline, orCreateGeneratedRoot);
				}
			}
		}
	}

	private void ClearControlPointForwardPrefabs()
	{
		Transform transform = base.transform.Find("__ControlPointForwardPrefabs__");
		if (transform != null)
		{
			UnityEngine.Object.Destroy(transform.gameObject);
		}
		m_ControlPointForwardRoot = null;
	}

	private Transform GetOrCreateControlPointForwardRoot()
	{
		if (m_ControlPointForwardRoot != null)
		{
			return m_ControlPointForwardRoot;
		}
		Transform transform = base.transform.Find("__ControlPointForwardPrefabs__");
		if (transform == null)
		{
			transform = new GameObject("__ControlPointForwardPrefabs__").transform;
			transform.SetParent(base.transform, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
		m_ControlPointForwardRoot = transform;
		return transform;
	}

	private int BuildControlPointForwardSignature()
	{
		List<RailEditorControlPoints> controlPointsOrdered = GetControlPointsOrdered();
		int num = 41;
		num = num * 31 + (controlPointsOrdered?.Count ?? 0);
		num = num * 31 + (m_ControlPointForwardPrefabPath ?? string.Empty).GetHashCode();
		num = num * 31 + m_ControlPointForwardScale.GetHashCode();
		if (controlPointsOrdered != null)
		{
			for (int i = 0; i < controlPointsOrdered.Count; i++)
			{
				RailEditorControlPoints railEditorControlPoints = controlPointsOrdered.get_Item(i);
				num = ((!(railEditorControlPoints == null)) ? (num * 31 + railEditorControlPoints.GetInstanceID()) : (num * 31));
			}
		}
		return num;
	}

	public void ShowControlPointForwardPrefabs(bool value)
	{
		ClearControlPointForwardPrefabs();
	}

	public void ShowPlayableDisplayObjects()
	{
		ClearPlayableDisplayObjects();
		RailLineRenderer orAddComponent = gameObject.GetOrAddComponent<RailLineRenderer>();
		Lens.RenderPipeline.Splines.Spline spline = ((orAddComponent != null) ? orAddComponent.SplineData : null);
		if (!(orAddComponent == null) && spline != null && spline.controlPoints != null && spline.bakePoints != null && spline.controlPoints.Count > 0 && spline.bakePoints.Count > 0)
		{
			GetOrCreatePlayableDisplayRoot();
		}
	}

	private void ClearPlayableDisplayObjects()
	{
		Transform transform = base.transform.Find("__PlayableDisplay__");
		if (transform != null)
		{
			if (Application.isPlaying)
			{
				transform.SetParent(null);
				UnityEngine.Object.Destroy(transform.gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
		}
		m_PlayableDisplayRoot = null;
	}

	private Transform GetOrCreatePlayableDisplayRoot()
	{
		if (m_PlayableDisplayRoot != null)
		{
			return m_PlayableDisplayRoot;
		}
		Transform transform = base.transform.Find("__PlayableDisplay__");
		if (transform == null)
		{
			transform = new GameObject("__PlayableDisplay__").transform;
			transform.SetParent(base.transform, worldPositionStays: false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}
		m_PlayableDisplayRoot = transform;
		return transform;
	}

	private void GeneratePlayableDisplaySingle(RailLineRenderer lineRenderer, Lens.RenderPipeline.Splines.Spline spline, Transform root, int controlPointIndex, Vector3 offset, ControlPointOffsetMode offsetMode, Color color, PrimitiveType primitive)
	{
		if (spline.controlPoints != null && spline.controlPoints.Count > 0)
		{
			int count = spline.controlPoints.Count;
			int num = Mathf.Max(1, spline.close ? count : (count - 1));
			float t = (float)Mathf.Clamp(controlPointIndex, 0, count - 1) / (float)num;
			Vector3 worldPos = EvalWorldPos(lineRenderer, t) + ResolveDisplayOffset(lineRenderer, t, offset, offsetMode);
			CreatePlayableDisplayObject(worldPos, color, primitive, root);
		}
	}

	private void GeneratePlayableDisplayEven(RailLineRenderer lineRenderer, Lens.RenderPipeline.Splines.Spline spline, Transform root, int startIndex, int endIndex, int totalCount, Vector3 offset, ControlPointOffsetMode offsetMode, Color color, PrimitiveType primitive)
	{
		if (spline.controlPoints == null || spline.controlPoints.Count < 2)
		{
			GeneratePlayableDisplaySingle(lineRenderer, spline, root, startIndex, offset, offsetMode, color, primitive);
			return;
		}
		int count = spline.controlPoints.Count;
		int num = (spline.close ? count : (count - 1));
		int num2 = Mathf.Clamp(startIndex, 0, count - 1);
		int num3 = Mathf.Clamp(endIndex, 0, count - 1);
		if (num3 < num2)
		{
			int num4 = num3;
			int num5 = num2;
			num2 = num4;
			num3 = num5;
		}
		float num6 = (float)num2 / (float)num;
		float num7 = (float)num3 / (float)num;
		if (Mathf.Approximately(num6, num7))
		{
			Vector3 worldPos = EvalWorldPos(lineRenderer, num6) + ResolveDisplayOffset(lineRenderer, num6, offset, offsetMode);
			CreatePlayableDisplayObject(worldPos, color, primitive, root);
			return;
		}
		totalCount = Mathf.Max(1, totalCount);
		float[] array = ComputeArcLengthUniformTs(lineRenderer, num6, num7, totalCount);
		foreach (float t in array)
		{
			Vector3 worldPos2 = EvalWorldPos(lineRenderer, t) + ResolveDisplayOffset(lineRenderer, t, offset, offsetMode);
			CreatePlayableDisplayObject(worldPos2, color, primitive, root);
		}
	}

	private static float[] ComputeArcLengthUniformTs(RailLineRenderer lineRenderer, float t0, float t1, int count, int sampleDensity = 128)
	{
		if (count <= 1)
		{
			return new float[1] { t0 };
		}
		float[] array = new float[sampleDensity + 1];
		float[] array2 = new float[sampleDensity + 1];
		Vector3 b = lineRenderer.GetPosition(t0);
		array[0] = t0;
		array2[0] = 0f;
		for (int i = 1; i <= sampleDensity; i++)
		{
			float t2 = (float)i / (float)sampleDensity;
			Vector3 position = lineRenderer.GetPosition(array[i] = Mathf.Lerp(t0, t1, t2));
			array2[i] = array2[i - 1] + Vector3.Distance(position, b);
			b = position;
		}
		float num = array2[sampleDensity];
		if (num < 1E-06f)
		{
			float[] array3 = new float[count];
			for (int j = 0; j < count; j++)
			{
				array3[j] = t0;
			}
			return array3;
		}
		float[] array4 = new float[count];
		for (int k = 0; k < count; k++)
		{
			float num2 = (float)k / (float)(count - 1) * num;
			int num3 = 0;
			int num4 = sampleDensity;
			while (num4 - num3 > 1)
			{
				int num5 = (num3 + num4) / 2;
				if (array2[num5] <= num2)
				{
					num3 = num5;
				}
				else
				{
					num4 = num5;
				}
			}
			float t3 = ((array2[num4] > array2[num3]) ? ((num2 - array2[num3]) / (array2[num4] - array2[num3])) : 0f);
			array4[k] = Mathf.Lerp(array[num3], array[num4], t3);
		}
		return array4;
	}

	private static Vector3 ResolveDisplayOffset(RailLineRenderer lineRenderer, float t, Vector3 offset, ControlPointOffsetMode offsetMode)
	{
		if (offsetMode == ControlPointOffsetMode.World)
		{
			return offset;
		}
		Vector3 vector = lineRenderer.transform.TransformDirection(lineRenderer.GetForward(t)).normalized;
		Vector3 vector2 = (lineRenderer.GetRotation(t) * Vector3.up).normalized;
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.forward;
		}
		if (vector2.sqrMagnitude < 1E-06f)
		{
			vector2 = Vector3.up;
		}
		Vector3 vector3 = Vector3.Cross(vector, vector2).normalized;
		if (vector3.sqrMagnitude < 1E-06f)
		{
			vector3 = Vector3.right;
		}
		return vector * offset.x + vector2 * offset.y + vector3 * offset.z;
	}

	private GameObject CreatePlayableDisplayObject(Vector3 worldPos, Color color, PrimitiveType primitiveType, Transform parent)
	{
		GameObject gameObject = GameObject.CreatePrimitive(primitiveType);
		gameObject.name = "PlayableDisplay";
		gameObject.transform.SetParent(parent, worldPositionStays: true);
		gameObject.transform.position = worldPos;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		Renderer component = gameObject.GetComponent<Renderer>();
		if (component != null)
		{
			Material material = new Material(component.sharedMaterial)
			{
				color = color
			};
			if (material.HasProperty(kBaseColorId))
			{
				material.SetColor(kBaseColorId, color);
			}
			component.sharedMaterial = material;
		}
		return gameObject;
	}

	private static Color GetTrackColor(RailPlayableDisplayType track)
	{
		return track switch
		{
			RailPlayableDisplayType.RedCube => Color.red, 
			RailPlayableDisplayType.WhiteCube => Color.white, 
			RailPlayableDisplayType.BlackCube => Color.black, 
			RailPlayableDisplayType.YellowSphere => Color.yellow, 
			RailPlayableDisplayType.BlueSphere => Color.blue, 
			RailPlayableDisplayType.GreenSphere => Color.green, 
			_ => Color.gray, 
		};
	}

	private static PrimitiveType GetTrackPrimitive(RailPlayableDisplayType track)
	{
		return track switch
		{
			RailPlayableDisplayType.YellowSphere => PrimitiveType.Sphere, 
			RailPlayableDisplayType.BlueSphere => PrimitiveType.Sphere, 
			RailPlayableDisplayType.GreenSphere => PrimitiveType.Sphere, 
			_ => PrimitiveType.Cube, 
		};
	}

	private static List<Quaternion> BuildAssistFrameRotations(List<RailEditorControlPoints> controlPoints, int count, bool isClosed)
	{
		List<Quaternion> list = new List<Quaternion>(count);
		if (count <= 0)
		{
			return list;
		}
		if (count == 1)
		{
			list.Add(controlPoints.get_Item(0).transform.localRotation);
			return list;
		}
		Lens.RenderPipeline.Splines.Spline spline = new Lens.RenderPipeline.Splines.Spline
		{
			type = Lens.RenderPipeline.Splines.SplineType.CentripetalCatmullRom,
			close = isClosed
		};
		spline.controlPoints.Clear();
		for (int i = 0; i < count; i++)
		{
			RailEditorControlPoints railEditorControlPoints = controlPoints.get_Item(i);
			spline.controlPoints.Add(new Node
			{
				point = railEditorControlPoints.transform.localPosition,
				Rot = railEditorControlPoints.transform.localRotation,
				scale = 1f
			});
		}
		spline.Rebake();
		Vector3 previousRight = Vector3.zero;
		int num = (isClosed ? count : (count - 1));
		for (int j = 0; j < count; j++)
		{
			float t = (float)j / (float)num;
			Vector3 forward = spline.GetBakeForward(t);
			if (forward.sqrMagnitude < 1E-06f)
			{
				int index = (isClosed ? ((j - 1 + count) % count) : Mathf.Max(0, j - 1));
				int index2 = (isClosed ? ((j + 1) % count) : Mathf.Min(count - 1, j + 1));
				forward = controlPoints.get_Item(index2).transform.localPosition - controlPoints.get_Item(index).transform.localPosition;
			}
			Quaternion quaternion2 = BuildAssistFrameRotation(forward, controlPoints.get_Item(j).transform.localRotation, previousRight);
			list.Add(quaternion2);
			previousRight = quaternion2 * Vector3.right;
		}
		return list;
	}

	private static Quaternion BuildAssistFrameRotation(Vector3 forward, Quaternion authoredRotation, Vector3 previousRight)
	{
		if (forward.sqrMagnitude < 1E-06f)
		{
			forward = authoredRotation * Vector3.forward;
		}
		if (forward.sqrMagnitude < 1E-06f)
		{
			forward = Vector3.forward;
		}
		forward.Normalize();
		Vector3 vector = Vector3.ProjectOnPlane(authoredRotation * Vector3.up, forward);
		if (vector.sqrMagnitude < 1E-06f && previousRight.sqrMagnitude > 1E-06f)
		{
			Vector3 vector2 = Vector3.ProjectOnPlane(previousRight, forward);
			if (vector2.sqrMagnitude > 1E-06f)
			{
				vector = Vector3.Cross(forward, vector2.normalized);
			}
		}
		if (vector.sqrMagnitude < 1E-06f)
		{
			vector = Vector3.ProjectOnPlane((Mathf.Abs(Vector3.Dot(forward, Vector3.up)) < 0.999f) ? Vector3.up : Vector3.forward, forward);
		}
		vector.Normalize();
		Vector3 vector3 = Vector3.Cross(vector, forward).normalized;
		if (previousRight.sqrMagnitude > 1E-06f && Vector3.Dot(previousRight, vector3) < 0f)
		{
			vector3 = -vector3;
			vector = -vector;
		}
		vector = Vector3.Cross(forward, vector3).normalized;
		return Quaternion.LookRotation(forward, vector);
	}

	public void ShowAssistLines(bool value, bool isHorizontal)
	{
		RailSplineContainer orAddComponent = base.gameObject.GetOrAddComponent<RailSplineContainer>();
		UnityEngine.Splines.Spline spline = ((orAddComponent != null) ? orAddComponent.Spline : null);
		if (spline == null)
		{
			return;
		}
		ClearAssistLinesContainer();
		if (!value)
		{
			return;
		}
		List<RailEditorControlPoints> controlPointsOrdered = GetControlPointsOrdered();
		if (controlPointsOrdered == null || controlPointsOrdered.Count == 0)
		{
			return;
		}
		List<BezierKnot> list = new List<BezierKnot>(spline.Knots);
		int num = Mathf.Min(controlPointsOrdered.Count, list.Count);
		if (num == 0)
		{
			return;
		}
		List<Quaternion> list2 = BuildAssistFrameRotations(controlPointsOrdered, num, spline.Closed);
		RailSplineContainer orCreateAssistContainer = GetOrCreateAssistContainer();
		for (int i = (isHorizontal ? 2 : 0); i < 4; i++)
		{
			UnityEngine.Splines.Spline spline2 = new UnityEngine.Splines.Spline();
			GameObject gameObject = new GameObject("assistSpline");
			gameObject.transform.SetParent(orCreateAssistContainer.transform, worldPositionStays: false);
			List<Vector3> list3 = new List<Vector3>();
			List<Quaternion> list4 = new List<Quaternion>();
			for (int j = 0; j < num; j++)
			{
				RailEditorControlPoints railEditorControlPoints = controlPointsOrdered.get_Item(j);
				float num2 = ((railEditorControlPoints.radius > 0f) ? railEditorControlPoints.radius : radius);
				Quaternion quaternion2 = list2.get_Item(j);
				Vector3 vector = quaternion2 * Vector3.up;
				Vector3 vector2 = quaternion2 * Vector3.right;
				Vector3 vector3 = i switch
				{
					0 => vector, 
					1 => -vector, 
					2 => vector2, 
					_ => -vector2, 
				};
				BezierKnot item = new BezierKnot
				{
					Position = railEditorControlPoints.transform.localPosition + num2 * vector3,
					Rotation = quaternion2,
					TangentIn = list.get_Item(j).TangentIn,
					TangentOut = list.get_Item(j).TangentOut
				};
				spline2.Add(item, spline.GetTangentMode(j));
				list3.Add(railEditorControlPoints.transform.localPosition + num2 * vector3);
				list4.Add(quaternion2);
			}
			spline2.Closed = spline.Closed;
			orCreateAssistContainer.AddSpline(spline2);
			m_AssistLines.Add(spline2);
			UpdateLineRenderer(gameObject, list3, list4, spline2.Closed);
		}
	}

	private List<RailEditorControlPoints> GetControlPointsOrdered()
	{
		List<(int, RailEditorControlPoints)> list = new List<(int, RailEditorControlPoints)>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!(child == null))
			{
				RailEditorControlPoints component = child.GetComponent<RailEditorControlPoints>();
				if (!(component == null) && int.TryParse(child.name, out var result))
				{
					list.Add((result, component));
				}
			}
		}
		list.Sort(((int id, RailEditorControlPoints cp) a, (int id, RailEditorControlPoints cp) b) => a.id.CompareTo(b.id));
		List<RailEditorControlPoints> list2 = new List<RailEditorControlPoints>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			list2.Add(list.get_Item(num).Item2);
		}
		return list2;
	}

	public void OnAfterDeserialize()
	{
	}

	public void ParseData(Rail config)
	{
		transform.SetLocalPositionAndRotation(config.relatedPosition, config.relatedRotation);
		GenerateControlPoints(config.controlPoints);
		GenerateSpline(config.controlPoints, config.isClosed);
		id = config.ID;
		speed = config.speed;
		mainRailId = config.mainRailId;
		radius = config.radius;
		description = config.description;
		effectPath = config.effectPath;
		mark = config.mark;
		m_Data = config;
	}

	public void GenerateControlPoints(List<ControlPoint> controlPoints)
	{
		foreach (ControlPoint controlPoint in controlPoints)
		{
			RailEditorControlPoints railEditorControlPoints = transform.CreateChild(controlPoint.ID.ToString()).AddComponent(typeof(RailEditorControlPoints)) as RailEditorControlPoints;
			railEditorControlPoints.ParseData(controlPoint);
			m_ControlPoints.Add(railEditorControlPoints);
		}
	}

	public void GenerateSpline(List<ControlPoint> controlPoints, bool isClosed)
	{
		List<BezierKnot> list = new List<BezierKnot>();
		foreach (ControlPoint controlPoint in controlPoints)
		{
			list.Add(new BezierKnot
			{
				Position = controlPoint.relatedPosition,
				Rotation = controlPoint.relatedRotation,
				TangentIn = controlPoint.tangentIn,
				TangentOut = controlPoint.tangentOut
			});
		}
		gameObject.GetOrAddComponent<RailSplineContainer>().Spline = new UnityEngine.Splines.Spline(list, isClosed);
		RequestVisualRefresh();
	}

	public void UpdateLineRenderer()
	{
		RailLineRenderer orAddComponent = gameObject.GetOrAddComponent<RailLineRenderer>();
		List<RailEditorControlPoints> controlPointsOrdered = GetControlPointsOrdered();
		List<Vector3> list = new List<Vector3>();
		List<Quaternion> list2 = new List<Quaternion>();
		foreach (RailEditorControlPoints item in controlPointsOrdered)
		{
			list.Add(item.transform.localPosition);
			list2.Add(item.transform.localRotation);
		}
		orAddComponent.controlPoints = list;
		orAddComponent.rotationList = list2;
		orAddComponent.isClosed = isClosed;
		orAddComponent.UpdateLine();
	}

	public void UpdateLineRenderer(GameObject go, List<Vector3> pointList, List<Quaternion> rotationList, bool isClosed)
	{
		RailLineRenderer orAddComponent = go.GetOrAddComponent<RailLineRenderer>();
		orAddComponent.controlPoints = pointList;
		orAddComponent.rotationList = rotationList;
		orAddComponent.isClosed = isClosed;
		orAddComponent.UpdateLine();
	}

	public void DeleteControlPoints(List<RailEditorControlPoints> controlPointsToDelete)
	{
		if (controlPointsToDelete == null || controlPointsToDelete.Count == 0)
		{
			return;
		}
		HashSet<RailEditorControlPoints> hashSet = new HashSet<RailEditorControlPoints>();
		foreach (RailEditorControlPoints item3 in controlPointsToDelete)
		{
			if (!(item3 == null) && !(item3.transform == null) && !(item3.transform.parent != transform))
			{
				hashSet.Add(item3);
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (RailEditorControlPoints item4 in hashSet)
		{
			if (item4 != null && int.TryParse(item4.gameObject.name, out var result))
			{
				list.Add(result);
			}
		}
		list.Sort();
		for (int num = list.Count - 1; num > 0; num--)
		{
			if (list.get_Item(num) == list.get_Item(num - 1))
			{
				list.RemoveAt(num);
			}
		}
		foreach (RailEditorControlPoints item5 in hashSet)
		{
			if (item5 != null)
			{
				UnityEngine.Object.Destroy(item5.gameObject);
			}
		}
		RailSplineContainer component = GetComponent<RailSplineContainer>();
		UnityEngine.Splines.Spline spline = ((component != null) ? component.Spline : null);
		if (spline != null && list.Count > 0)
		{
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				int num3 = list.get_Item(num2);
				if (num3 >= 0 && num3 < spline.Count)
				{
					spline.RemoveAt(num3);
				}
			}
		}
		List<(RailEditorControlPoints, int, int)> list2 = new List<(RailEditorControlPoints, int, int)>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child == null)
			{
				continue;
			}
			RailEditorControlPoints component2 = child.GetComponent<RailEditorControlPoints>();
			if (!(component2 == null) && int.TryParse(child.name, out var result2))
			{
				int num4 = CountDeletedLessThan(list, result2);
				int num5 = result2 - num4;
				if (num5 != result2)
				{
					list2.Add((component2, result2, num5));
				}
			}
		}
		foreach (var item6 in list2)
		{
			item6.Item1.gameObject.name = $"__tmp__{item6.Item1.gameObject.GetInstanceID()}";
		}
		list2.Sort(((RailEditorControlPoints cp, int oldId, int newId) a, (RailEditorControlPoints cp, int oldId, int newId) b) => a.newId.CompareTo(b.newId));
		foreach (var item7 in list2)
		{
			if (!(item7.Item1 == null))
			{
				GameObject gameObject = item7.Item1.gameObject;
				int item = item7.Item3;
				gameObject.name = item.ToString();
				item7.Item1.transform.SetSiblingIndex(item7.Item3);
			}
		}
		m_ControlPoints.Clear();
		List<(RailEditorControlPoints, int)> list3 = new List<(RailEditorControlPoints, int)>();
		for (int num6 = 0; num6 < transform.childCount; num6++)
		{
			Transform child2 = transform.GetChild(num6);
			if (!(child2 == null))
			{
				RailEditorControlPoints component3 = child2.GetComponent<RailEditorControlPoints>();
				if (!(component3 == null) && int.TryParse(child2.name, out var result3))
				{
					list3.Add((component3, result3));
				}
			}
		}
		list3.Sort(((RailEditorControlPoints cp, int id) a, (RailEditorControlPoints cp, int id) b) => a.id.CompareTo(b.id));
		foreach (var item8 in list3)
		{
			RailEditorControlPoints item2 = item8.Item1;
			m_ControlPoints.Add(item2);
		}
		RequestVisualRefresh();
	}

	private static int CountDeletedLessThan(List<int> sortedDeletedIds, int value)
	{
		if (sortedDeletedIds == null || sortedDeletedIds.Count == 0)
		{
			return 0;
		}
		int num = sortedDeletedIds.BinarySearch(value);
		if (num < 0)
		{
			return ~num;
		}
		return num;
	}

	public bool Contains(RailEditorControlPoints cp)
	{
		if (cp != null && cp.transform != null)
		{
			return cp.transform.IsChildOf(transform);
		}
		return false;
	}

	public void InsertControlPoint(ControlPoint controlPointConfig)
	{
		List<(RailEditorControlPoints, int)> list = new List<(RailEditorControlPoints, int)>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (!(child == null))
			{
				RailEditorControlPoints component = child.GetComponent<RailEditorControlPoints>();
				if (!(component == null) && int.TryParse(child.name, out var result))
				{
					list.Add((component, result));
				}
			}
		}
		list.Sort(((RailEditorControlPoints cp, int id) a, (RailEditorControlPoints cp, int id) b) => a.id.CompareTo(b.id));
		if (list.Count == 0)
		{
			Rail rail = RailConfig.CreateDefaultRailGroup().rails.get_Item(0);
			transform.ClearChildren();
			m_ControlPoints.Clear();
			GenerateControlPoints(rail.controlPoints);
			GenerateSpline(rail.controlPoints, rail.isClosed);
			RequestVisualRefresh();
			return;
		}
		if (controlPointConfig == null)
		{
			controlPointConfig = RailConfig.CreateDefaultRailGroup().rails.get_Item(0).controlPoints.get_Item(0);
		}
		int num = Mathf.Clamp(controlPointConfig.ID, 0, list.Count);
		GameObject gameObject = transform.CreateChild("__new__cp__");
		gameObject.gameObject.AddComponent<RailEditorControlPoints>().ParseData(controlPointConfig);
		RailSplineContainer orAddComponent = base.gameObject.GetOrAddComponent<RailSplineContainer>();
		UnityEngine.Splines.Spline spline = orAddComponent.Spline;
		if (spline == null)
		{
			UnityEngine.Splines.Spline spline2 = (orAddComponent.Spline = new UnityEngine.Splines.Spline());
			spline = spline2;
		}
		BezierKnot knot = new BezierKnot
		{
			Position = controlPointConfig.relatedPosition,
			Rotation = controlPointConfig.relatedRotation
		};
		if (num >= 0 && num <= spline.Count)
		{
			spline.Insert(num, knot);
		}
		for (int num2 = list.Count - 1; num2 >= 0; num2--)
		{
			var (railEditorControlPoints, num3) = list.get_Item(num2);
			if (!(railEditorControlPoints == null) && num3 >= num)
			{
				int siblingIndex = num3 + 1;
				railEditorControlPoints.gameObject.name = siblingIndex.ToString();
				railEditorControlPoints.transform.SetSiblingIndex(siblingIndex);
			}
		}
		gameObject.gameObject.name = num.ToString();
		gameObject.transform.SetSiblingIndex(num);
		m_ControlPoints.Clear();
		List<(RailEditorControlPoints, int)> list2 = new List<(RailEditorControlPoints, int)>();
		for (int num4 = 0; num4 < transform.childCount; num4++)
		{
			Transform child2 = transform.GetChild(num4);
			if (!(child2 == null))
			{
				RailEditorControlPoints component2 = child2.GetComponent<RailEditorControlPoints>();
				if (!(component2 == null) && int.TryParse(child2.name, out var result2))
				{
					list2.Add((component2, result2));
				}
			}
		}
		list2.Sort(((RailEditorControlPoints cp, int id) a, (RailEditorControlPoints cp, int id) b) => a.id.CompareTo(b.id));
		foreach (var item2 in list2)
		{
			RailEditorControlPoints item = item2.Item1;
			m_ControlPoints.Add(item);
		}
		RequestVisualRefresh();
	}

	public List<RailGeneratedObjectConfig> GetObjectConfigs()
	{
		if (m_ObjectConfigs == null)
		{
			return new List<RailGeneratedObjectConfig>();
		}
		return new List<RailGeneratedObjectConfig>(m_ObjectConfigs);
	}

	public List<RailPlayableDisplayConfig> GetRailPlayableDisplayConfigs()
	{
		if (m_DisplayConfig == null)
		{
			return new List<RailPlayableDisplayConfig>();
		}
		return new List<RailPlayableDisplayConfig>(m_DisplayConfig);
	}

	public void ApplyEditorData(RailEditorData editorData)
	{
		if (editorData == null)
		{
			return;
		}
		showAssistLine = editorData.showAssistLine;
		m_Mode = editorData.railRangeMode;
		if (editorData.showGenerateObjects)
		{
			Array values = Enum.GetValues(typeof(RailGeneratedObjectType));
			m_ShowGenerateObjectTypes = new List<RailGeneratedObjectType>(values.Length);
			foreach (RailGeneratedObjectType item in values)
			{
				m_ShowGenerateObjectTypes.Add(item);
			}
			ShowGenerateObjects(m_ShowGenerateObjectTypes.ToArray());
		}
		else
		{
			m_ShowGenerateObjectTypes.Clear();
			ShowGenerateObjects();
		}
		if (editorData.objectConfigs != null)
		{
			m_ObjectConfigs = new List<RailGeneratedObjectConfig>(editorData.objectConfigs);
		}
		if (editorData.playableDisplayConfigs != null)
		{
			m_DisplayConfig = new List<RailPlayableDisplayConfig>(editorData.playableDisplayConfigs);
		}
		RequestVisualRefresh();
	}
}
