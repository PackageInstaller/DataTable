using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;

public class NewCharacterPass : MonoBehaviour
{
	public enum BrightenQualityMode
	{
		High,
		Medium
	}

	private class SubMeshRenderInfo
	{
		public Renderer m_renderer;

		public float m_distanceToCamera;

		public int m_originalOrder;

		public int m_subMeshIndex;

		public Material m_mtl;

		public int m_renderQueue;

		public List<int> m_passIndices;

		public SubMeshRenderInfo(Renderer p1, float p2, int p3, int p4, Material p5, List<int> p6)
		{
			m_renderer = p1;
			m_distanceToCamera = p2;
			m_originalOrder = p3;
			m_subMeshIndex = p4;
			m_mtl = p5;
			m_renderQueue = m_mtl.renderQueue;
			m_passIndices = p6;
		}
	}

	private class TransparentSubMeshRenderInfo : SubMeshRenderInfo, IComparable<TransparentSubMeshRenderInfo>
	{
		public TransparentSubMeshRenderInfo(Renderer p1, float p2, int p3, int p4, Material p5, List<int> p6)
			: base(p1, p2, p3, p4, p5, p6)
		{
		}

		public int CompareTo(TransparentSubMeshRenderInfo p1)
		{
			int num = m_renderQueue.CompareTo(p1.m_renderQueue);
			if (num != 0)
			{
				return num;
			}
			num = p1.m_distanceToCamera.CompareTo(m_distanceToCamera);
			if (num != 0)
			{
				return num;
			}
			if (m_originalOrder == p1.m_originalOrder)
			{
				num = m_subMeshIndex.CompareTo(p1.m_subMeshIndex);
				if (num != 0)
				{
					return num;
				}
			}
			return m_originalOrder.CompareTo(p1.m_originalOrder);
		}
	}

	private class OpaqueSubMeshRenderInfo : SubMeshRenderInfo, IComparable<OpaqueSubMeshRenderInfo>
	{
		public OpaqueSubMeshRenderInfo(Renderer p1, float p2, int p3, int p4, Material p5, List<int> p6)
			: base(p1, p2, p3, p4, p5, p6)
		{
		}

		public int CompareTo(OpaqueSubMeshRenderInfo p1)
		{
			int num = m_renderQueue.CompareTo(p1.m_renderQueue);
			if (num != 0)
			{
				return num;
			}
			num = m_distanceToCamera.CompareTo(p1.m_distanceToCamera);
			if (num != 0)
			{
				return num;
			}
			return m_originalOrder.CompareTo(p1.m_originalOrder);
		}
	}

	public class Keywords
	{
		public static readonly string m_debug = "BJ_POST_OUTLINE_DEBUG";
	}

	public class ConstantBuffer
	{
		public static readonly int m_params = Shader.PropertyToID("_BJPostOutline_Params");

		public static readonly int m_params1 = Shader.PropertyToID("_BJPostOutline_Params1");

		public static readonly int m_params2 = Shader.PropertyToID("_BJPostOutline_Params2");

		public static readonly int m_invCameraVPParams = Shader.PropertyToID("_InvCameraViewProj");

		public static readonly int s_sourceTex = Shader.PropertyToID("_BJBrightenEffect_SourceTex");

		public static readonly int s_originalTex = Shader.PropertyToID("_BJBrightenEffect_OriginalTex");

		public static readonly int s_bluredTex = Shader.PropertyToID("_BJBrightenEffect_BluredTex");

		public static readonly int s_characterMaskTex = Shader.PropertyToID("_BJBrightenEffect_CharacterMaskTex");

		public static readonly int s_blurParam1 = Shader.PropertyToID("_BJBlur_Param1");
	}

	[Tooltip("需要角色描边")]
	[SerializeField]
	private bool m_needCharacterOutline = true;

	[Tooltip("需要后处理描边")]
	[SerializeField]
	private bool m_needPostOutline = true;

	[Tooltip("启用Debug模式")]
	[SerializeField]
	public bool m_enableDebugMode;

	[Range(0f, 10000f)]
	[Tooltip("描边宽度")]
	[SerializeField]
	public float m_outlineThickness = 234f;

	[Range(0f, 10f)]
	[Tooltip("描边阈值")]
	[SerializeField]
	public float m_threshold = 3f;

	[Range(0f, 100f)]
	[Tooltip("描边最大距离")]
	[SerializeField]
	public float m_maxDistance = 16.2f;

	private const string m_shaderPathPostOutline = "Assets/GameProject/RuntimeAssets/Shader_ABS/NewCharacterShaders/PostOutlineShaders/PostOutline.shader";

	private Shader m_postOutlineShader;

	private Material m_postOutlineMtl;

	[Tooltip("启用角色变亮效果")]
	[SerializeField]
	private bool m_needBrightenEfect = true;

	[Tooltip("变亮效果质量")]
	[SerializeField]
	private BrightenQualityMode m_brightenQualityMode = BrightenQualityMode.Medium;

	[Range(0f, 100f)]
	[Tooltip("模糊大小")]
	[SerializeField]
	public float m_blurSize = 20f;

	private const string m_shaderPathBrightenEffect = "Assets/GameProject/RuntimeAssets/Shader_ABS/NewCharacterShaders/BrightenEffectShaders/BrightenDarkRegion.shader";

	private Shader m_brightenEffectShader;

	private Material m_brightenEffectMtl;

	private Camera m_camera;

	private RenderTexture m_cameraColorBuffer;

	private RenderTexture m_cameraDepthBuffer;

	private static readonly int m_postOutlineData1RTHash = Shader.PropertyToID("CharacterOutlineData");

	private static readonly int m_postOutlineData2RTHash = Shader.PropertyToID("CharacterOutlineData2");

	private RenderTexture m_postOutlineData1RT;

	private RenderTexture m_postOutlineData2RT;

	private RenderTexture m_placeholderRT;

	private RenderTargetIdentifier[] m_characterPostOutlineRTI;

	private RenderTexture m_brightenEffectRT;

	private RenderTexture m_characterMaskPrefilterRT;

	private RenderTexture m_prefilterAndBluredRT;

	private RenderTexture m_bluredHorizonRT;

	private float m_widthReciprocal;

	private float m_heightReciprocal;

	private int m_antiAliasing = 1;

	private int m_screenWidth;

	private int m_screenHeight;

	private static Color m_blackColor = new Color(0f, 0f, 0f, 0f);

	private static string m_postOutlineFeature = "BJ_ENABLE_POST_OUTLINE_DATA";

	private static string[] m_opaqueForwardShaderPassName = new string[2] { "TRANSPARENTDRAWFRONTPASS", "FORWARDPASS" };

	private static string m_opaqueOutlineShaderPassName = "OUTLINEPASS";

	private bool m_chacterOutlineEnable = true;

	private bool m_postOutlineEnable = true;

	private bool m_brightenEffectEnable = true;

	private bool m_chacterOutlineActive;

	private bool m_postOutlineActive;

	private bool m_brightenEffectActive;

	private List<Renderer> m_characterInfos = new List<Renderer>();

	private List<OpaqueSubMeshRenderInfo> m_cachedCharacterOpaqueParams;

	private List<OpaqueSubMeshRenderInfo> m_cachedCharacterOpaqueOutlineParams;

	private List<Shader> m_cachedCharacterTransparentShaders;

	private static string[] m_characterShaderNameHasSubShader = new string[5] { "BlackJackShader/TraditionalCelFaceForProjectU-TCFaceAlpha", "BlackJackShader/TraditionalCelForProjectU-TCAlpha", "BlackJackShader/TraditionalCelForProjectU-TCSingleSideSimple-TCAlpha", "BlackJackShader/TraditionalCelForProjectU-TransparentCloth", "BlackJackShader/TraditionalCelForProjectU-TransparentClothSimple" };

	private static Mesh s_fullscreenTriangle = null;

	public static Mesh FullscreenTriangle
	{
		get
		{
			if (s_fullscreenTriangle != null)
			{
				return s_fullscreenTriangle;
			}
			s_fullscreenTriangle = new Mesh
			{
				name = "FullScreen Triangle"
			};
			s_fullscreenTriangle.SetVertices(new List<Vector3>
			{
				new Vector3(-1f, -1f, 0f),
				new Vector3(-1f, 3f, 0f),
				new Vector3(3f, -1f, 0f)
			});
			s_fullscreenTriangle.SetIndices(new int[3] { 0, 1, 2 }, MeshTopology.Triangles, 0, calculateBounds: false);
			s_fullscreenTriangle.UploadMeshData(markNoLongerReadable: false);
			s_fullscreenTriangle.hideFlags = HideFlags.HideAndDontSave;
			return s_fullscreenTriangle;
		}
	}

	public bool EnableCharacterOutline
	{
		set
		{
			m_chacterOutlineEnable = value;
			m_chacterOutlineActive = m_needCharacterOutline && m_chacterOutlineEnable;
			ChangeShaderLOD(m_chacterOutlineActive);
		}
	}

	public bool EnablePostOutline
	{
		get
		{
			return m_postOutlineActive;
		}
		set
		{
			m_postOutlineEnable = value;
			bool postOutlineActive = m_postOutlineActive;
			m_postOutlineActive = m_needPostOutline && m_postOutlineEnable;
			UpdateRTs(postOutlineActive != m_postOutlineActive);
			UpdatePostOutlineFeature();
		}
	}

	public bool EnableBrightenEffect
	{
		set
		{
			m_brightenEffectEnable = value;
			bool brightenEffectActive = m_brightenEffectActive;
			m_brightenEffectActive = m_needBrightenEfect && m_brightenEffectEnable;
			UpdateRTs(brightenEffectActive != m_brightenEffectActive);
		}
	}

	public BrightenQualityMode UpdateBrightenQualityMode
	{
		set
		{
			BrightenQualityMode brightenQualityMode = m_brightenQualityMode;
			m_brightenQualityMode = value;
			UpdateRTs(brightenQualityMode != m_brightenQualityMode);
		}
	}

	private void OnDestroy()
	{
		DisposeParams();
		m_characterInfos.Clear();
		if (m_cachedCharacterOpaqueParams != null)
		{
			m_cachedCharacterOpaqueParams.Clear();
		}
		if (m_cachedCharacterOpaqueOutlineParams != null)
		{
			m_cachedCharacterOpaqueOutlineParams.Clear();
		}
	}

	private void InitMaterial()
	{
		if (m_postOutlineShader == null)
		{
			m_postOutlineShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/NewCharacterShaders/PostOutlineShaders/PostOutline.shader") as Shader;
		}
		if (m_postOutlineShader == null)
		{
			Debug.LogError("Post Outline Shader == null");
		}
		m_postOutlineMtl = new Material(m_postOutlineShader);
		if (m_brightenEffectShader == null)
		{
			m_brightenEffectShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/NewCharacterShaders/BrightenEffectShaders/BrightenDarkRegion.shader") as Shader;
		}
		if (m_brightenEffectShader == null)
		{
			Debug.LogError("BrightenEffect Shader == null");
		}
		m_brightenEffectMtl = new Material(m_brightenEffectShader);
	}

	public void UpdateRTs(bool p1 = false)
	{
		int width = UScreen.Width;
		int height = UScreen.Height;
		if (p1 || m_screenHeight != height || m_screenWidth != width)
		{
			CreateRTs();
		}
	}

	private void CreateRTs()
	{
		if (!(m_camera == null))
		{
			ReleaseRTs();
			m_screenWidth = UScreen.Width;
			m_screenHeight = UScreen.Height;
			if (m_postOutlineActive)
			{
				RenderTextureDescriptor desc = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, RenderTextureFormat.ARGB32, 0);
				RenderTextureDescriptor desc2 = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, RenderTextureFormat.RG16, 0);
				desc.msaaSamples = m_antiAliasing;
				desc2.msaaSamples = m_antiAliasing;
				m_postOutlineData1RT = RenderTexture.GetTemporary(desc);
				m_postOutlineData1RT.name = "Custom - PostOutlineData1 Buffer";
				m_postOutlineData2RT = RenderTexture.GetTemporary(desc2);
				m_postOutlineData2RT.name = "Custom - PostOutlineData2 Buffer";
			}
			if (m_brightenEffectActive)
			{
				int num = ((m_brightenQualityMode != BrightenQualityMode.High) ? 1 : 0);
				float num2 = ((m_brightenQualityMode == BrightenQualityMode.High) ? 1f : 0.5f);
				int width = Mathf.Max(1, m_screenWidth >> num);
				int height = Mathf.Max(1, m_screenHeight >> num);
				m_widthReciprocal = 1f / (float)m_screenWidth * num2;
				m_heightReciprocal = 1f / (float)m_screenHeight * num2;
				RenderTextureFormat colorFormat = RenderTextureFormat.RGB111110Float;
				RenderTextureDescriptor desc3 = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, colorFormat, 0);
				desc3.msaaSamples = m_antiAliasing;
				m_brightenEffectRT = RenderTexture.GetTemporary(desc3);
				m_brightenEffectRT.name = "Custom - BrightenEffect RT";
				RenderTextureDescriptor desc4 = new RenderTextureDescriptor(width, height, colorFormat, 0);
				desc4.msaaSamples = m_antiAliasing;
				m_prefilterAndBluredRT = RenderTexture.GetTemporary(desc4);
				m_prefilterAndBluredRT.name = "Custom - PrefilterAndBlured RT";
				m_bluredHorizonRT = RenderTexture.GetTemporary(desc4);
				m_bluredHorizonRT.name = "Custom - bluredHorizon RT";
				Mathf.Max(1, m_screenWidth >> 1);
				Mathf.Max(1, m_screenHeight >> 1);
				RenderTextureDescriptor desc5 = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, RenderTextureFormat.RHalf, 0);
				desc5.msaaSamples = m_antiAliasing;
				m_characterMaskPrefilterRT = RenderTexture.GetTemporary(desc5);
				m_characterMaskPrefilterRT.name = "Custom - CharacterMaskPrefilter RT";
			}
		}
	}

	private void ReleaseRTs()
	{
		m_characterPostOutlineRTI = null;
		if (m_placeholderRT != null)
		{
			RenderTexture.ReleaseTemporary(m_placeholderRT);
			m_placeholderRT = null;
		}
		if (m_postOutlineData1RT != null)
		{
			RenderTexture.ReleaseTemporary(m_postOutlineData1RT);
			m_postOutlineData1RT = null;
		}
		if (m_postOutlineData2RT != null)
		{
			RenderTexture.ReleaseTemporary(m_postOutlineData2RT);
			m_postOutlineData2RT = null;
		}
		if (m_brightenEffectRT != null)
		{
			RenderTexture.ReleaseTemporary(m_brightenEffectRT);
			m_brightenEffectRT = null;
		}
		if (m_characterMaskPrefilterRT != null)
		{
			RenderTexture.ReleaseTemporary(m_characterMaskPrefilterRT);
			m_characterMaskPrefilterRT = null;
		}
		if (m_prefilterAndBluredRT != null)
		{
			RenderTexture.ReleaseTemporary(m_prefilterAndBluredRT);
			m_prefilterAndBluredRT = null;
		}
		if (m_bluredHorizonRT != null)
		{
			RenderTexture.ReleaseTemporary(m_bluredHorizonRT);
			m_bluredHorizonRT = null;
		}
	}

	public void InitParams()
	{
		if (!(m_camera == null) && !(m_postOutlineMtl == null))
		{
			DisposeParams();
			m_chacterOutlineActive = m_needCharacterOutline && m_chacterOutlineEnable;
			m_postOutlineActive = m_needPostOutline && m_postOutlineEnable;
			m_brightenEffectActive = m_needBrightenEfect & m_brightenEffectEnable;
			UpdatePostOutlineFeature();
			UpdateRTs(p1: true);
			if (m_enableDebugMode && !m_postOutlineMtl.IsKeywordEnabled(Keywords.m_debug))
			{
				m_postOutlineMtl.EnableKeyword(Keywords.m_debug);
			}
			else if (!m_enableDebugMode && m_postOutlineMtl.IsKeywordEnabled(Keywords.m_debug))
			{
				m_postOutlineMtl.DisableKeyword(Keywords.m_debug);
			}
		}
	}

	public void DisposeParams()
	{
		ReleaseRTs();
	}

	public void ClearRenderTarget(CommandBuffer p1)
	{
		if (m_postOutlineActive)
		{
			if (m_characterPostOutlineRTI == null)
			{
				m_characterPostOutlineRTI = new RenderTargetIdentifier[3] { m_cameraColorBuffer, m_postOutlineData1RT, m_postOutlineData2RT };
			}
			p1.SetRenderTarget(m_characterPostOutlineRTI, m_cameraDepthBuffer);
		}
	}

	public void DrawOpaqueCharacter(CommandBuffer p1)
	{
		if (m_cachedCharacterOpaqueParams == null || m_cachedCharacterOpaqueParams.Count == 0 || m_cachedCharacterOpaqueOutlineParams == null || m_cachedCharacterOpaqueOutlineParams.Count == 0 || m_cameraColorBuffer == null || m_cameraDepthBuffer == null)
		{
			return;
		}
		for (int i = 0; i < m_cachedCharacterOpaqueParams.Count; i++)
		{
			OpaqueSubMeshRenderInfo opaqueSubMeshRenderInfo = m_cachedCharacterOpaqueParams.get_Item(i);
			opaqueSubMeshRenderInfo.m_distanceToCamera = Vector3.Distance(opaqueSubMeshRenderInfo.m_renderer.transform.position, Camera.main.transform.position);
			m_cachedCharacterOpaqueParams.set_Item(i, opaqueSubMeshRenderInfo);
		}
		for (int j = 0; j < m_cachedCharacterOpaqueOutlineParams.Count; j++)
		{
			OpaqueSubMeshRenderInfo opaqueSubMeshRenderInfo2 = m_cachedCharacterOpaqueOutlineParams.get_Item(j);
			opaqueSubMeshRenderInfo2.m_distanceToCamera = Vector3.Distance(opaqueSubMeshRenderInfo2.m_renderer.transform.position, Camera.main.transform.position);
			m_cachedCharacterOpaqueOutlineParams.set_Item(j, opaqueSubMeshRenderInfo2);
		}
		m_cachedCharacterOpaqueParams.Sort();
		m_cachedCharacterOpaqueOutlineParams.Sort();
		if (m_postOutlineActive)
		{
			p1.SetRenderTarget(m_characterPostOutlineRTI, m_cameraDepthBuffer);
		}
		else
		{
			p1.SetRenderTarget(m_cameraColorBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, m_cameraDepthBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
		}
		foreach (OpaqueSubMeshRenderInfo cachedCharacterOpaqueParam in m_cachedCharacterOpaqueParams)
		{
			if (!cachedCharacterOpaqueParam.m_renderer.isVisible)
			{
				continue;
			}
			foreach (int passIndex in cachedCharacterOpaqueParam.m_passIndices)
			{
				p1.DrawRenderer(cachedCharacterOpaqueParam.m_renderer, cachedCharacterOpaqueParam.m_mtl, cachedCharacterOpaqueParam.m_subMeshIndex, passIndex);
			}
		}
		if (m_postOutlineActive)
		{
			p1.SetRenderTarget(m_cameraColorBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, m_cameraDepthBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
		}
		if (!m_chacterOutlineActive)
		{
			return;
		}
		foreach (OpaqueSubMeshRenderInfo cachedCharacterOpaqueOutlineParam in m_cachedCharacterOpaqueOutlineParams)
		{
			if (!cachedCharacterOpaqueOutlineParam.m_renderer.isVisible)
			{
				continue;
			}
			foreach (int passIndex2 in cachedCharacterOpaqueOutlineParam.m_passIndices)
			{
				p1.DrawRenderer(cachedCharacterOpaqueOutlineParam.m_renderer, cachedCharacterOpaqueOutlineParam.m_mtl, cachedCharacterOpaqueOutlineParam.m_subMeshIndex, passIndex2);
			}
		}
	}

	public void DrawPostprocessOutline(CommandBuffer p1)
	{
		if (m_cachedCharacterOpaqueParams != null && m_cachedCharacterOpaqueParams.Count != 0 && m_postOutlineActive && !(m_camera == null))
		{
			p1.SetGlobalTexture(m_postOutlineData1RTHash, m_postOutlineData1RT);
			p1.SetGlobalTexture(m_postOutlineData2RTHash, m_postOutlineData2RT);
			float outlineThickness = m_outlineThickness;
			float threshold = m_threshold;
			float y = Mathf.Tan(m_camera.fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float maxDistance = m_maxDistance;
			Vector3 forward = m_camera.transform.forward;
			float z = 1f / (float)m_camera.scaledPixelWidth;
			float w = 1f / (float)m_camera.scaledPixelHeight;
			m_postOutlineMtl.SetVector(ConstantBuffer.m_params, new Vector4(outlineThickness, y, z, w));
			m_postOutlineMtl.SetVector(ConstantBuffer.m_params1, new Vector4(forward.x, forward.y, forward.z, threshold));
			m_postOutlineMtl.SetVector(ConstantBuffer.m_params2, new Vector4(maxDistance, 0f, 0f, 0f));
			Matrix4x4 inverse = (GL.GetGPUProjectionMatrix(m_camera.projectionMatrix, renderIntoTexture: true) * m_camera.worldToCameraMatrix).inverse;
			m_postOutlineMtl.SetMatrix(ConstantBuffer.m_invCameraVPParams, inverse);
			p1.SetRenderTarget(m_cameraColorBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, m_cameraDepthBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
			p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_postOutlineMtl, 0, 0, null);
		}
	}

	public void DrawBrightenEffect(CommandBuffer p1)
	{
		if (m_brightenEffectActive)
		{
			p1.SetRenderTarget(m_characterMaskPrefilterRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, m_cameraDepthBuffer, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
			p1.ClearRenderTarget(clearDepth: false, clearColor: true, Color.black);
			p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 0, null);
			p1.SetGlobalTexture(ConstantBuffer.s_sourceTex, m_cameraColorBuffer);
			p1.SetRenderTarget(m_brightenEffectRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 4, null);
			if (m_brightenQualityMode != BrightenQualityMode.High)
			{
				p1.SetRenderTarget(m_prefilterAndBluredRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
				p1.SetGlobalTexture(ConstantBuffer.s_sourceTex, m_cameraColorBuffer);
				p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 1, null);
			}
			float num = m_blurSize * 20f;
			float y = num * m_widthReciprocal;
			float z = num * m_heightReciprocal;
			p1.SetRenderTarget(m_bluredHorizonRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			p1.SetGlobalVector(ConstantBuffer.s_blurParam1, new Vector4(0f, y, 0f, 5f));
			if (m_brightenQualityMode != BrightenQualityMode.High)
			{
				p1.SetGlobalTexture(ConstantBuffer.s_sourceTex, m_prefilterAndBluredRT);
				p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 3, null);
			}
			else
			{
				p1.SetGlobalTexture(ConstantBuffer.s_sourceTex, m_brightenEffectRT);
				p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 3, null);
			}
			p1.SetRenderTarget(m_prefilterAndBluredRT, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			p1.SetGlobalVector(ConstantBuffer.s_blurParam1, new Vector4(0f, 0f, z, 5f));
			p1.SetGlobalTexture(ConstantBuffer.s_sourceTex, m_bluredHorizonRT);
			p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 3, null);
			p1.SetGlobalTexture(ConstantBuffer.s_characterMaskTex, m_characterMaskPrefilterRT);
			p1.SetRenderTarget(m_cameraColorBuffer, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
			p1.SetGlobalTexture(ConstantBuffer.s_originalTex, m_brightenEffectRT);
			p1.SetGlobalTexture(ConstantBuffer.s_bluredTex, m_prefilterAndBluredRT);
			p1.DrawMesh(FullscreenTriangle, Matrix4x4.identity, m_brightenEffectMtl, 0, 2, null);
		}
	}

	public void SetMainCameraColorAndDepthBuffer(RenderTexture p1, RenderTexture p2)
	{
		m_cameraColorBuffer = p1;
		m_cameraDepthBuffer = p2;
	}

	private void UpdatePostOutlineFeature()
	{
		if (m_postOutlineActive && !Shader.IsKeywordEnabled(m_postOutlineFeature))
		{
			Shader.EnableKeyword(m_postOutlineFeature);
		}
		if (!m_postOutlineActive && Shader.IsKeywordEnabled(m_postOutlineFeature))
		{
			Shader.DisableKeyword(m_postOutlineFeature);
		}
	}

	private void CacheCharacterDrawParams()
	{
		if (m_cachedCharacterOpaqueParams == null)
		{
			m_cachedCharacterOpaqueParams = new List<OpaqueSubMeshRenderInfo>();
		}
		if (m_cachedCharacterOpaqueOutlineParams == null)
		{
			m_cachedCharacterOpaqueOutlineParams = new List<OpaqueSubMeshRenderInfo>();
		}
		if (m_cachedCharacterTransparentShaders == null)
		{
			m_cachedCharacterTransparentShaders = new List<Shader>();
		}
		m_cachedCharacterOpaqueParams.Clear();
		m_cachedCharacterOpaqueOutlineParams.Clear();
		m_cachedCharacterTransparentShaders.Clear();
		int num = 0;
		foreach (Renderer characterInfo in m_characterInfos)
		{
			if (characterInfo == null)
			{
				continue;
			}
			for (int i = 0; i < characterInfo.sharedMaterials.Length; i++)
			{
				Material material = characterInfo.sharedMaterials[i];
				if (material == null)
				{
					continue;
				}
				if (material.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT"))
				{
					Shader shader = material.shader;
					if (m_characterShaderNameHasSubShader.Contains(shader.name) && !m_cachedCharacterTransparentShaders.Contains(shader))
					{
						m_cachedCharacterTransparentShaders.Add(shader);
					}
					continue;
				}
				List<int> list = new List<int>();
				string[] opaqueForwardShaderPassName = m_opaqueForwardShaderPassName;
				int num2;
				foreach (string passName in opaqueForwardShaderPassName)
				{
					num2 = material.FindPass(passName);
					if (num2 != -1)
					{
						list.Add(num2);
					}
				}
				if (list.Count != 0)
				{
					m_cachedCharacterOpaqueParams.Add(new OpaqueSubMeshRenderInfo(characterInfo, Vector3.Distance(characterInfo.transform.position, Camera.main.transform.position), num, i, material, list));
				}
				num2 = material.FindPass(m_opaqueOutlineShaderPassName);
				if (num2 != -1)
				{
					m_cachedCharacterOpaqueOutlineParams.Add(new OpaqueSubMeshRenderInfo(characterInfo, Vector3.Distance(characterInfo.transform.position, Camera.main.transform.position), num, i, material, new List<int> { num2 }));
				}
			}
			num++;
		}
		ChangeShaderLOD(m_chacterOutlineActive);
	}

	private void ChangeShaderLOD(bool p1)
	{
		if (m_cachedCharacterTransparentShaders == null)
		{
			return;
		}
		foreach (Shader cachedCharacterTransparentShader in m_cachedCharacterTransparentShaders)
		{
			cachedCharacterTransparentShader.maximumLOD = (p1 ? 300 : 200);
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

	public void Init(Camera p1)
	{
		m_camera = p1;
		InitMaterial();
		InitParams();
	}

	public void SetCharacterInfos(List<Renderer> p1)
	{
		m_characterInfos.Clear();
		if (p1 != null && p1.Count != 0)
		{
			m_characterInfos.AddRange(p1);
			CacheCharacterDrawParams();
		}
	}
}
