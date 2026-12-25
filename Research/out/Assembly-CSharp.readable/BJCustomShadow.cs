using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class BJCustomShadow : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> m_dynamicObjList;

	private Shader m_renderCharacterDepthShader;

	private Material m_renderCharacterDepthMat;

	private RenderTexture m_characterShadowMap;

	private Matrix4x4 m_characterWorldToShadowList;

	private Matrix4x4 m_characterViewMatrix;

	private Matrix4x4 m_characterProjectionMatrix;

	private List<Renderer> m_dynamicObjRendersList;

	private List<Renderer> m_tmpRenderersList;

	private Bounds m_characterBound;

	private int m_characterCount;

	private static readonly int m_characterShadowMapHash = Shader.PropertyToID("_CharacterShadowMap");

	private static readonly int m_characterWorldToShadowHash = Shader.PropertyToID("_CharacterWorldToShadow");

	private static readonly int m_characterShadowParams = Shader.PropertyToID("_CharacterShadowParam");

	private static readonly int m_characterShadowSplit = Shader.PropertyToID("_CharacterShadowSplit");

	private static readonly int m_characterShadowStrength = Shader.PropertyToID("_CharacterShadowStrength");

	private static readonly int m_characterIndex = Shader.PropertyToID("_CharacterIndex");

	private static readonly int m_customCharacterShadowMapHash = Shader.PropertyToID("_CustomCharacterShadowMap");

	private CommandBuffer m_drawCharacterShadowCmd;

	private const CameraEvent RenderCharacterShadowEventId = CameraEvent.BeforeForwardOpaque;

	private int m_characterBoundsCount;

	[SerializeField]
	private Light m_mainLight;

	[SerializeField]
	private Camera m_depthCamera;

	[SerializeField]
	private GameObject m_staticShadowBoundObject;

	[SerializeField]
	private LayerMask m_layer = 1;

	private int[] m_staticShadowResolutions = new int[4] { 2048, 4096, 4096, 2048 };

	[SerializeField]
	public List<Renderer> m_staticObjRendersList = new List<Renderer>();

	private static readonly int m_customStaticShadowMapHash = Shader.PropertyToID("_CustomStaticShadowMap");

	private static readonly int m_customStaticShadowParams = Shader.PropertyToID("_CustomStaticShadowParams");

	private RenderTextureDescriptor m_staticShadowMapDesc;

	private RenderTexture m_staticShadowMap;

	private Bounds m_staticShadowBounds;

	private Matrix4x4 m_staticShadowViewMatrix;

	private Matrix4x4 m_staticShadowProjMatrix;

	private Matrix4x4 m_staticWorldToShadowMatrix;

	private Bounds m_rendererBound;

	private CommandBuffer m_drawStaticShadowCmd;

	private const CameraEvent RenderStaticShadowEventId = CameraEvent.BeforeForwardOpaque;

	private bool m_staticShadowRecorded;

	private Vector4 m_staticShadowParams;

	private LightShadows m_originalShadow;

	private bool m_staticShadowUpdated;

	private int m_runtimeFrame;

	private Vector3 m_savedMainLightRotation = Vector3.zero;

	private Vector3[] m_shadowBoxPoints = new Vector3[8];

	private const float MinimumOrthoSize = 10f;

	private Matrix4x4[] m_globalMatrices;

	private int m_currentShadowResolution;

	private int m_shadowResolution = 1024;

	private const string ShaderPathShadow = "Assets/GameProject/RuntimeAssets/Shader_ABS/Sceneshader/ProjectUStandard_ShadowCaster.shader";

	private string kStaticShadowKeyWord = "STATIC_SHADOW";

	[SerializeField]
	public bool m_enableStaticShadow = true;

	[SerializeField]
	private Camera m_mainCamera;

	private QualityManager.EQuality m_shadowQuality;

	private Vector4 m_shaderParams;

	private static readonly Vector4 m_defaultParams = new Vector4(0f, 0f, 0f, 0f);

	private string m_sceneName = "";

	private bool m_isInit;

	private bool HasDynamicRendererInScreen { get; set; }

	public float CharacterShadowStrength { get; set; }

	public bool StaticShadowMapActive { get; set; }

	private void CollectStaticObjectRenderer()
	{
		m_staticObjRendersList.Clear();
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			bool flag = ((1 << renderer.gameObject.layer) & (int)m_layer) != 0;
			if (renderer.gameObject.activeInHierarchy && renderer.gameObject.activeSelf && renderer.enabled && renderer.shadowCastingMode != ShadowCastingMode.Off && flag && m_staticShadowBounds.Intersects(renderer.bounds))
			{
				m_staticObjRendersList.Add(renderer);
			}
		}
	}

	private void UpdateEditorStaticShadow()
	{
		UpdateStaticShadowBounds(m_staticShadowBoundObject);
		CollectStaticObjectRenderer();
	}

	private void UpdateCharacterShadow()
	{
		UpdateDepthCameraSettings();
		UpdateDynamicObjRenders();
		if (m_mainCamera == null || !HasDynamicRendererInScreen)
		{
			SetConstBuffer();
			return;
		}
		UpdateCharacterBounds();
		CheckShadowMapResolution();
		UpdateDrawRendersCmd();
	}

	private void UpdateDynamicObjRenders()
	{
		InitDynamicObjList();
		HasDynamicRendererInScreen = false;
		if (m_dynamicObjList != null)
		{
			for (int i = 0; i < m_dynamicObjList.Count; i++)
			{
				GameObject gameObject = m_dynamicObjList.get_Item(i);
				if (gameObject == null)
				{
					continue;
				}
				m_tmpRenderersList.Clear();
				gameObject.GetComponentsInChildren(m_tmpRenderersList);
				foreach (Renderer tmpRenderers in m_tmpRenderersList)
				{
					if (!(tmpRenderers == null) && tmpRenderers.enabled && tmpRenderers.gameObject.activeInHierarchy && tmpRenderers.shadowCastingMode != ShadowCastingMode.Off && tmpRenderers.isVisible)
					{
						m_dynamicObjRendersList.Add(tmpRenderers);
						HasDynamicRendererInScreen = true;
					}
				}
			}
		}
		List<Renderer> dynamicObjRendersList = Singleton<BJCustomShadowMananger>.Instance.DynamicObjRendersList;
		if (dynamicObjRendersList == null)
		{
			return;
		}
		foreach (Renderer item in dynamicObjRendersList)
		{
			if (!(item == null) && item.enabled && item.gameObject.activeInHierarchy && item.shadowCastingMode != ShadowCastingMode.Off && item.isVisible)
			{
				m_dynamicObjRendersList.Add(item);
				HasDynamicRendererInScreen = true;
			}
		}
	}

	private void UpdateCharacterBounds()
	{
		List<Renderer> dynamicObjRendersList = m_dynamicObjRendersList;
		if (dynamicObjRendersList.Count > 0)
		{
			CalculateRendersBound(dynamicObjRendersList);
			ComputeBestFitFrustum(m_depthCamera, m_rendererBound);
			m_characterViewMatrix = m_depthCamera.worldToCameraMatrix;
			m_characterProjectionMatrix = m_depthCamera.projectionMatrix;
			m_characterCount = 1;
		}
		else
		{
			m_characterCount = 0;
		}
	}

	private void UpdateDrawRendersCmd()
	{
		if (m_characterCount == 0)
		{
			if (m_drawCharacterShadowCmd != null)
			{
				if (m_mainCamera != null)
				{
					m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawCharacterShadowCmd);
				}
				m_drawCharacterShadowCmd.Release();
				m_drawCharacterShadowCmd = null;
			}
			SetConstBuffer();
			return;
		}
		if (m_drawCharacterShadowCmd == null)
		{
			m_drawCharacterShadowCmd = new CommandBuffer();
			m_drawCharacterShadowCmd.name = "Custom Command - Draw CharacterShadow" + m_sceneName;
		}
		else
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawCharacterShadowCmd);
		}
		m_drawCharacterShadowCmd.Clear();
		m_drawCharacterShadowCmd.SetRenderTarget(m_characterShadowMap, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
		Color black = Color.black;
		m_drawCharacterShadowCmd.ClearRenderTarget(clearDepth: true, clearColor: true, black);
		int characterCount = m_characterCount;
		int shadowResolution = m_shadowResolution;
		int shadowResolution2 = m_shadowResolution;
		Vector2Int atlasSize = GetAtlasSize(shadowResolution2, shadowResolution, characterCount);
		_ = shadowResolution / atlasSize.y;
		int num = shadowResolution2 / atlasSize.x;
		List<Renderer> dynamicObjRendersList = m_dynamicObjRendersList;
		int num2 = LayerMask.NameToLayer("Character");
		for (int i = 0; i < characterCount; i++)
		{
			Matrix4x4 characterViewMatrix = m_characterViewMatrix;
			Matrix4x4 characterProjectionMatrix = m_characterProjectionMatrix;
			Matrix4x4 shadowTransform = GetShadowTransform(characterProjectionMatrix, characterViewMatrix, num, 1, i, 0);
			int num3 = i / num;
			float x = i % num * atlasSize.x;
			float y = num3 * atlasSize.y;
			Rect viewport = new Rect(x, y, atlasSize.x, atlasSize.y);
			m_characterWorldToShadowList = shadowTransform;
			m_drawCharacterShadowCmd.SetViewProjectionMatrices(characterViewMatrix, characterProjectionMatrix);
			m_drawCharacterShadowCmd.SetViewport(viewport);
			foreach (Renderer item in dynamicObjRendersList)
			{
				if (item.gameObject.layer == num2 && item.gameObject.activeInHierarchy && item.enabled)
				{
					m_drawCharacterShadowCmd.DrawRenderer(item, m_renderCharacterDepthMat);
				}
			}
		}
		SetConstBuffer();
		m_drawCharacterShadowCmd.SetGlobalTexture(m_customCharacterShadowMapHash, m_characterShadowMap);
		m_mainCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawCharacterShadowCmd);
	}

	private void ClearCharacterShadowMap()
	{
		if (m_characterShadowMap != null)
		{
			RenderTexture.ReleaseTemporary(m_characterShadowMap);
			m_characterShadowMap = null;
		}
		if (m_mainCamera != null && m_drawCharacterShadowCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawCharacterShadowCmd);
		}
	}

	private void ClearShadowMaps()
	{
		ClearCharacterShadowMap();
		m_currentShadowResolution = 0;
	}

	private void CreateShadowMaps()
	{
		int currentShadowResolution = m_currentShadowResolution;
		int currentShadowResolution2 = m_currentShadowResolution;
		m_characterShadowMap = RenderTexture.GetTemporary(currentShadowResolution2, currentShadowResolution, 16, RenderTextureFormat.Depth);
		m_characterShadowMap.name = "CharacterShadowMap" + m_sceneName;
		m_characterShadowMap.filterMode = FilterMode.Bilinear;
		m_characterShadowMap.wrapMode = TextureWrapMode.Clamp;
	}

	private void CheckShadowMapResolution()
	{
		if (m_characterCount < 1)
		{
			ClearCharacterShadowMap();
			m_currentShadowResolution = -1;
		}
		else if (m_currentShadowResolution != m_shadowResolution)
		{
			ClearShadowMaps();
			m_currentShadowResolution = m_shadowResolution;
			CreateShadowMaps();
		}
	}

	private void UpdateRuntimeStaticShadow()
	{
		StaticShadowMapActive = m_mainCamera != null && m_enableStaticShadow && m_staticObjRendersList != null && m_staticObjRendersList.Count > 0;
		if (!StaticShadowMapActive)
		{
			RecoverLightShadow();
			m_staticShadowUpdated = false;
			m_runtimeFrame = 0;
			return;
		}
		if (m_drawStaticShadowCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawStaticShadowCmd);
			m_drawStaticShadowCmd = null;
		}
		CheckResolutionChanged();
		CheckLightRotate();
		if (m_staticShadowUpdated)
		{
			UpdateShadowRuntimeRes();
			return;
		}
		if (Application.isPlaying)
		{
			CloseBuiltinShadow();
		}
		DrawStaticObjectShadow();
		UpdateShadowRuntimeRes();
	}

	private void CheckLightRotate()
	{
		if (m_mainLight != null)
		{
			Vector3 eulerAngles = m_mainLight.transform.eulerAngles;
			if ((double)(Mathf.Abs(eulerAngles.x - m_savedMainLightRotation.x) + Mathf.Abs(eulerAngles.y - m_savedMainLightRotation.y) + Mathf.Abs(eulerAngles.z - m_savedMainLightRotation.z)) > 0.01)
			{
				m_savedMainLightRotation = eulerAngles;
				m_staticShadowUpdated = false;
			}
		}
	}

	private void CheckResolutionChanged()
	{
		if (m_staticShadowMap != null)
		{
			int num = m_staticShadowResolutions[(int)m_shadowQuality];
			if (m_staticShadowMap.width != num)
			{
				m_staticShadowUpdated = false;
			}
		}
	}

	private bool WaitNextFrame()
	{
		int num = 2;
		if (m_runtimeFrame < num)
		{
			m_runtimeFrame++;
			return false;
		}
		m_runtimeFrame = 0;
		return true;
	}

	private void UpdateShadowRuntimeRes()
	{
		UpdateRuntimeStaticShadowGlobalTexture();
		UpdateRuntimeStaticShadowMatrix();
		UpdateRuntimeStaticShadowParams();
	}

	private void DrawStaticObjectShadow()
	{
		RecreateStaticShadowMap();
		UpdateMatrix();
		if (m_drawStaticShadowCmd == null)
		{
			m_drawStaticShadowCmd = new CommandBuffer();
			m_drawStaticShadowCmd.name = "Custom Command - Draw StaticShadow" + m_sceneName;
		}
		m_drawStaticShadowCmd.Clear();
		m_drawStaticShadowCmd.SetRenderTarget(m_staticShadowMap, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
		Color black = Color.black;
		m_drawStaticShadowCmd.ClearRenderTarget(clearDepth: true, clearColor: true, black);
		m_drawStaticShadowCmd.SetViewProjectionMatrices(m_staticShadowViewMatrix, m_staticShadowProjMatrix);
		m_drawStaticShadowCmd.SetViewport(new Rect(0f, 0f, m_staticShadowMap.width, m_staticShadowMap.height));
		string text = "SHADOWCASTER";
		foreach (Renderer staticObjRenders in m_staticObjRendersList)
		{
			if (staticObjRenders.GetComponent<MeshFilter>() == null)
			{
				continue;
			}
			Material[] sharedMaterials = staticObjRenders.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				int shaderPass = 0;
				for (int j = 0; j < sharedMaterials[i].passCount; j++)
				{
					if (sharedMaterials[i].GetPassName(j) == text)
					{
						shaderPass = j;
						break;
					}
				}
				m_drawStaticShadowCmd.DrawRenderer(staticObjRenders, sharedMaterials[i], i, shaderPass);
			}
		}
		m_mainCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, m_drawStaticShadowCmd);
		if (WaitNextFrame() && Application.isPlaying)
		{
			m_staticShadowUpdated = true;
		}
	}

	private void UpdateMatrix()
	{
		if (!(m_depthCamera == null))
		{
			m_depthCamera.targetTexture = m_staticShadowMap;
			UpdateStaticShadowBounds(m_staticShadowBoundObject);
			UpdateDepthCameraSettings();
			ComputeBestFitFrustum(m_depthCamera, m_staticShadowBounds);
			m_depthCamera.rect = new Rect(0f, 0f, 1f, 1f);
			m_staticShadowViewMatrix = m_depthCamera.worldToCameraMatrix;
			m_staticShadowProjMatrix = m_depthCamera.projectionMatrix;
		}
	}

	private void UpdateRuntimeStaticShadowGlobalTexture()
	{
		Shader.SetGlobalTexture(m_customStaticShadowMapHash, m_staticShadowMap);
	}

	private void UpdateRuntimeStaticShadowMatrix()
	{
		m_staticWorldToShadowMatrix = m_staticShadowProjMatrix;
		if (SystemInfo.usesReversedZBuffer)
		{
			m_staticWorldToShadowMatrix.m20 = 0f - m_staticWorldToShadowMatrix.m20;
			m_staticWorldToShadowMatrix.m21 = 0f - m_staticWorldToShadowMatrix.m21;
			m_staticWorldToShadowMatrix.m22 = 0f - m_staticWorldToShadowMatrix.m22;
			m_staticWorldToShadowMatrix.m23 = 0f - m_staticWorldToShadowMatrix.m23;
		}
		m_staticWorldToShadowMatrix *= m_staticShadowViewMatrix;
		Shader.SetGlobalMatrix("_MainLightWorldToStaticShadow", m_staticWorldToShadowMatrix);
	}

	private void UpdateRuntimeStaticShadowParams()
	{
		m_staticShadowParams.x = ((m_mainLight == null) ? 0f : m_mainLight.shadowStrength);
		m_staticShadowParams.y = ((m_mainLight == null) ? 0f : m_mainLight.shadowBias);
		m_staticShadowParams.z = ((m_mainLight == null) ? 0f : m_mainLight.shadowNormalBias);
		m_staticShadowParams.w = (StaticShadowMapActive ? 1 : 0);
		Shader.SetGlobalVector(m_customStaticShadowParams, m_staticShadowParams);
	}

	private void ClearStaticShadow()
	{
		ClearStaticShadowMap();
		m_runtimeFrame = 0;
		m_staticShadowUpdated = false;
		m_savedMainLightRotation = Vector3.zero;
	}

	private void ClearStaticShadowMap()
	{
		if (m_staticShadowMap != null)
		{
			RenderTexture.ReleaseTemporary(m_staticShadowMap);
			m_staticShadowMap = null;
		}
	}

	private void RecreateStaticShadowMap()
	{
		ClearStaticShadowMap();
		int num = m_staticShadowResolutions[(int)m_shadowQuality];
		m_staticShadowMapDesc = new RenderTextureDescriptor(num, num, RenderTextureFormat.Depth, 16);
		m_staticShadowMap = RenderTexture.GetTemporary(m_staticShadowMapDesc);
		m_staticShadowMap.name = "Custom - StaticShadowMap" + m_sceneName;
	}

	private void InitStaticShadowData()
	{
		StaticShadowMapActive = false;
		m_staticShadowRecorded = false;
		m_staticShadowParams = Vector4.zero;
		m_runtimeFrame = 0;
		m_staticShadowUpdated = false;
	}

	public void UpdateStaticShadowBounds(GameObject p1)
	{
		if (!(p1 == null))
		{
			Renderer component = p1.GetComponent<Renderer>();
			if (component != null && component.bounds.extents.magnitude > float.Epsilon)
			{
				m_staticShadowBounds = component.bounds;
			}
		}
	}

	private void UpdateDepthCameraSettings()
	{
		Debug.Assert(m_depthCamera != null, "Depth camera is empty!");
		if (!(m_depthCamera == null) && !(m_mainLight == null))
		{
			m_depthCamera.transform.rotation = m_mainLight.transform.rotation;
			m_depthCamera.orthographic = true;
			m_depthCamera.clearFlags = CameraClearFlags.Color;
			m_depthCamera.depthTextureMode = DepthTextureMode.None;
			m_depthCamera.enabled = false;
			m_depthCamera.backgroundColor = Color.white;
			m_depthCamera.cullingMask = m_layer;
		}
	}

	private static float CalculateFarPlaneDistance(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		float num = p1.y - p2.y;
		float f = AcuteAngle(Vector3.Angle(Vector3.down, p3)) * ((float)Math.PI / 180f);
		return num / Mathf.Cos(f);
	}

	private static bool CustomPointContain(Vector3 p1, Vector3 p2, Vector3 p3)
	{
		if (p3.x < p1.x || p3.y < p1.y || p3.z < p1.z)
		{
			return false;
		}
		if (p3.x > p2.x || p3.y > p2.y || p3.z > p2.z)
		{
			return false;
		}
		return true;
	}

	private static bool CustomPointContainWorldToShadow(Vector3 p1, Matrix4x4 p2)
	{
		Vector4 vector = p2 * new Vector4(p1.x, p1.y, p1.z, 1f);
		Vector2 vector2 = new Vector2(vector.x * 0.5f + 0.5f, vector.y * 0.5f + 0.5f);
		if ((double)vector2.x > 0.5 || vector2.x < 0f || vector2.y < 0f || vector2.y > 1f)
		{
			return false;
		}
		return true;
	}

	private static bool CheckShadowUVInCascade0(Vector2 p1)
	{
		if ((double)p1.x > 0.5 || p1.x < 0f || p1.y < 0f || p1.y > 1f)
		{
			return false;
		}
		return true;
	}

	private static Vector2 ConvertPoint2ShadowUV(Vector3 p1, Matrix4x4 p2)
	{
		Vector4 vector = p2 * new Vector4(p1.x, p1.y, p1.z, 1f);
		return new Vector2(vector.x * 0.5f + 0.5f, vector.y * 0.5f + 0.5f);
	}

	private static bool CustomIntersects(Vector3 p1, Vector3 p2, Bounds p3, Matrix4x4 p4)
	{
		float x = Mathf.Min(p1.x, p2.x);
		float x2 = Mathf.Max(p1.x, p2.x);
		float y = Mathf.Min(p1.y, p2.y);
		float y2 = Mathf.Max(p1.y, p2.y);
		float z = Mathf.Min(p1.z, p2.z);
		float z2 = Mathf.Max(p1.z, p2.z);
		Vector3 p5 = new Vector3(x, y, z) - Vector3.one;
		Vector3 p6 = new Vector3(x2, y2, z2) + Vector3.one;
		Vector2 lhs = new Vector2(float.MaxValue, float.MaxValue);
		Vector2 lhs2 = new Vector2(float.MinValue, float.MinValue);
		Vector3 min = p3.min;
		Vector2 vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(p3.extents.x, 0f - p3.extents.y, 0f - p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(p3.extents.x, p3.extents.y, 0f - p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(0f - p3.extents.x, p3.extents.y, 0f - p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(p3.extents.x, 0f - p3.extents.y, p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(0f - p3.extents.x, 0f - p3.extents.y, p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.center + new Vector3(0f - p3.extents.x, p3.extents.y, p3.extents.z);
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		min = p3.max;
		vector = ConvertPoint2ShadowUV(min, p4);
		if (CustomPointContain(p5, p6, min) || CheckShadowUVInCascade0(vector))
		{
			return true;
		}
		lhs = Vector2.Min(lhs, vector);
		lhs2 = Vector2.Max(lhs2, vector);
		if (lhs2.x < 0f || (double)lhs.x > 0.5 || lhs2.y < 0f || lhs.y > 1f)
		{
			return false;
		}
		return true;
	}

	private void ComputeBestFitFrustum(Camera p1, Bounds p2, bool p3 = false, float p4 = 1f)
	{
		p1.transform.position = p2.center - m_mainLight.transform.forward * p2.extents.magnitude;
		m_shadowBoxPoints[0] = p2.min;
		m_shadowBoxPoints[1] = p2.center + new Vector3(p2.extents.x, 0f - p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[2] = p2.center + new Vector3(p2.extents.x, p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[3] = p2.center + new Vector3(0f - p2.extents.x, p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[4] = p2.center + new Vector3(p2.extents.x, 0f - p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[5] = p2.center + new Vector3(0f - p2.extents.x, 0f - p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[6] = p2.center + new Vector3(0f - p2.extents.x, p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[7] = p2.max;
		float num = float.MinValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MaxValue;
		Vector3 vector = p2.min;
		Vector3 vector2 = p2.max;
		Vector3 vector3 = p2.min;
		Vector3 vector4 = p2.max;
		_ = p2.min;
		_ = p2.min;
		Vector3 position = p1.transform.position;
		Vector3[] shadowBoxPoints = m_shadowBoxPoints;
		foreach (Vector3 vector5 in shadowBoxPoints)
		{
			float num5 = Vector3.Distance(position, vector5);
			if (num3 < num5)
			{
				num3 = num5;
				vector = vector5;
			}
			if (num4 > num5)
			{
				num4 = num5;
				vector2 = vector5;
			}
			Vector3 vector6 = p1.WorldToScreenPoint(vector5);
			if (num < vector6.y)
			{
				num = vector6.y;
				vector3 = vector5;
			}
			if (num2 > vector6.x)
			{
				num2 = vector6.x;
				vector4 = vector5;
			}
		}
		Vector3 vector7 = p2.center - position;
		Vector3 to = vector2 - position;
		Vector3 to2 = vector - position;
		float num6 = AcuteAngle(Vector3.Angle(vector7, to)) * ((float)Math.PI / 180f);
		p1.nearClipPlane = 0f;
		num6 = AcuteAngle(Vector3.Angle(vector7, to2)) * ((float)Math.PI / 180f);
		p1.farClipPlane = Mathf.Cos(num6) * to2.magnitude * p4;
		Vector3 to3 = vector3 - p2.center;
		num6 = AcuteAngle(Vector3.Angle(p1.transform.up, to3)) * ((float)Math.PI / 180f);
		float num7 = p2.extents.magnitude * Mathf.Cos(num6);
		Vector3 to4 = vector4 - p2.center;
		num6 = AcuteAngle(Vector3.Angle(p1.transform.right, to4)) * ((float)Math.PI / 180f);
		float num8 = p2.extents.magnitude * Mathf.Cos(num6);
		p1.orthographicSize = num7;
		float height = 1f;
		float num9 = num8 / num7;
		if (num7 < 10f)
		{
			float num10 = 10f / num7;
			num7 = 10f;
			num8 *= num10;
		}
		p1.rect = ((num9 > 1f) ? new Rect(0f, 0f, 1f, 1f / num9) : new Rect(0f, 0f, num9, height));
	}

	private void FixCameraNearAndFarPlaneWithBounds(Camera p1, Bounds p2)
	{
		m_shadowBoxPoints[0] = p2.min;
		m_shadowBoxPoints[1] = p2.center + new Vector3(p2.extents.x, 0f - p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[2] = p2.center + new Vector3(p2.extents.x, p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[3] = p2.center + new Vector3(0f - p2.extents.x, p2.extents.y, 0f - p2.extents.z);
		m_shadowBoxPoints[4] = p2.center + new Vector3(p2.extents.x, 0f - p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[5] = p2.center + new Vector3(0f - p2.extents.x, 0f - p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[6] = p2.center + new Vector3(0f - p2.extents.x, p2.extents.y, p2.extents.z);
		m_shadowBoxPoints[7] = p2.max;
		Transform transform = p1.transform;
		Vector3 forward = transform.forward;
		Vector3 position = transform.position;
		Vector3[] shadowBoxPoints = m_shadowBoxPoints;
		for (int i = 0; i < shadowBoxPoints.Length; i++)
		{
			float num = Vector3.Dot(shadowBoxPoints[i] - position, forward);
			if (num < 0f)
			{
				position += num * forward;
				p1.farClipPlane -= num;
			}
			else if (num > p1.farClipPlane)
			{
				p1.farClipPlane = num;
			}
		}
		transform.position = position;
	}

	private static float AcuteAngle(float p1)
	{
		if (p1 < 0f || p1 > 180f)
		{
			return -1f;
		}
		if (!(p1 < 90f))
		{
			return 180f - p1;
		}
		return p1;
	}

	private static Vector3 RotateExtents(Vector3 p1, Quaternion p2)
	{
		Vector3 result = default;
		Matrix4x4 matrix4x = Matrix4x4.Rotate(p2);
		for (int i = 0; i < 3; i++)
		{
			result.set_Item(i, Mathf.Abs(p1.x * matrix4x.get_Item(i, 0)) + Mathf.Abs(p1.y * matrix4x.get_Item(i, 1)) + Mathf.Abs(p1.z * matrix4x.get_Item(i, 2)));
		}
		return result;
	}

	private void GetMinMaxPoints(Bounds p1, Transform p2, out Vector3 p3, out Vector3 p4)
	{
		m_shadowBoxPoints[0] = p1.min;
		m_shadowBoxPoints[1] = p1.center + new Vector3(p1.extents.x, 0f - p1.extents.y, 0f - p1.extents.z);
		m_shadowBoxPoints[2] = p1.center + new Vector3(p1.extents.x, p1.extents.y, 0f - p1.extents.z);
		m_shadowBoxPoints[3] = p1.center + new Vector3(0f - p1.extents.x, p1.extents.y, 0f - p1.extents.z);
		m_shadowBoxPoints[4] = p1.center + new Vector3(p1.extents.x, 0f - p1.extents.y, p1.extents.z);
		m_shadowBoxPoints[5] = p1.center + new Vector3(0f - p1.extents.x, 0f - p1.extents.y, p1.extents.z);
		m_shadowBoxPoints[6] = p1.center + new Vector3(0f - p1.extents.x, p1.extents.y, p1.extents.z);
		m_shadowBoxPoints[7] = p1.max;
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		for (int i = 0; i < m_shadowBoxPoints.Length; i++)
		{
			m_shadowBoxPoints[i] = p2.InverseTransformPoint(m_shadowBoxPoints[i]);
			if (m_shadowBoxPoints[i].x < vector.x)
			{
				vector.x = m_shadowBoxPoints[i].x;
			}
			if (m_shadowBoxPoints[i].y < vector.y)
			{
				vector.y = m_shadowBoxPoints[i].y;
			}
			if (m_shadowBoxPoints[i].z < vector.z)
			{
				vector.z = m_shadowBoxPoints[i].z;
			}
			if (m_shadowBoxPoints[i].x > vector2.x)
			{
				vector2.x = m_shadowBoxPoints[i].x;
			}
			if (m_shadowBoxPoints[i].y > vector2.y)
			{
				vector2.y = m_shadowBoxPoints[i].y;
			}
			if (m_shadowBoxPoints[i].z > vector2.z)
			{
				vector2.z = m_shadowBoxPoints[i].z;
			}
		}
		p3 = vector;
		p4 = vector2;
	}

	private static Bounds TransformBounds(Bounds p1, Transform p2)
	{
		Vector3 size = RotateExtents(p1.size, Quaternion.Inverse(p2.rotation));
		Vector3 center = p2.InverseTransformPoint(p1.center);
		return new Bounds(center, size);
	}

	private void CalculatePlayerBoundInLightSpace(List<Renderer> p1)
	{
		m_rendererBound.center = Vector3.zero;
		m_rendererBound.size = Vector3.zero;
		if (m_mainLight == null || p1 == null || p1.Count < 1)
		{
			return;
		}
		Renderer renderer = p1.get_Item(0);
		if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
		{
			return;
		}
		foreach (Renderer item in p1)
		{
			if (!(item.bounds.extents == Vector3.zero))
			{
				if (m_rendererBound.extents.magnitude < float.Epsilon)
				{
					m_rendererBound = TransformBounds(item.bounds, m_mainLight.transform);
				}
				else
				{
					m_rendererBound.Encapsulate(TransformBounds(item.bounds, m_mainLight.transform));
				}
			}
		}
	}

	private void ComputeBestFitFrustumLightSpace(Camera p1, Bounds p2)
	{
		Vector3 position = p2.center - Vector3.forward * p2.extents.z;
		Vector3 position2 = m_mainLight.transform.TransformPoint(position);
		p1.transform.SetPositionAndRotation(position2, m_mainLight.transform.rotation);
		p1.nearClipPlane = 0f;
		p1.farClipPlane = p2.extents.z * 2f;
		Vector3 extents = p2.extents;
		float height = 1f;
		float num = p2.extents.x / p2.extents.y;
		p1.orthographicSize = extents.y;
		if (extents.y < extents.x)
		{
			p1.orthographicSize = extents.x;
			num = extents.y / extents.x;
		}
		p1.rect = ((num < 1f) ? new Rect(0f, 0f, num, height) : new Rect(0f, 0f, 1f, 1f / num));
	}

	private void InitDynamicObjList()
	{
		if (m_dynamicObjRendersList == null)
		{
			m_dynamicObjRendersList = new List<Renderer>();
		}
		else
		{
			m_dynamicObjRendersList.Clear();
		}
		if (m_tmpRenderersList == null)
		{
			m_tmpRenderersList = new List<Renderer>();
		}
		else
		{
			m_tmpRenderersList.Clear();
		}
	}

	private void CalculateRendersBound(List<Renderer> p1)
	{
		m_rendererBound.center = Vector3.zero;
		m_rendererBound.size = Vector3.zero;
		if (p1 == null || p1.Count < 1)
		{
			return;
		}
		foreach (Renderer item in p1)
		{
			if (!(item == null) && item.enabled && item.gameObject.activeInHierarchy && item.isVisible && !(item.bounds.extents == Vector3.zero))
			{
				if (m_rendererBound.extents.magnitude < float.Epsilon)
				{
					m_rendererBound = item.bounds;
				}
				else
				{
					m_rendererBound.Encapsulate(item.bounds);
				}
			}
		}
	}

	private static Vector2Int GetAtlasSize(int p1, int p2, int p3)
	{
		Vector2Int result = new Vector2Int(p1, p2);
		int num = p1 / result.x;
		int num2 = p2 / result.y;
		while (num * num2 < p3)
		{
			if (num2 > num)
			{
				num++;
				result.y = p2 / num;
			}
			else
			{
				num2++;
				result.x = p1 / num2;
			}
		}
		return result;
	}

	protected Matrix4x4 GetShadowTransform(Matrix4x4 p1, Matrix4x4 p2, int p3, int p4, int p5, int p6)
	{
		if (SystemInfo.usesReversedZBuffer)
		{
			p1.m20 = 0f - p1.m20;
			p1.m21 = 0f - p1.m21;
			p1.m22 = 0f - p1.m22;
			p1.m23 = 0f - p1.m23;
		}
		Matrix4x4 matrix4x = p1 * p2;
		int characterCount = m_characterCount;
		float num = 1f / (float)p3;
		float num2 = 1f / (float)p4;
		float num3 = num - 1f;
		float num4 = ((characterCount > 2) ? (num2 - 1f) : 0f);
		Matrix4x4 identity = Matrix4x4.identity;
		if (characterCount <= 1)
		{
			return identity * matrix4x;
		}
		identity.m00 = num;
		identity.m11 = num2;
		identity.m03 = num3 + (float)p5 / (float)p3 * 2f;
		identity.m13 = num4 + (float)p6 / (float)p4 * 2f;
		return identity * matrix4x;
	}

	private void SetWorldToShadowMatrix()
	{
		Shader.SetGlobalMatrix(m_characterWorldToShadowHash, m_characterWorldToShadowList);
	}

	private void SetVariables()
	{
		m_shaderParams.x = (HasDynamicRendererInScreen ? 1 : 0);
		m_shaderParams.y = 0f;
		m_shaderParams.z = 0f;
		m_shaderParams.w = 0f;
		Shader.SetGlobalVector(m_characterShadowParams, m_shaderParams);
		Shader.SetGlobalFloat(m_characterShadowStrength, m_mainLight.shadowStrength);
	}

	private void SetConstBuffer()
	{
		if (HasDynamicRendererInScreen)
		{
			SetVariables();
			SetWorldToShadowMatrix();
		}
		else
		{
			Shader.SetGlobalVector(m_characterShadowParams, m_defaultParams);
		}
	}

	private void CleanMainLightTransform()
	{
		if (!(m_mainLight == null))
		{
			m_mainLight.transform.localScale = Vector3.one;
		}
	}

	private void Update()
	{
		if (m_isInit)
		{
			UpdateShadow();
		}
	}

	public bool IsValid()
	{
		if (m_enableStaticShadow && m_staticShadowBoundObject != null && m_mainCamera != null && m_depthCamera != null)
		{
			return m_mainLight != null;
		}
		return false;
	}

	public void Init()
	{
		InitShadow();
		Singleton<BJCustomShadowMananger>.Instance.BJCustomShadowObject = this;
		m_isInit = true;
	}

	public void UnInit()
	{
		m_isInit = false;
		Singleton<BJCustomShadowMananger>.Instance.BJCustomShadowObject = null;
		UnInitShadow();
		RecoverBuiltinShadow();
	}

	private void InitShadow()
	{
		InitShadersAndMaterialsForShadow();
		InitData();
	}

	private void UnInitShadow()
	{
		ClearStaticShadow();
		ClearShadowMaps();
		ClearAllCachedData();
		ClearKeyWord();
	}

	private void UpdateShadow()
	{
		UpdateShadowQuality();
		ResetMainCamera();
		UpdateCharacterShadow();
		UpdateRuntimeStaticShadow();
		UpdateKeyWord();
	}

	private void ResetMainCamera()
	{
		if (Application.isPlaying)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
			if (gameObject != null)
			{
				m_mainCamera = gameObject.GetComponent<Camera>();
			}
		}
	}

	private void CollectSceneName()
	{
		if (Application.isPlaying)
		{
			m_sceneName = SceneManager.GetActiveScene().name;
		}
	}

	private void CloseBoundRenderer()
	{
	}

	private void AutoConfigureShadow()
	{
	}

	private void InitData()
	{
		m_rendererBound = new Bounds(Vector3.zero, Vector3.zero);
		m_shaderParams = new Vector4(0f, 0f, 0f, 0f);
		UpdateShadowQuality();
		InitStaticShadowData();
	}

	private void UpdateShadowQuality()
	{
		m_shadowQuality = Singleton<QualityManager>.Instance.CurrentQuality;
		if (!Application.isPlaying)
		{
			m_shadowQuality = QualityManager.EQuality.EHigh;
		}
		if (!Application.isMobilePlatform)
		{
			m_shadowQuality = QualityManager.EQuality.EHigh;
		}
	}

	private void InitShadersAndMaterialsForShadow()
	{
		if (m_renderCharacterDepthShader == null)
		{
			m_renderCharacterDepthShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/Sceneshader/ProjectUStandard_ShadowCaster.shader") as Shader;
		}
		if (m_renderCharacterDepthShader == null)
		{
			Debug.LogError("Character Shadow shader == null");
		}
		Debug.Log("Awake - FindShaders");
		m_renderCharacterDepthMat = new Material(m_renderCharacterDepthShader);
	}

	private void ClearAllCachedData()
	{
		UnityEngine.Object.DestroyImmediate(m_renderCharacterDepthMat);
	}

	private void UpdateKeyWord()
	{
		if (StaticShadowMapActive)
		{
			if (!Shader.IsKeywordEnabled(kStaticShadowKeyWord))
			{
				Shader.EnableKeyword(kStaticShadowKeyWord);
			}
		}
		else if (Shader.IsKeywordEnabled(kStaticShadowKeyWord))
		{
			Shader.DisableKeyword(kStaticShadowKeyWord);
		}
	}

	private void ClearKeyWord()
	{
		Shader.DisableKeyword(kStaticShadowKeyWord);
	}

	private void CloseBuiltinShadow()
	{
		if (!(m_mainLight == null) && !m_staticShadowRecorded)
		{
			m_originalShadow = m_mainLight.shadows;
			m_mainLight.shadows = LightShadows.None;
			m_staticShadowRecorded = true;
		}
	}

	private void RecoverBuiltinShadow()
	{
		RecoverLightShadow();
		ClearKeyWord();
	}

	private void RecoverLightShadow()
	{
		if (!(m_mainLight == null) && m_staticShadowRecorded)
		{
			m_mainLight.shadows = m_originalShadow;
			m_staticShadowRecorded = false;
		}
	}

	private UnityEngine.Object GetObject(string p1)
	{
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<UnityEngine.Object>(p1);
		}
		return null;
	}
}
