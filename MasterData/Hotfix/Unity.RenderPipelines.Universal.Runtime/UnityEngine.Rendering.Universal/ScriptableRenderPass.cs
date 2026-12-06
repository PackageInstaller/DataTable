using System.Collections.Generic;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public abstract class ScriptableRenderPass
{
	protected MultiRenderSubPassBits mrspBits;

	protected const int depthIndex = 0;

	protected const int color0Index = 1;

	protected const int color1Index = 2;

	protected const int color2Index = 3;

	protected const int color3Index = 4;

	private string m_ProfilerName;

	protected RenderTargetIdentifier[] m_ColorAttachments = new RenderTargetIdentifier[1] { BuiltinRenderTextureType.CameraTarget };

	protected RenderTargetIdentifier m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;

	protected bool m_SupportMotionVector;

	protected bool m_SupportTAA;

	public static int MainlightShadowRenderLayer = 21;

	public static int AdditionallightShadowRenderLayer = 22;

	private ClearFlag m_ClearFlag;

	private Color m_ClearColor = Color.black;

	public RenderPassEvent renderPassEvent { get; set; }

	public RenderTargetIdentifier[] colorAttachments => m_ColorAttachments;

	public RenderTargetIdentifier colorAttachment => m_ColorAttachments[0];

	public RenderTargetIdentifier depthAttachment => m_DepthAttachment;

	public ClearFlag clearFlag
	{
		get
		{
			return m_ClearFlag;
		}
		set
		{
			m_ClearFlag = value;
		}
	}

	public Color clearColor => m_ClearColor;

	public ScriptableRenderer renderer { get; set; }

	public bool isClearColor { get; set; }

	public bool isClearDepth { get; set; }

	public RenderBufferStoreAction colorStoreAction { get; set; }

	public RenderBufferStoreAction depthStoreAction { get; set; }

	public MultiRenderSubPassBits MRSPBits
	{
		get
		{
			return mrspBits;
		}
		set
		{
			mrspBits = value;
		}
	}

	public string ProfilerName => m_ProfilerName ?? (m_ProfilerName = GetType().Name);

	internal int eyeIndex { get; set; }

	internal bool overrideCameraTarget { get; set; }

	internal bool isBlitRenderPass { get; set; }

	public bool SupportMotionVector
	{
		get
		{
			return m_SupportMotionVector;
		}
		set
		{
			m_SupportMotionVector = value;
		}
	}

	public bool SupportTAA
	{
		get
		{
			return m_SupportTAA;
		}
		set
		{
			m_SupportTAA = value;
		}
	}

	public ScriptableRenderPass()
	{
		renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
		m_ColorAttachments = new RenderTargetIdentifier[8]
		{
			BuiltinRenderTextureType.CameraTarget,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
		m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
		depthStoreAction = RenderBufferStoreAction.Store;
		colorStoreAction = RenderBufferStoreAction.Store;
		m_ClearFlag = ClearFlag.None;
		m_ClearColor = Color.black;
		overrideCameraTarget = false;
		isBlitRenderPass = false;
		isClearColor = true;
		isClearDepth = true;
		eyeIndex = 0;
		mrspBits = MultiRenderSubPassBits.None;
		m_SupportMotionVector = false;
		m_SupportTAA = false;
	}

	public void ConfigureTarget(RenderTargetIdentifier colorAttachment, RenderTargetIdentifier depthAttachment)
	{
		m_DepthAttachment = depthAttachment;
		ConfigureTarget(colorAttachment);
	}

	public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments, RenderTargetIdentifier depthAttachment)
	{
		overrideCameraTarget = true;
		uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(colorAttachments);
		if (validColorBufferCount > SystemInfo.supportedRenderTargetCount)
		{
			Debug.LogError("Trying to set " + validColorBufferCount + " renderTargets, which is more than the maximum supported:" + SystemInfo.supportedRenderTargetCount);
		}
		for (uint num = 0u; num < validColorBufferCount; num++)
		{
			m_ColorAttachments[num] = colorAttachments[num];
		}
		for (uint num2 = validColorBufferCount; num2 < m_ColorAttachments.Length; num2++)
		{
			m_ColorAttachments[num2] = 0;
		}
		m_DepthAttachment = depthAttachment;
	}

	public void ConfigureTarget(RenderTargetIdentifier colorAttachment)
	{
		overrideCameraTarget = true;
		m_ColorAttachments[0] = colorAttachment;
		for (int i = 1; i < m_ColorAttachments.Length; i++)
		{
			m_ColorAttachments[i] = 0;
		}
	}

	public void ConfigureTarget(RenderTargetIdentifier[] colorAttachments)
	{
		ConfigureTarget(colorAttachments, BuiltinRenderTextureType.CameraTarget);
	}

	public void ConfigureClear(ClearFlag clearFlag, Color clearColor)
	{
		m_ClearFlag = clearFlag;
		m_ClearColor = clearColor;
	}

	public virtual void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
	}

	public virtual void FrameCleanup(CommandBuffer cmd)
	{
	}

	internal virtual void OnFinishCameraStackRendering(CommandBuffer cmd)
	{
	}

	public abstract void Execute(ScriptableRenderContext context, ref RenderingData renderingData);

	public void Blit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material = null, int passIndex = 0)
	{
		ScriptableRenderer.SetRenderTarget(cmd, destination, BuiltinRenderTextureType.CameraTarget, clearFlag, clearColor, this);
		cmd.Blit(source, destination, material, passIndex);
	}

	public DrawingSettings CreateDrawingSettings(ShaderTagId shaderTagId, ref RenderingData renderingData, SortingCriteria sortingCriteria)
	{
		Camera camera = renderingData.cameraData.camera;
		SortingSettings sortingSettings = new SortingSettings(camera);
		sortingSettings.criteria = sortingCriteria;
		SortingSettings sortingSettings2 = sortingSettings;
		DrawingSettings result = new DrawingSettings(shaderTagId, sortingSettings2);
		result.perObjectData = renderingData.perObjectData;
		result.mainLightIndex = renderingData.lightData.mainLightIndex;
		result.enableDynamicBatching = renderingData.supportsDynamicBatching;
		result.enableInstancing = camera.cameraType != CameraType.Preview;
		return result;
	}

	public DrawingSettings CreateDrawingSettings(List<ShaderTagId> shaderTagIdList, ref RenderingData renderingData, SortingCriteria sortingCriteria)
	{
		if (shaderTagIdList == null || shaderTagIdList.Count == 0)
		{
			Debug.LogWarning("ShaderTagId list is invalid. DrawingSettings is created with default pipeline ShaderTagId");
			return CreateDrawingSettings(new ShaderTagId("UniversalPipeline"), ref renderingData, sortingCriteria);
		}
		DrawingSettings result = CreateDrawingSettings(shaderTagIdList.get_Item(0), ref renderingData, sortingCriteria);
		for (int i = 1; i < shaderTagIdList.Count; i++)
		{
			result.SetShaderPassName(i, shaderTagIdList.get_Item(i));
		}
		return result;
	}

	public static bool operator <(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
	{
		return lhs.renderPassEvent < rhs.renderPassEvent;
	}

	public static bool operator >(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
	{
		return lhs.renderPassEvent > rhs.renderPassEvent;
	}

	internal void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorAttachment, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthAttachment, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlags, Color clearColor, TextureDimension dimension)
	{
		if (dimension == TextureDimension.Tex2DArray)
		{
			CoreUtils.SetRenderTarget(cmd, colorAttachment, depthAttachment, clearFlags, clearColor);
		}
		else
		{
			CoreUtils.SetRenderTarget(cmd, colorAttachment, colorLoadAction, colorStoreAction, depthAttachment, depthLoadAction, depthStoreAction, clearFlags, clearColor);
		}
	}
}
