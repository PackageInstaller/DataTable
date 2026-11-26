using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DrawDebugTools : MonoBehaviour
{
	private static DrawDebugTools instance;

	[Header("Settings")]
	[Tooltip("Settings file used to change some parameters")]
	public DDTSettings m_DDTSettings;

	private List<BatchedLine> m_BatchedLines;

	private GameObject m_LinesMeshGameObject;

	private List<DebugBillboard> m_DebugBillboardsList;

	private MaterialPropertyBlock m_QuadMatPropertyBlock;

	private GameObject m_QuadsMeshGameObject;

	private Material m_LineMaterial;

	private Material m_QuadMaterial;

	private List<DebugText> m_DebugTextesList;

	private GameObject m_3DTextesParent;

	private GameObject m_3DTextePrefab;

	private List<Text> m_3DTextesList;

	private GameObject m_DebugCameraPrefab;

	private DDTCamera m_DebugCamera;

	private List<Camera> m_GameCamerasList;

	private bool m_IsCursorVisible;

	private CursorLockMode m_CursorLockMode;

	private GameObject m_MainCamera;

	private bool m_DebugCameraIsActive;

	private List<DebugFloatGraph> m_FloatGraphsList;

	private int m_FloatGraphSamplesCount = 20;

	private List<DebugLogMessage> m_LogMessagesList;

	private GameObject m_DDTCanvasPrefab;

	private DDTCanvas m_DDTCanvas;

	public static DrawDebugTools Instance
	{
		get
		{
			if (instance == null)
			{
				instance = UnityEngine.Object.FindObjectOfType<DrawDebugTools>();
				if (instance == null)
				{
					MJLog.LogError("Please place the prefab [DrawDebugTools] in the scene before calling drawing functions !");
				}
			}
			return instance;
		}
		set
		{
			instance = value;
		}
	}

	public DDTCamera DebugCamera
	{
		get
		{
			return m_DebugCamera;
		}
		set
		{
			m_DebugCamera = value;
		}
	}

	public GameObject MainCamera
	{
		get
		{
			return m_MainCamera;
		}
		set
		{
			m_MainCamera = value;
		}
	}

	public bool DebugCameraIsActive
	{
		get
		{
			return m_DebugCameraIsActive;
		}
		set
		{
			m_DebugCameraIsActive = value;
		}
	}

	private void Awake()
	{
		if (UnityEngine.Object.FindObjectsOfType<DrawDebugTools>().Length > 1)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		instance = this;
		if (m_DDTSettings == null)
		{
			m_DDTSettings = new DDTSettings();
		}
		m_BatchedLines = new List<BatchedLine>();
		m_DebugTextesList = new List<DebugText>();
		m_3DTextesList = new List<Text>();
		m_3DTextePrefab = m_DDTSettings.TextPrefab;
		m_FloatGraphsList = new List<DebugFloatGraph>();
		m_DebugBillboardsList = new List<DebugBillboard>();
		m_QuadMatPropertyBlock = new MaterialPropertyBlock();
		m_DebugCameraPrefab = m_DDTSettings.CameraPrefab;
		m_GameCamerasList = new List<Camera>();
		m_LogMessagesList = new List<DebugLogMessage>();
		m_DDTCanvasPrefab = m_DDTSettings.CanvasPrefab;
	}

	private void Start()
	{
		InitializeMaterials();
	}

	private void InitializeMaterials()
	{
		if (!m_LineMaterial)
		{
			m_LineMaterial = m_DDTSettings.LineMaterial;
		}
		if (!m_QuadMaterial)
		{
			m_QuadMaterial = m_DDTSettings.QuadMaterial;
		}
	}

	public void OnUpdate(float deltaTime)
	{
		HandleDrawingListOfLines(deltaTime);
		HandleDrawingListOfTextes(deltaTime);
		HandleListOfLogMessagesList(deltaTime);
		HandleDrawingListOfFloatGraphs(deltaTime);
	}

	private void HandleDebugCamera(float deltaTime)
	{
		if (Input.GetKeyDown(KeyCode.F9))
		{
			ToggleDebugCamera();
		}
		if (!m_DebugCameraIsActive)
		{
			return;
		}
		if (Physics.Raycast(m_DebugCamera.transform.position, m_DebugCamera.transform.forward, out var hitInfo, 1000f))
		{
			DrawLine(hitInfo.point, hitInfo.point + hitInfo.normal, m_DDTSettings.m_DebugNormalVectColor);
		}
		foreach (Camera gameCameras in m_GameCamerasList)
		{
			DrawCamera(gameCameras, m_DDTSettings.m_MainCamShapeColor);
		}
		m_DDTCanvas.UpdateDebugCamera(hitInfo);
	}

	public void ToggleDebugCamera()
	{
		m_GameCamerasList.Clear();
		m_GameCamerasList = UnityEngine.Object.FindObjectsOfType<Camera>().ToList();
		if (m_DebugCameraIsActive)
		{
			m_DebugCamera.gameObject.SetActive(value: false);
			m_DebugCameraIsActive = false;
			if ((bool)m_DDTCanvas && (bool)m_DDTCanvas.DebugCameraInfos)
			{
				m_DDTCanvas.DebugCameraInfos.gameObject.SetActive(value: false);
			}
			CameraManager.SetCursor(m_IsCursorVisible);
			return;
		}
		if (m_DebugCamera == null)
		{
			m_DebugCamera = UnityEngine.Object.Instantiate(m_DebugCameraPrefab).GetComponent<DDTCamera>();
			m_DebugCamera.transform.SetParent(transform);
		}
		else
		{
			m_DebugCamera.gameObject.SetActive(value: true);
		}
		m_MainCamera = Camera.main.gameObject;
		if ((bool)m_MainCamera)
		{
			m_DebugCamera.transform.position = m_MainCamera.transform.position;
			m_DebugCamera.transform.rotation = m_MainCamera.transform.rotation;
			m_DebugCamera.GetComponent<Camera>().clearFlags = m_MainCamera.GetComponent<Camera>().clearFlags;
			m_DebugCamera.GetComponent<Camera>().backgroundColor = m_MainCamera.GetComponent<Camera>().backgroundColor;
			m_DebugCamera.GetComponent<Camera>().fieldOfView = m_MainCamera.GetComponent<Camera>().fieldOfView;
			m_DebugCamera.InitializeCamRotation();
		}
		else
		{
			MJLog.LogError("Main camera object doesn't exist!");
		}
		m_IsCursorVisible = Cursor.visible;
		m_CursorLockMode = Cursor.lockState;
		CameraManager.SetCursor(isShow: true);
		m_DebugCameraIsActive = true;
		if (m_DDTSettings.m_IsDebugCamFreezeTime)
		{
			Time.timeScale = 0f;
		}
	}

	public static void DrawSphere(Vector3 Center, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			DrawSphere(Center, Quaternion.identity, Radius, Segments, Color, LifeTime);
		}
	}

	public static void DrawSphere(Vector3 Center, Quaternion Rotation, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		if (Instance == null)
		{
			return;
		}
		Segments = Mathf.Max(Segments, 4);
		Segments = (int)Mathf.Round((float)Segments / 4f) * 4;
		float num = MathF.PI * 2f / (float)Segments;
		List<BatchedLine> list = new List<BatchedLine>();
		for (int i = 0; i < Segments; i++)
		{
			float num2 = num;
			float num3 = num * (float)i;
			float x = Mathf.Sin(num2) * Mathf.Cos(num3);
			float y = Mathf.Cos(num2);
			float z = Mathf.Sin(num2) * Mathf.Sin(num3);
			for (int j = 0; j < Segments; j++)
			{
				float num4 = Mathf.Sin(num2) * Mathf.Cos(num3);
				float num5 = Mathf.Cos(num2);
				float num6 = Mathf.Sin(num2) * Mathf.Sin(num3);
				float x2 = Mathf.Sin(num2) * Mathf.Cos(num3 + num);
				float y2 = Mathf.Cos(num2);
				float z2 = Mathf.Sin(num2) * Mathf.Sin(num3 + num);
				Vector3 inStart = new Vector3(x, y, z) * Radius + Center;
				Vector3 vector = new Vector3(num4, num5, num6) * Radius + Center;
				Vector3 inEnd = new Vector3(x2, y2, z2) * Radius + Center;
				list.Add(new BatchedLine(inStart, vector, Center, Rotation, Color, LifeTime));
				list.Add(new BatchedLine(vector, inEnd, Center, Rotation, Color, LifeTime));
				x = num4;
				y = num5;
				z = num6;
				num2 += num;
			}
		}
		Instance.AddRangeLine(list);
	}

	public static void DrawLine(Vector3 LineStart, Vector3 LineEnd, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Instance.AddLine(new BatchedLine(LineStart, LineEnd, Vector3.zero, Quaternion.identity, Color, LifeTime));
		}
	}

	public static void DrawBezier(Vector3 LineStart, Vector3 ControlPoint, Vector3 LineEnd, Color color, int numberOfPoints = 20, float LifeTime = 0f)
	{
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < numberOfPoints; i++)
		{
			float num = (float)i / ((float)numberOfPoints - 1f);
			Vector3 vector2 = (1f - num) * (1f - num) * LineStart + 2f * (1f - num) * num * ControlPoint + num * num * LineEnd;
			if (vector != Vector3.zero)
			{
				Instance.AddLine(new BatchedLine(vector, vector2, Vector3.zero, Quaternion.identity, color, LifeTime));
			}
			vector = vector2;
		}
	}

	public static void DrawPoint(Vector3 Position, float Size, Color Color, float LifeTime = 0f)
	{
		InternalDrawLine(Position + new Vector3((0f - Size) / 2f, 0f, 0f), Position + new Vector3(Size / 2f, 0f, 0f), Position, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(Position + new Vector3(0f, (0f - Size) / 2f, 0f), Position + new Vector3(0f, Size / 2f, 0f), Position, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(Position + new Vector3(0f, 0f, (0f - Size) / 2f), Position + new Vector3(0f, 0f, Size / 2f), Position, Quaternion.identity, Color, LifeTime);
	}

	public static void DrawDirectionalArrow(Vector3 ArrowStart, Vector3 ArrowEnd, float ArrowSize, Color Color, float LifeTime = 0f)
	{
		InternalDrawLine(ArrowStart, ArrowEnd, ArrowStart, Quaternion.identity, Color, LifeTime);
		Vector3 normalized = (ArrowEnd - ArrowStart).normalized;
		Vector3 vector = Vector3.Cross(Vector3.up, normalized);
		InternalDrawLine(ArrowEnd, ArrowEnd + (vector - normalized.normalized) * ArrowSize, ArrowStart, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(ArrowEnd, ArrowEnd + (-vector - normalized.normalized) * ArrowSize, ArrowStart, Quaternion.identity, Color, LifeTime);
	}

	public static void DrawBox(Vector3 Center, Quaternion Rotation, Vector3 Size, Color Color, float LifeTime = 0f)
	{
		InternalDrawLine(Center + new Vector3(Size.x, Size.y, Size.z) / 2f, Center + new Vector3(Size.x, 0f - Size.y, Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(Size.x, 0f - Size.y, Size.z) / 2f, Center + new Vector3(0f - Size.x, 0f - Size.y, Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, 0f - Size.y, Size.z) / 2f, Center + new Vector3(0f - Size.x, Size.y, Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, Size.y, Size.z) / 2f, Center + new Vector3(Size.x, Size.y, Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(Size.x, Size.y, 0f - Size.z) / 2f, Center + new Vector3(Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center + new Vector3(0f - Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center + new Vector3(0f - Size.x, Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, Size.y, 0f - Size.z) / 2f, Center + new Vector3(Size.x, Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(Size.x, Size.y, Size.z) / 2f, Center + new Vector3(Size.x, Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(Size.x, 0f - Size.y, Size.z) / 2f, Center + new Vector3(Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, 0f - Size.y, Size.z) / 2f, Center + new Vector3(0f - Size.x, 0f - Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
		InternalDrawLine(Center + new Vector3(0f - Size.x, Size.y, Size.z) / 2f, Center + new Vector3(0f - Size.x, Size.y, 0f - Size.z) / 2f, Center, Rotation, Color, LifeTime);
	}

	public static void DrawCircle(Vector3 Center, Quaternion Rotation, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		Segments = Mathf.Max(Segments, 4);
		Segments = (int)Mathf.Round((float)Segments / 4f) * 4;
		float num = MathF.PI * 2f / (float)Segments;
		float num2 = 0f;
		for (int i = 0; i < Segments; i++)
		{
			Vector3 lineStart = Center + Radius * new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
			num2 += num;
			Vector3 lineEnd = Center + Radius * new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
			InternalDrawLine(lineStart, lineEnd, Center, Rotation, Color, LifeTime);
		}
	}

	public static void DrawWireArc(Vector3 Center, Quaternion Rotation, float angle, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		float num = angle / (float)(Segments - 1);
		float num2 = (0f - angle) / 2f;
		Vector3 axis = Rotation * Vector3.up;
		Vector3 vector = Rotation * Vector3.forward;
		for (int i = 0; i < Segments; i++)
		{
			Vector3 vector2 = Quaternion.AngleAxis(num2, axis) * vector;
			num2 += num;
			Vector3 vector3 = Quaternion.AngleAxis(num2, axis) * vector;
			Vector3 lineStart = Center + vector2.normalized * Radius;
			Vector3 lineEnd = Center + vector3.normalized * Radius;
			DrawLine(lineStart, lineEnd, Color, LifeTime);
		}
	}

	public static void DrawCircle(Vector3 Center, float Radius, int Segments, Color Color, EDrawPlaneAxis DrawPlaneAxis = EDrawPlaneAxis.XZ, float LifeTime = 0f)
	{
		Segments = Mathf.Max(Segments, 4);
		Segments = (int)Mathf.Round((float)Segments / 4f) * 4;
		float num = MathF.PI * 2f / (float)Segments;
		float num2 = 0f;
		switch (DrawPlaneAxis)
		{
		case EDrawPlaneAxis.XZ:
		{
			for (int j = 0; j < Segments; j++)
			{
				Vector3 lineStart2 = Center + Radius * new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
				num2 += num;
				Vector3 lineEnd2 = Center + Radius * new Vector3(Mathf.Cos(num2), 0f, Mathf.Sin(num2));
				InternalDrawLine(lineStart2, lineEnd2, Center, Quaternion.identity, Color, LifeTime);
			}
			break;
		}
		case EDrawPlaneAxis.XY:
		{
			for (int k = 0; k < Segments; k++)
			{
				Vector3 lineStart3 = Center + Radius * new Vector3(0f, Mathf.Sin(num2), Mathf.Cos(num2));
				num2 += num;
				Vector3 lineEnd3 = Center + Radius * new Vector3(0f, Mathf.Sin(num2), Mathf.Cos(num2));
				InternalDrawLine(lineStart3, lineEnd3, Center, Quaternion.identity, Color, LifeTime);
			}
			break;
		}
		case EDrawPlaneAxis.YZ:
		{
			for (int i = 0; i < Segments; i++)
			{
				Vector3 lineStart = Center + Radius * new Vector3(Mathf.Cos(num2), Mathf.Sin(num2));
				num2 += num;
				Vector3 lineEnd = Center + Radius * new Vector3(Mathf.Cos(num2), Mathf.Sin(num2));
				InternalDrawLine(lineStart, lineEnd, Center, Quaternion.identity, Color, LifeTime);
			}
			break;
		}
		}
	}

	public static void Draw3DCoordinates(Vector3 Position, Quaternion Rotation, float Scale, float LifeTime = 0f)
	{
		InternalDrawLine(Position, Position + new Vector3(Scale, 0f, 0f), Position, Rotation, Color.red, LifeTime);
		InternalDrawLine(Position, Position + new Vector3(0f, Scale, 0f), Position, Rotation, Color.green, LifeTime);
		InternalDrawLine(Position, Position + new Vector3(0f, 0f, Scale), Position, Rotation, Color.blue, LifeTime);
	}

	public static void DrawCylinder(Vector3 Start, Vector3 End, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		Vector3 center = (Start + End) / 2f;
		InternalDrawCylinder(Start, End, Quaternion.identity, center, Radius, Segments, Color, LifeTime);
	}

	public static void DrawCone(Vector3 Position, Vector3 Direction, float Length, float AngleWidth, float AngleHeight, int Segments, Color Color, float LifeTime = 0f)
	{
		Segments = Mathf.Max(Segments, 4);
		float num = 0.001f;
		float num2 = Mathf.Clamp(AngleHeight * (MathF.PI / 180f), num, MathF.PI - num);
		float num3 = Mathf.Clamp(AngleWidth * (MathF.PI / 180f), num, MathF.PI - num);
		float num4 = Mathf.Sin(0.5f * num2);
		float num5 = Mathf.Sin(0.5f * num3);
		float num6 = num4 * num4;
		float num7 = num5 * num5;
		Mathf.Tan(0.5f * num2);
		Mathf.Tan(0.5f * num3);
		Vector3[] array = new Vector3[Segments];
		for (int i = 0; i < Segments; i++)
		{
			float num8 = (float)i / (float)Segments;
			float f = MathF.PI * 2f * num8;
			float f2 = Mathf.Atan2(Mathf.Sin(f) * num5, Mathf.Cos(f) * num4);
			float num9 = Mathf.Sin(f2);
			float num10 = Mathf.Cos(f2);
			float num11 = num9 * num9;
			float num12 = num10 * num10;
			float num13 = num6 * num7 / (num6 * num11 + num7 * num12);
			float num14 = Mathf.Sqrt(num13);
			float num15 = Mathf.Sqrt(1f - num13);
			float num16 = num14 * num10;
			float num17 = num14 * num9;
			array[i].x = 1f - 2f * num13;
			array[i].y = 2f * num15 * num16;
			array[i].z = 2f * num15 * num17;
		}
		Vector3 vector = Quaternion.LookRotation(Direction.normalized, Vector3.up).eulerAngles - new Vector3(0f, 90f, 0f);
		Quaternion q = Quaternion.Euler(new Vector3(vector.z, vector.y, 0f - vector.x));
		Matrix4x4 matrix4x = Matrix4x4.TRS(Position, q, Vector3.one * Length);
		Vector3 vector2 = Vector3.zero;
		Vector3 lineStart = Vector3.zero;
		Vector3 lineEnd = Vector3.zero;
		for (int j = 0; j < Segments; j++)
		{
			vector2 = matrix4x.MultiplyPoint(array[j]);
			DrawLine(Position, vector2, Color, LifeTime);
			if (j == 0)
			{
				lineEnd = vector2;
			}
			else
			{
				DrawLine(lineStart, vector2, Color, LifeTime);
			}
			lineStart = vector2;
		}
		DrawLine(vector2, lineEnd, Color, LifeTime);
	}

	public static void DrawString3D(Vector3 Position, Quaternion Rotation, string Text, TextAnchor Anchor, Color TextColor, float TextSize = 1f, float LifeTime = 0f)
	{
		InternalAddDebugText(Text, Anchor, Position, Rotation, TextColor, TextSize, LifeTime);
	}

	public static void DrawString3D(Vector3 Position, string Text, TextAnchor Anchor, Color TextColor, float TextSize = 1f, float LifeTime = 0f)
	{
		InternalAddDebugText(Text, Anchor, Position, Quaternion.LookRotation((Camera.main.transform.position - Position).normalized), TextColor, TextSize, LifeTime);
	}

	public static void DrawFrustum(Camera Camera, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Plane[] array = (Instance.DebugCameraIsActive ? GeometryUtility.CalculateFrustumPlanes(Instance.MainCamera.GetComponent<Camera>()) : GeometryUtility.CalculateFrustumPlanes(Camera));
			Vector3[] array2 = new Vector3[4];
			Vector3[] array3 = new Vector3[4];
			Plane plane = array[1];
			array[1] = array[2];
			array[2] = plane;
			for (int i = 0; i < 4; i++)
			{
				array2[i] = Instance.GetIntersectionPointOfPlanes(array[4], array[i], array[(i + 1) % 4]);
				array3[i] = Instance.GetIntersectionPointOfPlanes(array[5], array[i], array[(i + 1) % 4]);
			}
			for (int j = 0; j < 4; j++)
			{
				InternalDrawLine(array2[j], array2[(j + 1) % 4], Vector3.zero, Quaternion.identity, Color, LifeTime);
				InternalDrawLine(array3[j], array3[(j + 1) % 4], Vector3.zero, Quaternion.identity, Color, LifeTime);
				InternalDrawLine(array2[j], array3[j], Vector3.zero, Quaternion.identity, Color, LifeTime);
			}
		}
	}

	public static void DrawCapsule(Vector3 Center, float HalfHeight, float Radius, Quaternion Rotation, Color Color, float LifeTime = 0f)
	{
		int segments = 16;
		Matrix4x4 matrix4x = Matrix4x4.TRS(Vector3.zero, Rotation, Vector3.one);
		Vector3 vector = matrix4x.MultiplyVector(Vector3.right);
		Vector3 vector2 = matrix4x.MultiplyVector(Vector3.up);
		Vector3 vector3 = matrix4x.MultiplyVector(Vector3.forward);
		float num = Mathf.Max(HalfHeight - Radius, 0.1f);
		Vector3 vector4 = Center + num * vector2;
		Vector3 vector5 = Center - num * vector2;
		InternalDrawCapsuleCircle(vector4, vector, vector3, Color, Radius, segments, LifeTime);
		InternalDrawCapsuleCircle(vector5, vector, vector3, Color, Radius, segments, LifeTime);
		InternalDrawHalfCircle(vector4, vector, vector2, Color, Radius, segments, LifeTime);
		InternalDrawHalfCircle(vector4, vector3, vector2, Color, Radius, segments, LifeTime);
		InternalDrawHalfCircle(vector5, vector, -vector2, Color, Radius, segments, LifeTime);
		InternalDrawHalfCircle(vector5, vector3, -vector2, Color, Radius, segments, LifeTime);
		InternalDrawLine(vector4 + Radius * vector, vector5 + Radius * vector, Vector3.zero, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(vector4 - Radius * vector, vector5 - Radius * vector, Vector3.zero, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(vector4 + Radius * vector3, vector5 + Radius * vector3, Vector3.zero, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(vector4 - Radius * vector3, vector5 - Radius * vector3, Vector3.zero, Quaternion.identity, Color, LifeTime);
	}

	public static void DrawActiveCamera(Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Camera camera = Camera.main;
			if (Instance.DebugCameraIsActive)
			{
				camera = Instance.MainCamera.GetComponent<Camera>();
			}
			InternalDrawCamera(camera, Color, LifeTime);
		}
	}

	public static void DrawCamera(Camera Cam, Color Color, float LifeTime = 0f)
	{
		InternalDrawCamera(Cam, Color, LifeTime);
	}

	public static void DrawGrid(Vector3 Position, float GridSize, float CellSize, float LifeTime)
	{
		DrawGrid(Position, Vector3.up, GridSize, CellSize, LifeTime);
	}

	public static void DrawGrid(Vector3 Position, Vector3 Normal, float GridSize, float CellSize, float LifeTime = 0f)
	{
		if (Instance == null)
		{
			return;
		}
		Color color = new Color(0.8f, 0.8f, 0.8f, 1f);
		Color color2 = new Color(0.6f, 0.6f, 0.6f, 1f);
		float num = GridSize / 2f;
		Quaternion rotation = Quaternion.LookRotation(Normal);
		InternalDrawLine(new Vector3(Position.x - num, Position.y - num, Position.z), new Vector3(Position.x - num, Position.y + num, Position.z), Position, rotation, color, LifeTime);
		InternalDrawLine(new Vector3(Position.x - num, Position.y + num, Position.z), new Vector3(Position.x + num, Position.y + num, Position.z), Position, rotation, color, LifeTime);
		InternalDrawLine(new Vector3(Position.x + num, Position.y + num, Position.z), new Vector3(Position.x + num, Position.y - num, Position.z), Position, rotation, color, LifeTime);
		InternalDrawLine(new Vector3(Position.x + num, Position.y - num, Position.z), new Vector3(Position.x - num, Position.y - num, Position.z), Position, rotation, color, LifeTime);
		InternalDrawLine(new Vector3(Position.x - num, Position.y, Position.z), new Vector3(Position.x + num, Position.y, Position.z), Position, rotation, new Color(0.8f, 0.3f, 0.3f, 1f), LifeTime);
		InternalDrawLine(new Vector3(Position.x, Position.y - num, Position.z), new Vector3(Position.x, Position.y + num, Position.z), Position, rotation, new Color(0.3f, 0.3f, 0.8f, 1f), LifeTime);
		int num2 = (int)Mathf.Ceil(GridSize / CellSize / 2f) - 1;
		for (int i = -num2; i <= num2; i++)
		{
			if (i != 0)
			{
				Vector3 lineStart = new Vector3(Position.x + (float)i * CellSize, Position.y - num, Position.z);
				Vector3 lineEnd = new Vector3(Position.x + (float)i * CellSize, Position.y + num, Position.z);
				InternalDrawLine(lineStart, lineEnd, Position, rotation, color2, LifeTime);
				Vector3 lineStart2 = new Vector3(Position.x - num, Position.y + (float)i * CellSize, Position.z);
				lineEnd = new Vector3(Position.x + num, Position.y + (float)i * CellSize, Position.z);
				InternalDrawLine(lineStart2, lineEnd, Position, rotation, color2, LifeTime);
			}
		}
	}

	public static void DrawDistance(Vector3 Start, Vector3 End, Color Color, float TextSize = 1f, float LifeTime = 0f)
	{
		float num = Vector3.Distance(Start, End);
		Vector3 vector = (Start + End) / 2f;
		float num2 = 0.3f;
		InternalDrawLine(Start, End, vector, Quaternion.identity, Color, LifeTime);
		Vector3 vector2 = Vector3.Cross((End - Start).normalized, Vector3.up);
		InternalDrawLine(Start - vector2 * num2, Start + vector2 * num2, vector, Quaternion.identity, Color, LifeTime);
		InternalDrawLine(End - vector2 * num2, End + vector2 * num2, vector, Quaternion.identity, Color, LifeTime);
		DrawString3D(vector, Quaternion.LookRotation(Camera.main.transform.position - vector), num.ToString(".00"), TextAnchor.MiddleCenter, Color.white, TextSize, LifeTime);
	}

	public static void DrawRaycastHit(Vector3 Origin, Vector3 Direction, [DefaultValue("Mathf.Infinity")] float MaxDistance, RaycastHit HitInfos, float LifeTime = 0f)
	{
		if (HitInfos.collider != null)
		{
			DrawLine(Origin, Origin + Direction.normalized * HitInfos.distance, Color.red, LifeTime);
			DrawLine(HitInfos.point, HitInfos.point + Direction.normalized * (MaxDistance - HitInfos.distance), Color.cyan, LifeTime);
			DrawDirectionalArrow(HitInfos.point, HitInfos.point + HitInfos.normal * 2f, 0.2f, Color.red, LifeTime);
			DrawSphere(HitInfos.point, 0.2f, 8, Color.red, LifeTime);
			DrawString3D((Origin + HitInfos.point) / 2f, HitInfos.distance.ToString(".00"), TextAnchor.MiddleCenter, Color.white, 1f, LifeTime);
			InternalDrawCollider(HitInfos.collider, Color.yellow, LifeTime);
			DrawBounds(HitInfos.collider.bounds, Color.yellow, LifeTime);
		}
		else
		{
			DrawLine(Origin, Origin + Direction.normalized * MaxDistance, Color.cyan, LifeTime);
		}
	}

	public static void Log(string LogMessage, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Instance.m_LogMessagesList.Add(new DebugLogMessage(LogMessage, Color, LifeTime));
		}
	}

	public static void Log(string LogMessage, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Instance.m_LogMessagesList.Add(new DebugLogMessage(LogMessage, Color.white, LifeTime));
		}
	}

	public static void DrawFloatGraph(string UniqueGraphName, float FloatValueToDebug)
	{
		if (Instance == null)
		{
			return;
		}
		bool flag = false;
		float timeBeforeRemove = 2f;
		for (int i = 0; i < Instance.m_FloatGraphsList.Count; i++)
		{
			if (Instance.m_FloatGraphsList.get_Item(i).m_UniqueFloatName == UniqueGraphName)
			{
				flag = true;
				Instance.m_FloatGraphsList.get_Item(i).AddValue(FloatValueToDebug);
				break;
			}
		}
		if (!flag)
		{
			Instance.m_FloatGraphsList.Add(new DebugFloatGraph(UniqueGraphName, Instance.m_FloatGraphSamplesCount, 1f, AutoAdjustMinMaxRange: true, timeBeforeRemove));
		}
	}

	public static void DrawObjectColliders(GameObject Object, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Collider[] componentsInChildren = Object.GetComponentsInChildren<Collider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				InternalDrawCollider(componentsInChildren[i], Color, LifeTime);
			}
		}
	}

	public static void DrawBounds(Bounds InBounds, Color Color, float LifeTime = 0f)
	{
		DrawBox(InBounds.center, Quaternion.identity, InBounds.size, Color, LifeTime);
	}

	public static void AddBillboardToDrawList(DebugBillboard Billboard)
	{
		if (!(Instance == null) && (Instance.m_DebugBillboardsList.Count == 0 || !Instance.m_DebugBillboardsList.Contains(Billboard)))
		{
			Instance.m_DebugBillboardsList.Add(Billboard);
		}
	}

	public static void RemoveBillboardFromList(DebugBillboard Billboard)
	{
		if (!(Instance == null) && Instance.m_DebugBillboardsList.Count > 0)
		{
			Instance.m_DebugBillboardsList.Remove(Billboard);
		}
	}

	private static void InternalDrawCollider(Collider ColliderItem, Color Color, float LifeTime = 0f)
	{
		if (ColliderItem.GetType() == typeof(BoxCollider))
		{
			BoxCollider boxCollider = (BoxCollider)ColliderItem;
			Vector3 vector = Vector3.one;
			if (ColliderItem.transform.parent != null)
			{
				vector = ColliderItem.transform.parent.localScale;
			}
			Vector3 center = ColliderItem.transform.position + ColliderItem.transform.right * boxCollider.center.x * vector.x + ColliderItem.transform.forward * boxCollider.center.z * vector.z + ColliderItem.transform.up * boxCollider.center.y * vector.y;
			float x = boxCollider.size.x * boxCollider.transform.localScale.x * vector.x;
			float y = boxCollider.size.y * boxCollider.transform.localScale.y * vector.y;
			float z = boxCollider.size.z * boxCollider.transform.localScale.z * vector.z;
			DrawBox(Size: new Vector3(x, y, z), Center: center, Rotation: ColliderItem.transform.rotation, Color: Color, LifeTime: LifeTime);
		}
		if (ColliderItem.GetType() == typeof(SphereCollider))
		{
			SphereCollider sphereCollider = (SphereCollider)ColliderItem;
			Vector3 vector2 = Vector3.one;
			if (ColliderItem.transform.parent != null)
			{
				vector2 = ColliderItem.transform.parent.localScale;
			}
			DrawSphere(ColliderItem.transform.position + ColliderItem.transform.right * sphereCollider.center.x * vector2.x + ColliderItem.transform.forward * sphereCollider.center.z * vector2.z + ColliderItem.transform.up * sphereCollider.center.y * vector2.y, Radius: sphereCollider.bounds.extents.x, Rotation: ColliderItem.transform.rotation, Segments: 8, Color: Color, LifeTime: LifeTime);
		}
		if (ColliderItem.GetType() == typeof(CapsuleCollider))
		{
			CapsuleCollider capsuleCollider = (CapsuleCollider)ColliderItem;
			Vector3 vector3 = Vector3.one;
			if (ColliderItem.transform.parent != null)
			{
				vector3 = ColliderItem.transform.parent.localScale;
			}
			Vector3 center2 = ColliderItem.transform.position + ColliderItem.transform.right * capsuleCollider.center.x * vector3.x + ColliderItem.transform.forward * capsuleCollider.center.z * vector3.z + ColliderItem.transform.up * capsuleCollider.center.y * vector3.y;
			float radius = capsuleCollider.radius * ColliderItem.transform.lossyScale.x;
			float halfHeight = capsuleCollider.height * 0.5f * ColliderItem.transform.lossyScale.y;
			DrawCapsule(center2, halfHeight, radius, ColliderItem.transform.rotation, Color, LifeTime);
		}
	}

	private static void InternalDrawLine(Vector3 LineStart, Vector3 LineEnd, Vector3 Center, Quaternion Rotation, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Instance.AddLine(new BatchedLine(LineStart, LineEnd, Center, Rotation, Color, LifeTime));
		}
	}

	private static void InternalDrawCapsuleCircle(Vector3 Base, Vector3 X, Vector3 Z, Color Color, float Radius, int Segments, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			float num = MathF.PI * 2f / (float)Segments;
			Vector3 lineStart = Base + X * Radius;
			for (int i = 0; i < Segments; i++)
			{
				Vector3 vector = Base + (X * Mathf.Cos(num * (float)(i + 1)) + Z * Mathf.Sin(num * (float)(i + 1))) * Radius;
				InternalDrawLine(lineStart, vector, Base, Quaternion.identity, Color, LifeTime);
				lineStart = vector;
			}
		}
	}

	private static void InternalDrawCamera(Camera Camera, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null) && !(Camera == null))
		{
			float num = 0.4f;
			float num2 = 0.3f;
			float num3 = 0.2f;
			float num4 = 0.25f;
			float num5 = 0.55f;
			Vector3 vector = Camera.transform.position - Camera.transform.forward * num;
			Quaternion rotation = Camera.transform.rotation;
			DrawSphere(Camera.transform.position, 0.05f, 4, Color, LifeTime);
			DrawBox(vector, rotation, new Vector3(num3, num2, num) * 2f, Color, LifeTime);
			Vector3 vector2 = vector + new Vector3(num3 / 2f, num2 + num4, (0f - num5) / 2f);
			Vector3 end = vector + new Vector3((0f - num3) / 2f, num2 + num4, (0f - num5) / 2f);
			InternalDrawCylinder(vector2, end, rotation, vector, num4, 8, Color, LifeTime);
			Vector3 start = vector2 + new Vector3(0f, 0f, num5);
			end += new Vector3(0f, 0f, num5);
			InternalDrawCylinder(start, end, rotation, vector, num4, 8, Color, LifeTime);
			Vector3 vector3 = new Vector3(num3 * 0.7f, num2 * 0.7f, num * 0.7f);
			Vector3 vector4 = vector + new Vector3(0f, 0f, num);
			InternalDrawLine(vector4 + new Vector3(vector3.x, vector3.y, 0f), vector4 + new Vector3(vector3.x, 0f - vector3.y, 0f), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(vector3.x, 0f - vector3.y, 0f), vector4 + new Vector3(0f - vector3.x, 0f - vector3.y, 0f), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(0f - vector3.x, 0f - vector3.y, 0f), vector4 + new Vector3(0f - vector3.x, vector3.y, 0f), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(0f - vector3.x, vector3.y, 0f), vector4 + new Vector3(vector3.x, vector3.y, 0f), vector, rotation, Color, LifeTime);
			float z = num;
			float num6 = 3f;
			InternalDrawLine(vector4 + new Vector3(vector3.x * num6, vector3.y * num6, z), vector4 + new Vector3(vector3.x * num6, (0f - vector3.y) * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(vector3.x * num6, (0f - vector3.y) * num6, z), vector4 + new Vector3((0f - vector3.x) * num6, (0f - vector3.y) * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3((0f - vector3.x) * num6, (0f - vector3.y) * num6, z), vector4 + new Vector3((0f - vector3.x) * num6, vector3.y * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3((0f - vector3.x) * num6, vector3.y * num6, z), vector4 + new Vector3(vector3.x * num6, vector3.y * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(vector3.x, vector3.y, 0f), vector4 + new Vector3(vector3.x * num6, vector3.y * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(vector3.x, 0f - vector3.y, 0f), vector4 + new Vector3(vector3.x * num6, (0f - vector3.y) * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(0f - vector3.x, 0f - vector3.y, 0f), vector4 + new Vector3((0f - vector3.x) * num6, (0f - vector3.y) * num6, z), vector, rotation, Color, LifeTime);
			InternalDrawLine(vector4 + new Vector3(0f - vector3.x, vector3.y, 0f), vector4 + new Vector3((0f - vector3.x) * num6, vector3.y * num6, z), vector, rotation, Color, LifeTime);
		}
	}

	private static void InternalDrawCylinder(Vector3 Start, Vector3 End, Quaternion Rotation, Vector3 Center, float Radius, int Segments, Color Color, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			Segments = Mathf.Max(Segments, 4);
			Vector3 normalized = (End + new Vector3(0f, 0f, 0.01f) - Start).normalized;
			Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
			_ = Vector3.Cross(normalized2, normalized).normalized;
			float magnitude = (End - Start).magnitude;
			float num = MathF.PI * 2f / (float)Segments;
			float num2 = 0f;
			for (int i = 0; i < Segments; i++)
			{
				Vector3 vector = Quaternion.AngleAxis(57.29578f * num2, normalized) * normalized2 * Radius;
				Vector3 vector2 = Start + vector;
				Vector3 vector3 = vector2 + normalized * magnitude;
				InternalDrawLine(vector2, vector3, Center, Rotation, Color, LifeTime);
				num2 += num;
				vector = Quaternion.AngleAxis(57.29578f * num2, normalized) * normalized2 * Radius;
				Vector3 vector4 = Start + vector;
				Vector3 lineEnd = vector4 + normalized * magnitude;
				InternalDrawLine(vector2, vector4, Center, Rotation, Color, LifeTime);
				InternalDrawLine(vector3, lineEnd, Center, Rotation, Color, LifeTime);
			}
		}
	}

	private static void InternalAddDebugText(string Text, TextAnchor Anchor, Vector3 Position, Quaternion Rotation, Color Color, float Size, float LifeTime)
	{
		if (!(Instance == null))
		{
			Instance.m_DebugTextesList.Add(new DebugText(Text, Anchor, Position, Rotation, Color, Size, LifeTime));
		}
	}

	public static void InternalDrawHalfCircle(Vector3 Base, Vector3 X, Vector3 Z, Color Color, float Radius, int Segments, float LifeTime = 0f)
	{
		if (!(Instance == null))
		{
			float num = MathF.PI * 2f / (float)Segments;
			Vector3 lineStart = Base + X * Radius;
			for (int i = 0; i < Segments / 2; i++)
			{
				Vector3 vector = Base + (X * Mathf.Cos(num * (float)(i + 1)) + Z * Mathf.Sin(num * (float)(i + 1))) * Radius;
				InternalDrawLine(lineStart, vector, Base, Quaternion.identity, Color, LifeTime);
				lineStart = vector;
			}
		}
	}

	private void HandleDrawingListOfLines(float deltaTime)
	{
		if (!m_LineMaterial)
		{
			InitializeMaterials();
		}
		if (m_LinesMeshGameObject == null)
		{
			m_LinesMeshGameObject = new GameObject("Lines");
			m_LinesMeshGameObject.transform.SetParent(transform);
			m_LinesMeshGameObject.GetOrAddComponent<MeshRenderer>().material = m_LineMaterial;
		}
		MeshFilter orAddComponent = m_LinesMeshGameObject.GetOrAddComponent<MeshFilter>();
		Mesh mesh = orAddComponent.sharedMesh;
		if (m_BatchedLines.Count == 0)
		{
			if (mesh != null)
			{
				AssetManager.Instance.DestroyNewAsset(mesh);
				orAddComponent.mesh = null;
			}
			m_LinesMeshGameObject.gameObject.SetActive(value: false);
			return;
		}
		if (mesh == null)
		{
			mesh = (orAddComponent.mesh = AssetManager.Instance.NewMesh("DrawDebugLines"));
		}
		else
		{
			mesh.Clear(keepVertexLayout: false);
		}
		m_LinesMeshGameObject.gameObject.SetActive(value: true);
		if (Camera.main == null)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		int[] array = new int[m_BatchedLines.Count * 2];
		Color[] array2 = new Color[m_BatchedLines.Count * 2];
		Matrix4x4 projectionMatrix = Camera.main.projectionMatrix;
		for (int i = 0; i < m_BatchedLines.Count; i++)
		{
			projectionMatrix.SetTRS(Vector3.zero, m_BatchedLines.get_Item(i).Rotation, Vector3.one);
			Vector3 point = m_BatchedLines.get_Item(i).Start - m_BatchedLines.get_Item(i).PivotPoint;
			Vector3 point2 = m_BatchedLines.get_Item(i).End - m_BatchedLines.get_Item(i).PivotPoint;
			Vector3 item = projectionMatrix.MultiplyPoint(point);
			Vector3 item2 = projectionMatrix.MultiplyPoint(point2);
			item += m_BatchedLines.get_Item(i).PivotPoint;
			item2 += m_BatchedLines.get_Item(i).PivotPoint;
			list.Add(item);
			list.Add(item2);
			array[2 * i] = 2 * i;
			array[2 * i + 1] = 2 * i + 1;
			array2[2 * i] = m_BatchedLines.get_Item(Mathf.FloorToInt(i)).Color;
			array2[2 * i + 1] = m_BatchedLines.get_Item(Mathf.FloorToInt(i)).Color;
		}
		mesh.SetVertices(list);
		mesh.colors = array2;
		mesh.SetIndices(array, MeshTopology.Lines, 0);
		m_LinesMeshGameObject.GetComponent<MeshFilter>().mesh = mesh;
		for (int num = m_BatchedLines.Count - 1; num >= 0; num--)
		{
			m_BatchedLines.get_Item(num).RemainLifeTime -= deltaTime;
			if (m_BatchedLines.get_Item(num).RemainLifeTime <= 0f)
			{
				m_BatchedLines.RemoveAt(num);
			}
		}
	}

	private void HandleDrawingListOfBillboards(float deltaTime)
	{
		if (!m_QuadMaterial)
		{
			InitializeMaterials();
		}
		if (m_QuadsMeshGameObject == null)
		{
			m_QuadsMeshGameObject = new GameObject("Quads");
			m_QuadsMeshGameObject.transform.SetParent(transform);
			m_QuadsMeshGameObject.GetOrAddComponent<MeshRenderer>().material = m_QuadMaterial;
		}
		MeshFilter orAddComponent = m_QuadsMeshGameObject.GetOrAddComponent<MeshFilter>();
		Mesh mesh = orAddComponent.mesh;
		if (m_DebugBillboardsList.Count == 0)
		{
			if (mesh != null)
			{
				AssetManager.Instance.DestroyNewAsset(mesh);
				orAddComponent.mesh = null;
			}
			m_QuadsMeshGameObject.SetActive(value: false);
			return;
		}
		if (mesh == null)
		{
			mesh = (orAddComponent.mesh = AssetManager.Instance.NewMesh("DrawDebugLines"));
		}
		m_QuadsMeshGameObject.SetActive(value: true);
		for (int i = 0; i < m_DebugBillboardsList.Count && m_DebugBillboardsList.get_Item(i) != null && !m_DebugBillboardsList.get_Item(i).IsHidden; i++)
		{
			float width = m_DebugBillboardsList.get_Item(i).Width;
			float height = m_DebugBillboardsList.get_Item(i).Height;
			Vector3[] source = new Vector3[4]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(width, 0f, 0f),
				new Vector3(0f, height, 0f),
				new Vector3(width, height, 0f)
			};
			int[] indices = new int[6] { 0, 2, 1, 2, 3, 1 };
			Vector3[] normals = new Vector3[4]
			{
				-Vector3.forward,
				-Vector3.forward,
				-Vector3.forward,
				-Vector3.forward
			};
			Vector2[] uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f)
			};
			mesh.SetVertices(source.ToList());
			mesh.SetIndices(indices, MeshTopology.Triangles, 0);
			mesh.normals = normals;
			mesh.uv = uv;
			if ((bool)m_DebugBillboardsList.get_Item(i).QuadTexture)
			{
				m_QuadMatPropertyBlock.SetTexture("_MainTex", m_DebugBillboardsList.get_Item(i).QuadTexture);
			}
			Quaternion rotation = Quaternion.Euler(m_DebugBillboardsList.get_Item(i).EulerRotation);
			if (m_DebugBillboardsList.get_Item(i).IsBillboard)
			{
				rotation = GetCamLookAtRotation(m_DebugBillboardsList.get_Item(i).Position, IsInverted: true);
			}
			m_QuadsMeshGameObject.transform.rotation = rotation;
		}
	}

	public void AddLine(BatchedLine Line)
	{
		Instance.m_BatchedLines.Add(Line);
	}

	public void AddRangeLine(List<BatchedLine> LinesList)
	{
		Instance.m_BatchedLines.AddRange(LinesList);
	}

	private void HandleDrawingListOfTextes(float deltaTime)
	{
		if (m_3DTextesParent == null)
		{
			m_3DTextesParent = new GameObject("3DTextes");
			m_3DTextesParent.transform.SetParent(transform);
			m_3DTextesParent.transform.localPosition = Vector3.zero;
			m_3DTextesParent.layer = LayerMask.NameToLayer("3DUI");
			Canvas canvas = m_3DTextesParent.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.WorldSpace;
			canvas.worldCamera = CameraManager.mainCamera;
		}
		m_3DTextesList.Clear();
		m_3DTextesParent.GetComponentsInChildren(m_3DTextesList);
		int num = Mathf.Abs(m_3DTextesList.Count - m_DebugTextesList.Count);
		if (num != 0)
		{
			if (m_3DTextesList.Count > m_DebugTextesList.Count)
			{
				for (int num2 = m_3DTextesList.Count - 1; num2 >= m_3DTextesList.Count - num; num2--)
				{
					if (num2 < m_3DTextesList.Count)
					{
						UnityEngine.Object.Destroy(m_3DTextesList.get_Item(num2).gameObject);
					}
				}
				m_3DTextesList.RemoveRange(m_3DTextesList.Count - num, num);
			}
			else
			{
				for (int i = 0; i < num; i++)
				{
					m_3DTextesList.Add(Instantiate3DText());
				}
			}
		}
		int num3 = 64;
		for (int j = 0; j < m_3DTextesList.Count; j++)
		{
			m_3DTextesList.get_Item(j).text = m_DebugTextesList.get_Item(j).m_TextString;
			m_3DTextesList.get_Item(j).transform.position = m_DebugTextesList.get_Item(j).m_TextPosition;
			m_3DTextesList.get_Item(j).transform.rotation = m_DebugTextesList.get_Item(j).m_TextRotation;
			m_3DTextesList.get_Item(j).fontSize = (int)(m_DebugTextesList.get_Item(j).m_Size * (float)num3);
			m_3DTextesList.get_Item(j).color = m_DebugTextesList.get_Item(j).m_TextColor;
			m_3DTextesList.get_Item(j).alignment = m_DebugTextesList.get_Item(j).m_TextAnchor;
			m_3DTextesList.get_Item(j).name = "3DText-" + m_DebugTextesList.get_Item(j).m_TextString;
		}
		for (int num4 = m_DebugTextesList.Count - 1; num4 >= 0; num4--)
		{
			m_DebugTextesList.get_Item(num4).m_RemainLifeTime -= deltaTime;
			if (m_DebugTextesList.get_Item(num4).m_RemainLifeTime <= 0f)
			{
				m_DebugTextesList.RemoveAt(num4);
			}
		}
	}

	private void HandleDrawingListOfFloatGraphs(float deltaTime)
	{
		if (m_DDTCanvas == null)
		{
			if ((bool)UnityEngine.Object.FindObjectOfType<DDTCanvas>())
			{
				m_DDTCanvas = UnityEngine.Object.FindObjectOfType<DDTCanvas>();
			}
			else
			{
				m_DDTCanvas = UnityEngine.Object.Instantiate(m_DDTCanvasPrefab, transform).GetComponent<DDTCanvas>();
			}
		}
		m_DDTCanvas.UpdateGraphFloats(m_FloatGraphsList);
		for (int num = m_FloatGraphsList.Count - 1; num >= 0; num--)
		{
			m_FloatGraphsList.get_Item(num).m_TimeBeforeRemoveCounter += deltaTime;
			if (m_FloatGraphsList.get_Item(num).m_TimeBeforeRemoveCounter >= m_FloatGraphsList.get_Item(num).m_TimeBeforeRemove)
			{
				m_FloatGraphsList.RemoveAt(num);
			}
		}
	}

	private void HandleListOfLogMessagesList(float deltaTime)
	{
		if (m_DDTCanvas == null)
		{
			if ((bool)UnityEngine.Object.FindObjectOfType<DDTCanvas>())
			{
				m_DDTCanvas = UnityEngine.Object.FindObjectOfType<DDTCanvas>();
			}
			else
			{
				m_DDTCanvas = UnityEngine.Object.Instantiate(m_DDTCanvasPrefab, transform).GetComponent<DDTCanvas>();
			}
		}
		m_DDTCanvas.UpdateLogTextes(m_LogMessagesList);
		for (int num = m_LogMessagesList.Count - 1; num >= 0; num--)
		{
			m_LogMessagesList.get_Item(num).m_RemainingTime -= deltaTime;
			if (m_LogMessagesList.get_Item(num).m_RemainingTime <= 0f)
			{
				m_LogMessagesList.RemoveAt(num);
			}
		}
	}

	private Text Instantiate3DText()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_3DTextePrefab);
		gameObject.transform.SetParent(m_3DTextesParent.transform);
		gameObject.name = "MeshMat_ValText_" + gameObject.GetInstanceID();
		return gameObject.GetComponent<Text>();
	}

	private Vector3 GetIntersectionPointOfPlanes(Plane Plane_1, Plane Plane_2, Plane Plane_3)
	{
		return ((0f - Plane_1.distance) * Vector3.Cross(Plane_2.normal, Plane_3.normal) + (0f - Plane_2.distance) * Vector3.Cross(Plane_3.normal, Plane_1.normal) + (0f - Plane_3.distance) * Vector3.Cross(Plane_1.normal, Plane_2.normal)) / Vector3.Dot(Plane_1.normal, Vector3.Cross(Plane_2.normal, Plane_3.normal));
	}

	public int GetFloatGraphSamplesCount()
	{
		return m_FloatGraphSamplesCount;
	}

	public void FlushDebugLines()
	{
		for (int num = m_BatchedLines.Count - 1; num >= 0; num--)
		{
			m_BatchedLines.RemoveAt(num);
		}
	}

	private Quaternion GetCamLookAtRotation(Vector3 Target, bool IsInverted = false)
	{
		if (Camera.main == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation((Camera.main.transform.position - Target) * (IsInverted ? (-1f) : 1f), Vector3.up);
	}
}
