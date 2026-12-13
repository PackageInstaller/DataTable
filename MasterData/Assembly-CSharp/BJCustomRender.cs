using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class BJCustomRender : MonoBehaviour
{
	private Camera m_mainCamera;

	private bool m_needFogOfWar;

	private bool m_needNewCharacterDraw;

	private const string m_shaderPathBlitDepth = "Assets/GameProject/RuntimeAssets/Shader_ABS/FogOfWarShaders/BlitDepth.shader";

	private Shader m_blitDepthShader;

	private Material m_blitDepthMat;

	private const CameraEvent ClearRenderTargetEventId = CameraEvent.BeforeForwardOpaque;

	private const CameraEvent AfterForwardOpaqueId = CameraEvent.AfterForwardOpaque;

	private const CameraEvent AfterForwardAlphaId = CameraEvent.AfterForwardAlpha;

	private const CameraEvent AfterPostProcessId = CameraEvent.AfterImageEffects;

	private CommandBuffer m_clearRenderTargetCmd;

	private CommandBuffer m_customAfterForwardOpaqueCmd;

	private CommandBuffer m_customAfterForwardAlphaCmd;

	private CommandBuffer m_blitToBackBufferCmd;

	private static readonly int m_cameraDepthTextureHash = Shader.PropertyToID("_CameraDepthTexture");

	private static readonly int m_afterTransparentColTexHash = Shader.PropertyToID("_AfterTransparentColTex");

	private RenderTexture m_cameraColorBuffer;

	private RenderTexture m_cameraDepthBuffer;

	private RenderTexture m_depthTextureOpaque;

	private int m_antiAliasing = 1;

	private int m_screenWidth;

	private int m_screenHeight;

	private bool m_cameraTargetBuffersChanged;

	private NewCharacterPass m_newCharacterPassCom;

	private bool m_isInit;

	private static Color m_blackColor = new Color(0f, 0f, 0f, 0f);

	private bool m_needEhf;

	public bool NeedFogOfWar
	{
		get
		{
			return m_needFogOfWar;
		}
		set
		{
			m_needFogOfWar = value;
		}
	}

	public bool NeedNewCharacterDraw
	{
		get
		{
			return m_needNewCharacterDraw;
		}
		set
		{
			m_needNewCharacterDraw = value;
		}
	}

	public void Init(Camera _1)
	{
		if (m_mainCamera == null)
		{
			m_mainCamera = _1;
		}
		if (m_mainCamera == null)
		{
			return;
		}
		if (m_isInit)
		{
			UnInit();
		}
		if (m_mainCamera != null)
		{
			PostProcessLayer component = m_mainCamera.GetComponent<PostProcessLayer>();
			if (component != null)
			{
				component.IsUsingBJCustomRender = true;
				m_needEhf = component.ehf != null && component.ehf.NeedEHF;
			}
			m_newCharacterPassCom = m_mainCamera.GetComponent<NewCharacterPass>();
		}
		InitShadersAndMaterials();
		UpdateRTCmds();
		m_isInit = true;
	}

	public void UnInit()
	{
		m_isInit = false;
		if (m_mainCamera == null)
		{
			return;
		}
		ReleaseRTs();
		if (m_clearRenderTargetCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_clearRenderTargetCmd);
		}
		if (m_customAfterForwardAlphaCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, m_customAfterForwardAlphaCmd);
		}
		if (m_customAfterForwardOpaqueCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, m_customAfterForwardOpaqueCmd);
		}
		if (m_blitToBackBufferCmd != null)
		{
			m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, m_blitToBackBufferCmd);
		}
		if (m_mainCamera != null)
		{
			PostProcessLayer component = m_mainCamera.GetComponent<PostProcessLayer>();
			if (component != null)
			{
				component.IsUsingBJCustomRender = false;
				m_needEhf = false;
			}
			if (m_newCharacterPassCom != null)
			{
				m_newCharacterPassCom.SetMainCameraColorAndDepthBuffer(null, null);
			}
			m_newCharacterPassCom = null;
		}
		ReleaseCmds();
	}

	private void Update()
	{
		if (m_isInit)
		{
			UpdateRTCmds();
		}
	}

	private void InitShadersAndMaterials()
	{
		if (m_blitDepthShader == null)
		{
			m_blitDepthShader = GetObject("Assets/GameProject/RuntimeAssets/Shader_ABS/FogOfWarShaders/BlitDepth.shader") as Shader;
		}
		if (m_blitDepthShader == null)
		{
			Debug.LogError("Custom Blit Depth == null");
		}
		m_blitDepthMat = new Material(m_blitDepthShader);
	}

	private void UpdateRTCmds()
	{
		int width = UScreen.Width;
		int height = UScreen.Height;
		if (m_screenHeight != height || m_screenWidth != width || m_cameraColorBuffer == null)
		{
			CreateRTs();
		}
		CreateCmds();
		UpdateCmds();
	}

	private void CreateRTs()
	{
		if (!(m_mainCamera == null))
		{
			m_screenWidth = UScreen.Width;
			m_screenHeight = UScreen.Height;
			m_cameraTargetBuffersChanged = true;
			RenderTextureDescriptor desc = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, RenderTextureFormat.RGB111110Float, 0);
			RenderTextureDescriptor desc2 = new RenderTextureDescriptor(m_screenWidth, m_screenHeight, RenderTextureFormat.Depth, 24);
			desc.msaaSamples = m_antiAliasing;
			desc2.msaaSamples = m_antiAliasing;
			ReleaseRTs();
			m_depthTextureOpaque = RenderTexture.GetTemporary(desc2);
			m_depthTextureOpaque.name = "Custom - Opaque Depth Buffer";
			m_cameraColorBuffer = RenderTexture.GetTemporary(desc);
			m_cameraDepthBuffer = RenderTexture.GetTemporary(desc2);
			m_cameraColorBuffer.name = "Custom - Camera Color Buffer";
			m_cameraDepthBuffer.name = "Custom - Camera Depth Buffer";
			m_mainCamera.SetTargetBuffers(m_cameraColorBuffer.colorBuffer, m_cameraDepthBuffer.depthBuffer);
			if (m_newCharacterPassCom != null)
			{
				m_newCharacterPassCom.SetMainCameraColorAndDepthBuffer(m_cameraColorBuffer, m_cameraDepthBuffer);
			}
		}
	}

	private void CreateCmds()
	{
		if (m_mainCamera == null)
		{
			return;
		}
		if (m_cameraTargetBuffersChanged)
		{
			ReleaseCmds();
			m_cameraTargetBuffersChanged = false;
		}
		if (m_clearRenderTargetCmd == null)
		{
			m_clearRenderTargetCmd = new CommandBuffer
			{
				name = "Custom Command - ClearRenderTarget"
			};
			m_clearRenderTargetCmd.ClearRenderTarget(clearDepth: true, clearColor: true, m_blackColor, 1f);
			m_mainCamera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, m_clearRenderTargetCmd);
		}
		if (m_customAfterForwardAlphaCmd == null)
		{
			m_customAfterForwardAlphaCmd = new CommandBuffer
			{
				name = "Custom Command - Draw Brighten Character, Set Global Color Texture"
			};
			m_customAfterForwardAlphaCmd.SetGlobalTexture(m_afterTransparentColTexHash, m_cameraColorBuffer);
			m_mainCamera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, m_customAfterForwardAlphaCmd);
			Shader.SetGlobalTexture(m_afterTransparentColTexHash, m_cameraColorBuffer);
		}
		if (m_blitToBackBufferCmd == null)
		{
			m_blitToBackBufferCmd = new CommandBuffer
			{
				name = "Custom Command - Blit to Back Buffer"
			};
			if (!FsrRender.Instance.Render(m_blitToBackBufferCmd, m_cameraColorBuffer))
			{
				m_blitToBackBufferCmd.Blit(m_cameraColorBuffer, BuiltinRenderTextureType.CameraTarget);
			}
			m_mainCamera.AddCommandBuffer(CameraEvent.AfterImageEffects, m_blitToBackBufferCmd);
		}
		if (m_customAfterForwardOpaqueCmd == null)
		{
			m_customAfterForwardOpaqueCmd = new CommandBuffer
			{
				name = "Custom Command - Blit Depth, Set Global Depth Texture And Draw Character"
			};
			if (NeedFogOfWar || (m_newCharacterPassCom != null && m_newCharacterPassCom.enabled && m_newCharacterPassCom.EnablePostOutline) || (m_needEhf && Singleton<QualityManager>.Instance.EHFEnable))
			{
				m_customAfterForwardOpaqueCmd.Blit(m_cameraDepthBuffer, m_depthTextureOpaque, m_blitDepthMat);
				m_customAfterForwardOpaqueCmd.SetGlobalTexture(m_cameraDepthTextureHash, m_depthTextureOpaque);
			}
			m_mainCamera.AddCommandBuffer(CameraEvent.AfterForwardOpaque, m_customAfterForwardOpaqueCmd);
		}
	}

	private void UpdateCmds()
	{
		if (m_newCharacterPassCom != null)
		{
			m_newCharacterPassCom.UpdateRTs();
			if (m_clearRenderTargetCmd != null)
			{
				m_clearRenderTargetCmd.Clear();
				if (m_newCharacterPassCom.enabled)
				{
					m_newCharacterPassCom.ClearRenderTarget(m_clearRenderTargetCmd);
				}
				m_clearRenderTargetCmd.ClearRenderTarget(clearDepth: true, clearColor: true, m_blackColor, 1f);
			}
			if (m_customAfterForwardOpaqueCmd != null)
			{
				m_customAfterForwardOpaqueCmd.Clear();
				if (m_newCharacterPassCom.enabled)
				{
					m_newCharacterPassCom.DrawOpaqueCharacter(m_customAfterForwardOpaqueCmd);
				}
				if (NeedFogOfWar || (m_newCharacterPassCom.enabled && m_newCharacterPassCom.EnablePostOutline) || (m_needEhf && Singleton<QualityManager>.Instance.EHFEnable))
				{
					m_customAfterForwardOpaqueCmd.Blit(m_cameraDepthBuffer, m_depthTextureOpaque, m_blitDepthMat);
					m_customAfterForwardOpaqueCmd.SetGlobalTexture(m_cameraDepthTextureHash, m_depthTextureOpaque);
				}
				if (m_newCharacterPassCom.enabled)
				{
					m_newCharacterPassCom.DrawPostprocessOutline(m_customAfterForwardOpaqueCmd);
				}
			}
		}
		else if (m_customAfterForwardOpaqueCmd != null)
		{
			m_customAfterForwardOpaqueCmd.Clear();
			if (NeedFogOfWar || (m_needEhf && Singleton<QualityManager>.Instance.EHFEnable))
			{
				m_customAfterForwardOpaqueCmd.Blit(m_cameraDepthBuffer, m_depthTextureOpaque, m_blitDepthMat);
				m_customAfterForwardOpaqueCmd.SetGlobalTexture(m_cameraDepthTextureHash, m_depthTextureOpaque);
			}
		}
		if (m_newCharacterPassCom != null && m_customAfterForwardAlphaCmd != null)
		{
			m_customAfterForwardAlphaCmd.Clear();
			if (m_newCharacterPassCom.enabled)
			{
				m_newCharacterPassCom.DrawBrightenEffect(m_customAfterForwardAlphaCmd);
			}
			m_customAfterForwardAlphaCmd.SetGlobalTexture(m_afterTransparentColTexHash, m_cameraColorBuffer);
		}
		if (m_blitToBackBufferCmd != null)
		{
			m_blitToBackBufferCmd.Clear();
			if (!FsrRender.Instance.Render(m_blitToBackBufferCmd, m_cameraColorBuffer))
			{
				m_blitToBackBufferCmd.Blit(m_cameraColorBuffer, BuiltinRenderTextureType.CameraTarget);
			}
		}
	}

	private void ReleaseRTs()
	{
		if (!(m_mainCamera == null))
		{
			RenderBuffer renderBuffer = default;
			m_mainCamera.SetTargetBuffers(renderBuffer, renderBuffer);
			if (m_cameraColorBuffer != null)
			{
				RenderTexture.ReleaseTemporary(m_cameraColorBuffer);
				m_cameraColorBuffer = null;
			}
			if (m_cameraDepthBuffer != null)
			{
				RenderTexture.ReleaseTemporary(m_cameraDepthBuffer);
				m_cameraDepthBuffer = null;
			}
			if (m_depthTextureOpaque != null)
			{
				RenderTexture.ReleaseTemporary(m_depthTextureOpaque);
				m_depthTextureOpaque = null;
			}
		}
	}

	private void ReleaseCmds()
	{
		if (!(m_mainCamera == null))
		{
			if (m_clearRenderTargetCmd != null)
			{
				m_mainCamera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_clearRenderTargetCmd);
				m_clearRenderTargetCmd.Release();
				m_clearRenderTargetCmd = null;
			}
			if (m_customAfterForwardAlphaCmd != null)
			{
				m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, m_customAfterForwardAlphaCmd);
				m_customAfterForwardAlphaCmd.Release();
				m_customAfterForwardAlphaCmd = null;
			}
			if (m_customAfterForwardOpaqueCmd != null)
			{
				m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, m_customAfterForwardOpaqueCmd);
				m_customAfterForwardOpaqueCmd.Release();
				m_customAfterForwardOpaqueCmd = null;
			}
			if (m_blitToBackBufferCmd != null)
			{
				m_mainCamera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, m_blitToBackBufferCmd);
				m_blitToBackBufferCmd.Release();
				m_blitToBackBufferCmd = null;
			}
		}
	}

	private Object GetObject(string _1)
	{
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<Object>(_1);
		}
		return null;
	}
}
