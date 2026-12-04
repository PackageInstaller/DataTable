using System;
using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlanarShadowController : MonoBehaviour
{
	private class PlanarShadowCasterPass : ScriptableRenderPass
	{
		private string profilerTag = "Planar Shadow Caster";

		private static readonly string m_Keyword = "_PLANAR_SHADOW";

		private Material m_ShadowMat;

		private Material m_ShadowBlurMat;

		private RTHandle m_CurrentShadowRT;

		private RTHandle m_BackShadowRT;

		private List<ShaderTagId> m_PlanarShadowList;

		public PlanarShadowCasterPass(RenderPassEvent evt, Material material, Material blurMaterial)
		{
			renderPassEvent = evt;
			m_ShadowMat = material;
			m_ShadowBlurMat = blurMaterial;
			profilingSampler = new ProfilingSampler(profilerTag);
			m_PlanarShadowList = new List<ShaderTagId>();
			m_PlanarShadowList.Add(new ShaderTagId("PlanerShadowCaster"));
			useCustomSetRenderTarget = true;
		}

		public void SetUp()
		{
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			base.Configure(cmd, cameraTextureDescriptor);
			RenderTextureDescriptor descriptor = cameraTextureDescriptor;
			descriptor.width = 512;
			descriptor.height = 512;
			descriptor.depthBufferBits = 0;
			descriptor.colorFormat = RenderTextureFormat.RHalf;
			descriptor.msaaSamples = 1;
			descriptor.depthBufferBits = 0;
			RenderingUtils.ReAllocateIfNeeded(ref m_CurrentShadowRT, in descriptor, FilterMode.Point, TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "ShadowRT0");
			RenderingUtils.ReAllocateIfNeeded(ref m_BackShadowRT, in descriptor, FilterMode.Point, TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "ShadowRT1");
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			UnityEngine.Rendering.Universal.CameraData cameraData = renderingData.cameraData;
			CommandBuffer commandBuffer = CommandBufferPool.Get();
			using (new ProfilingScope(commandBuffer, profilingSampler))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				Matrix4x4 viewMatrix = cameraData.GetViewMatrix();
				Matrix4x4 projectionMatrix = cameraData.GetProjectionMatrix();
				commandBuffer.EnableShaderKeyword(m_Keyword);
				commandBuffer.SetRenderTarget(m_BackShadowRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white, 1f);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				DrawingSettings drawingSettings = CreateDrawingSettings(m_PlanarShadowList, ref renderingData, SortingCriteria.CommonOpaque);
				FilteringSettings filteringSettings = new FilteringSettings(new RenderQueueRange(0, 5000));
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				commandBuffer.DisableShaderKeyword(m_Keyword);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				m_ShadowBlurMat.SetTexture(MainTexID, m_BackShadowRT);
				commandBuffer.SetRenderTarget(m_CurrentShadowRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_ShadowBlurMat, 0, 0);
				commandBuffer.SetGlobalTexture(PlanarShadowTextureID, m_CurrentShadowRT);
				commandBuffer.SetViewProjectionMatrices(viewMatrix, projectionMatrix);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		public static Matrix4x4 CreateViewMatrix(Vector3 planeCenter, Vector3 planeNormal, Vector3 planeUp, float distance = 10f)
		{
			Vector3 vector = -planeNormal.normalized;
			if (planeUp == Vector3.zero)
			{
				Vector3 rhs = ((Mathf.Abs(Vector3.Dot(vector, Vector3.up)) < 0.99f) ? Vector3.up : Vector3.right);
				planeUp = Vector3.Cross(Vector3.Cross(vector, rhs), vector).normalized;
			}
			Vector3 normalized = planeUp.normalized;
			Vector3 normalized2 = Vector3.Cross(normalized, vector).normalized;
			normalized = Vector3.Cross(vector, normalized2);
			Vector3 rhs2 = planeCenter + planeNormal.normalized * distance;
			Matrix4x4 result = default;
			result.SetRow(0, new Vector4(normalized2.x, normalized2.y, normalized2.z, 0f - Vector3.Dot(normalized2, rhs2)));
			result.SetRow(1, new Vector4(normalized.x, normalized.y, normalized.z, 0f - Vector3.Dot(normalized, rhs2)));
			result.SetRow(2, new Vector4(vector.x, vector.y, vector.z, 0f - Vector3.Dot(vector, rhs2)));
			result.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
			return result;
		}

		public static Matrix4x4 CreateOrthographicMatrix(Vector3 planeBottomLeft, Vector3 planeTopRight, Vector3 planeCenter, Vector3 planeRight, Vector3 planeUp, float near = 0.1f, float far = 100f)
		{
			Vector3 lhs = planeBottomLeft - planeCenter;
			Vector3 lhs2 = planeTopRight - planeCenter;
			float left = Vector3.Dot(lhs, planeRight.normalized);
			float right = Vector3.Dot(lhs2, planeRight.normalized);
			float bottom = Vector3.Dot(lhs, planeUp.normalized);
			float top = Vector3.Dot(lhs2, planeUp.normalized);
			return Matrix4x4.Ortho(left, right, bottom, top, near, far);
		}

		public void ReleaseRT()
		{
			m_CurrentShadowRT?.Release();
			m_BackShadowRT?.Release();
		}
	}

	public List<SkinnedMeshRenderer> m_Renderers = new List<SkinnedMeshRenderer>();

	public Transform m_CustomLight;

	private Bounds m_CurrentBounds;

	private bool m_Inited;

	private bool m_LightDirty;

	private bool m_BoundsDirty;

	private Vector3 m_LastLightDirection;

	private Vector3 m_LastTransformPosition;

	private Vector3 m_LastTransformScale;

	private Vector3[] m_BoundsPositions;

	private Vector3[] m_ProjectedPositions;

	private Plane m_PlanarParameter;

	private Vector3 m_PlaneUDir;

	private Vector3 m_PlaneVDir;

	private Vector4 m_PlaneSize;

	private Vector4 m_StandPosUV;

	private Material m_ShadowMaterial;

	private Material m_ShadowBlurMaterial;

	public bool m_CustomBounds = true;

	private static readonly List<PlanarShadowController> s_Controllers = new List<PlanarShadowController>();

	private static readonly List<SkinnedMeshRenderer> s_GlobalRenderers = new List<SkinnedMeshRenderer>();

	private static readonly HashSet<SkinnedMeshRenderer> s_RendererSet = new HashSet<SkinnedMeshRenderer>();

	private static PlanarShadowController s_MasterController;

	private static Bounds s_GlobalBounds;

	private static bool s_GlobalBoundsValid;

	private bool m_IsRegistered;

	private PlanarShadowCasterPass m_ShadowCasterPass;

	public float m_RadiusScale = 3f;

	[Range(0f, 1f)]
	public float m_EnlightScale;

	private static readonly int PlanarShadowLightDirID = Shader.PropertyToID("_PlanarShadowLightDir");

	private static readonly int PlaneScaledRightDirWSID = Shader.PropertyToID("_PlaneScaledRightDirWS");

	private static readonly int PlaneScaledUpDirWSID = Shader.PropertyToID("_PlaneScaledUpDirWS");

	private static readonly int PlanarParameterID = Shader.PropertyToID("_PlanarParameter");

	private static readonly int PlanarShadowTextureID = Shader.PropertyToID("_PlanarShadowTexture");

	private static readonly int BlurScaleID = Shader.PropertyToID("_BlurScale");

	private static readonly int EnlightScaleID = Shader.PropertyToID("_EnlightScale");

	private static readonly int StandPosUVID = Shader.PropertyToID("_StandPosUV");

	private static readonly int MainTexID = Shader.PropertyToID("_MainTex");

	private bool IsMaster => (object)s_MasterController == this;

	private void RegisterController()
	{
		if (!m_IsRegistered)
		{
			m_IsRegistered = true;
			s_Controllers.Add(this);
			EnsureMasterAssigned();
			RefreshGlobalRenderers();
			Signals.Get<ChangeRoleSkinShadowLightSignal>().AddListener(OnChangeRoleSkinShadowLight);
		}
	}

	private void DeregisterController()
	{
		if (m_IsRegistered)
		{
			if (IsMaster)
			{
				ResignMasterRole();
			}
			m_IsRegistered = false;
			s_Controllers.Remove(this);
			s_GlobalBoundsValid = false;
			RefreshGlobalRenderers();
			EnsureMasterAssigned();
			Signals.Get<ChangeRoleSkinShadowLightSignal>().RemoveListener(OnChangeRoleSkinShadowLight);
		}
	}

	private void OnChangeRoleSkinShadowLight(Transform shadowLight)
	{
		if (!(shadowLight == null))
		{
			m_CustomLight = shadowLight;
		}
	}

	private static void EnsureMasterAssigned()
	{
		for (int num = s_Controllers.Count - 1; num >= 0; num--)
		{
			if (s_Controllers.get_Item(num) == null)
			{
				s_Controllers.RemoveAt(num);
			}
		}
		if (s_MasterController != null && s_Controllers.Contains(s_MasterController))
		{
			return;
		}
		PlanarShadowController planarShadowController = null;
		foreach (PlanarShadowController s_Controller in s_Controllers)
		{
			if (s_Controller != null)
			{
				planarShadowController = s_Controller;
				break;
			}
		}
		if (planarShadowController == null)
		{
			s_MasterController = null;
			return;
		}
		s_MasterController = planarShadowController;
		s_MasterController.OnBecameMaster();
	}

	private static void RefreshGlobalRenderers()
	{
		HashSet<SkinnedMeshRenderer> hashSet = new HashSet<SkinnedMeshRenderer>(s_GlobalRenderers);
		s_RendererSet.Clear();
		s_GlobalRenderers.Clear();
		bool flag = false;
		foreach (PlanarShadowController s_Controller in s_Controllers)
		{
			if (s_Controller == null)
			{
				continue;
			}
			List<SkinnedMeshRenderer> renderers = s_Controller.m_Renderers;
			if (renderers == null)
			{
				continue;
			}
			for (int i = 0; i < renderers.Count; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = renderers.get_Item(i);
				if (!(skinnedMeshRenderer == null) && s_RendererSet.Add(skinnedMeshRenderer))
				{
					s_GlobalRenderers.Add(skinnedMeshRenderer);
					if (!hashSet.Remove(skinnedMeshRenderer))
					{
						flag = true;
					}
				}
			}
		}
		if (hashSet.Count > 0)
		{
			flag = true;
		}
		if (flag)
		{
			s_GlobalBoundsValid = false;
			if (s_MasterController != null)
			{
				s_MasterController.m_BoundsDirty = true;
			}
		}
	}

	private void OnBecameMaster()
	{
		m_LightDirty = true;
		m_BoundsDirty = true;
		s_GlobalBoundsValid = false;
		if (Application.isPlaying && isActiveAndEnabled)
		{
			RenderPipelineManager.beginCameraRendering -= EnqueuePlanarShadowCasterPass;
			RenderPipelineManager.beginCameraRendering += EnqueuePlanarShadowCasterPass;
			m_ShadowCasterPass?.SetUp();
		}
	}

	private void ResignMasterRole()
	{
		if (Application.isPlaying)
		{
			RenderPipelineManager.beginCameraRendering -= EnqueuePlanarShadowCasterPass;
			m_ShadowCasterPass?.ReleaseRT();
		}
		if ((object)s_MasterController == this)
		{
			s_MasterController = null;
		}
		m_Inited = false;
	}

	private void Awake()
	{
		m_BoundsPositions = new Vector3[8];
		m_ProjectedPositions = new Vector3[8];
		m_CurrentBounds = new Bounds(transform.position + 0.5f * Vector3.up * transform.localScale.y, transform.localScale);
		m_BoundsPositions[0] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, Vector3.one);
		m_BoundsPositions[1] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, 1f, -1f));
		m_BoundsPositions[2] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, 1f, -1f));
		m_BoundsPositions[3] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, 1f, 1f));
		m_BoundsPositions[4] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, -1f, 1f));
		m_BoundsPositions[5] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, -1f, -1f));
		m_BoundsPositions[6] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, -Vector3.one);
		m_BoundsPositions[7] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, -1f, 1f));
		if (m_ShadowBlurMaterial == null)
		{
			Shader shader = AssetFacade4Lobby.LoadAsset<Shader>("Assets/GameRes/Shader/GF2URP/environment/Shader_ShadowBlur.shader");
			m_ShadowBlurMaterial = new Material(shader);
		}
		m_ShadowCasterPass = new PlanarShadowCasterPass(RenderPassEvent.BeforeRenderingShadows, m_ShadowMaterial, m_ShadowBlurMaterial);
		m_Inited = false;
		if (m_CustomLight != null)
		{
			m_LastLightDirection = m_CustomLight.forward;
		}
		if (m_CustomBounds)
		{
			m_LastTransformPosition = transform.position;
			m_LastTransformScale = transform.localScale;
		}
		m_LightDirty = true;
		m_BoundsDirty = true;
		RegisterController();
		if (IsMaster)
		{
			GetSizeOfShadowPlane();
		}
	}

	private void Update()
	{
		if (!IsMaster)
		{
			return;
		}
		if (!m_Inited)
		{
			GetSizeOfShadowPlane();
			m_ShadowCasterPass.SetUp();
			Shader.SetGlobalVector(PlanarShadowLightDirID, Vector4.zero);
			Shader.SetGlobalVector(PlaneScaledRightDirWSID, Vector4.zero);
			Shader.SetGlobalVector(PlaneScaledUpDirWSID, Vector4.zero);
			return;
		}
		bool success = true;
		Bounds boundsForRenderers = GetBoundsForRenderers(s_GlobalRenderers, out success);
		if (success)
		{
			transform.position = new Vector3(boundsForRenderers.center.x, boundsForRenderers.min.y, boundsForRenderers.center.z);
		}
		CheckBoundsDirty();
		if (m_BoundsDirty)
		{
			GetSizeOfShadowPlane();
		}
		else
		{
			CheckLightDirty();
			if (m_LightDirty)
			{
				UpdatePlaneParameters();
				m_LightDirty = false;
			}
		}
		m_ShadowBlurMaterial.SetFloat(BlurScaleID, m_RadiusScale);
		m_ShadowBlurMaterial.SetFloat(EnlightScaleID, m_EnlightScale);
	}

	private void CheckLightDirty()
	{
		if (!(m_CustomLight == null))
		{
			Vector3 forward = m_CustomLight.forward;
			if (Vector3.Distance(forward, m_LastLightDirection) > 0.001f)
			{
				m_LightDirty = true;
			}
			m_LastLightDirection = forward;
		}
	}

	private void CheckBoundsDirty()
	{
		if (m_CustomBounds)
		{
			Vector3 position = transform.position;
			Vector3 localScale = transform.localScale;
			if (Vector3.Distance(position, m_LastTransformPosition) > 0.001f || Vector3.Distance(localScale, m_LastTransformScale) > 0.001f)
			{
				m_BoundsDirty = true;
			}
			m_LastTransformPosition = position;
			m_LastTransformScale = localScale;
		}
		else
		{
			m_BoundsDirty = true;
		}
	}

	private void OnEnable()
	{
		RegisterController();
		if (IsMaster && Application.isPlaying && m_Inited)
		{
			m_ShadowCasterPass.SetUp();
		}
	}

	private void OnDisable()
	{
		DeregisterController();
	}

	private void GetSizeOfShadowPlane(bool forceDo = false)
	{
		if (IsMaster && !(m_CustomLight == null))
		{
			UpdateBounds();
			UpdatePlaneParameters();
			m_Inited = true;
			m_BoundsDirty = false;
			m_LightDirty = false;
		}
	}

	private void UpdateBounds()
	{
		bool success = true;
		Bounds boundsForRenderers = GetBoundsForRenderers(s_GlobalRenderers, out success);
		Bounds currentBounds;
		if (success)
		{
			currentBounds = boundsForRenderers;
			if (m_CustomBounds)
			{
				Bounds bounds = new Bounds(transform.position + 0.5f * Vector3.up * transform.localScale.y, transform.localScale);
				bounds.Encapsulate(boundsForRenderers);
				currentBounds = bounds;
			}
		}
		else
		{
			if (!m_CustomBounds)
			{
				Debug.LogError("Planar Shadow Bounds is not Valid !!!");
				return;
			}
			currentBounds = new Bounds(transform.position + 0.5f * Vector3.up * transform.localScale.y, transform.localScale);
		}
		m_CurrentBounds = currentBounds;
		s_GlobalBounds = currentBounds;
		s_GlobalBoundsValid = success || m_CustomBounds;
		m_BoundsPositions[0] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, Vector3.one);
		m_BoundsPositions[1] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, 1f, -1f));
		m_BoundsPositions[2] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, 1f, -1f));
		m_BoundsPositions[3] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, 1f, 1f));
		m_BoundsPositions[4] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, -1f, 1f));
		m_BoundsPositions[5] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(1f, -1f, -1f));
		m_BoundsPositions[6] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, -Vector3.one);
		m_BoundsPositions[7] = m_CurrentBounds.center + Vector3.Scale(m_CurrentBounds.extents, new Vector3(-1f, -1f, 1f));
	}

	private void UpdatePlaneParameters()
	{
		Vector3 inNormal = -m_CustomLight.forward;
		m_PlaneUDir = m_CustomLight.right;
		m_PlaneVDir = m_CustomLight.up;
		m_PlanarParameter = new Plane(inNormal, transform.position);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		for (int i = 0; i < 8; i++)
		{
			m_ProjectedPositions[i] = m_PlanarParameter.ClosestPointOnPlane(m_BoundsPositions[i]);
			float b = Vector3.Dot(m_ProjectedPositions[i] - transform.position, m_PlaneUDir);
			float b2 = Vector3.Dot(m_ProjectedPositions[i] - transform.position, m_PlaneVDir);
			num = Mathf.Min(num, b);
			num2 = Mathf.Max(num2, b);
			num3 = Mathf.Min(num3, b2);
			num4 = Mathf.Max(num4, b2);
		}
		m_PlaneSize = new Vector4(num, num3, num2, num4);
		if (Application.isPlaying)
		{
			Vector3 vector = 0.5f * (m_PlaneSize.x + m_PlaneSize.z) * m_PlaneUDir + 0.5f * (m_PlaneSize.y + m_PlaneSize.w) * m_PlaneVDir + transform.position;
			Vector4 value = m_CustomLight.forward;
			value.w = vector.x;
			Shader.SetGlobalVector(PlanarShadowLightDirID, value);
			Vector4 vector2 = m_PlaneUDir * 2f / (m_PlaneSize.z - m_PlaneSize.x);
			vector2.w = vector.y;
			Shader.SetGlobalVector(PlaneScaledRightDirWSID, vector2);
			Vector4 vector3 = m_PlaneVDir * 2f / (m_PlaneSize.w - m_PlaneSize.y);
			vector3.w = vector.z;
			Shader.SetGlobalVector(PlaneScaledUpDirWSID, vector3);
			Vector3 lhs = transform.position - vector;
			m_StandPosUV = Vector2.one * 0.5f + new Vector2(Vector3.Dot(lhs, 0.5f * vector2), Vector3.Dot(lhs, 0.5f * vector3));
			m_StandPosUV.z = m_PlaneSize.z - m_PlaneSize.x;
			m_StandPosUV.w = m_PlaneSize.w - m_PlaneSize.y;
			Shader.SetGlobalVector(PlanarParameterID, new Vector4(m_PlanarParameter.normal.x, m_PlanarParameter.normal.y, m_PlanarParameter.normal.z, m_PlanarParameter.distance));
			m_ShadowBlurMaterial.SetVector(StandPosUVID, m_StandPosUV);
		}
	}

	public void EnqueuePlanarShadowCasterPass(ScriptableRenderContext context, Camera camera)
	{
		if (IsMaster && m_Inited && !(camera == null) && camera.cameraType == CameraType.Game)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData != null && universalAdditionalCameraData.ex_RenderType == EX_CameraRenderType.Scene)
			{
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_ShadowCasterPass);
			}
		}
	}

	public Vector3 GetProjectPosition(Vector3 posWS)
	{
		Vector3 forward = m_CustomLight.forward;
		float x = Vector3.Dot(forward, m_PlanarParameter.normal);
		float num = (float)MathF.Sign(x) * MathF.Max(MathF.Abs(x), 1E-06f);
		float num2 = (m_PlanarParameter.distance - Vector3.Dot(posWS, m_PlanarParameter.normal)) / num;
		return posWS + num2 * forward;
	}

	public static Bounds GetBoundsForRenderers(IList<SkinnedMeshRenderer> renderers, out bool success)
	{
		int num = 0;
		Bounds result = default;
		if (renderers == null)
		{
			success = false;
			return result;
		}
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				if (num == 0)
				{
					result = renderer.bounds;
				}
				else
				{
					result.Encapsulate(renderer.bounds);
				}
				num++;
			}
		}
		success = num != 0;
		return result;
	}
}
