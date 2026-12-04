using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/DepthOfFieldUnityVolume(Unity传统景深)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("DepthOfFieldUnityVolume(Unity传统景深)", GameRender.PropertyType.None, 1, null)]
public class DepthOfFieldUnityVolume : BaseVolume, IPostProcessComponent
{
	public DepthOfFieldModeParameter Mode = new DepthOfFieldModeParameter(DepthOfFieldMode.Off);

	[IQIGameSign("GaussianStart 开始距离", GameRender.PropertyType.Float, 1, null)]
	public MinFloatParameter GaussianStart = new MinFloatParameter(10f, 0f);

	[IQIGameSign("GaussianEnd 结束距离", GameRender.PropertyType.Float, 1, null)]
	public MinFloatParameter GaussianEnd = new MinFloatParameter(30f, 0f);

	[IQIGameSign("GaussianMaxRadius 最大半径", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter GaussianMaxRadius = new ClampedFloatParameter(1f, 0.5f, 1.5f);

	[IQIGameSign("HighQualitySampling 高质量采样", GameRender.PropertyType.Bool, 1, null)]
	public BoolParameter HighQualitySampling = new BoolParameter(value: false);

	[IQIGameSign("FocusDistance 焦点距离", GameRender.PropertyType.Float, 1, null)]
	public MinFloatParameter FocusDistance = new MinFloatParameter(10f, 0.1f);

	[IQIGameSign("Aperture 光圈", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter Aperture = new ClampedFloatParameter(5.6f, 1f, 32f);

	[IQIGameSign("FocalLength 焦距", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter FocalLength = new ClampedFloatParameter(50f, 1f, 300f);

	[IQIGameSign("BladeCount 叶片数", GameRender.PropertyType.Int, 1, null)]
	public ClampedIntParameter BladeCount = new ClampedIntParameter(5, 3, 9);

	[IQIGameSign("BladeCurvature 叶片曲率", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter BladeCurvature = new ClampedFloatParameter(1f, 0f, 1f);

	[IQIGameSign("BladeRotation 叶片旋转", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter BladeRotation = new ClampedFloatParameter(0f, -180f, 180f);

	private Material gaussianDepthOfField;

	private Material bokehDepthOfField;

	private RenderTextureDescriptor m_Descriptor;

	private GraphicsFormat m_GaussianCoCFormat;

	private GraphicsFormat m_DefaultHDRFormat;

	private readonly int _CoCParams = Shader.PropertyToID("_CoCParams");

	private readonly int _FullCoCTexture = Shader.PropertyToID("_FullCoCTexture");

	private readonly int _HalfCoCTexture = Shader.PropertyToID("_HalfCoCTexture");

	private readonly int _PongTexture = Shader.PropertyToID("_PongTexture");

	private readonly int _PingTexture = Shader.PropertyToID("_PingTexture");

	private readonly int _DownSampleScaleFactor = Shader.PropertyToID("_DownSampleScaleFactor");

	private readonly int _SourceSize = Shader.PropertyToID("_SourceSize");

	private readonly int _ColorTexture = Shader.PropertyToID("_ColorTexture");

	private readonly int _DoFSourceUVFlipY = Shader.PropertyToID("_DoFSourceUVFlipY");

	private readonly int _BokehKernel = Shader.PropertyToID("_BokehKernel");

	private readonly int _BokehConstants = Shader.PropertyToID("_BokehConstants");

	private readonly int _DofTexture = Shader.PropertyToID("_DofTexture");

	private const string UseFastSRGBLinearConversion = "_USE_FAST_SRGB_LINEAR_CONVERSION";

	private RenderTargetIdentifier[] m_MRT2;

	private bool m_UseFastSRGBLinearConversion;

	private bool m_UseDrawProcedural;

	private int m_BokehHash;

	private float m_BokehMaxRadius;

	private float m_BokehRCPAspect;

	private Vector4[] m_BokehKernel;

	private const string GaussianStartKey = "GaussianStart";

	private const string GaussianEndKey = "GaussianEnd";

	private const string GaussianMaxRadiusKey = "GaussianMaxRadius";

	private const string HighQualitySamplingKey = "HighQualitySampling";

	private const string FocusDistanceKey = "FocusDistance";

	private const string ApertureKey = "Aperture";

	private const string FocalLengthKey = "FocalLength";

	private const string BladeCountKey = "BladeCount";

	private const string BladeCurvatureKey = "BladeCurvature";

	private const string BladeRotationKey = "BladeRotation";

	public override string Name => CaptureID + GameRender.DepthOfFieldUnityVolume;

	private Material GaussianDepthOfField
	{
		get
		{
			if (gaussianDepthOfField == null)
			{
				gaussianDepthOfField = GameRender.Instance.GetMaterial(GameRender.DOFGaussian);
			}
			return gaussianDepthOfField;
		}
	}

	private Material BokehDepthOfField
	{
		get
		{
			if (bokehDepthOfField == null)
			{
				bokehDepthOfField = GameRender.Instance.GetMaterial(GameRender.DOFBoken);
			}
			return bokehDepthOfField;
		}
	}

	public override bool IsUberPost()
	{
		return false;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_MRT2 = new RenderTargetIdentifier[2];
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_UNorm, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_UNorm;
		}
		else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_SFloat, FormatUsage.Blend))
		{
			m_GaussianCoCFormat = GraphicsFormat.R16_SFloat;
		}
		else
		{
			m_GaussianCoCFormat = GraphicsFormat.R8_UNorm;
		}
		if (SystemInfo.IsFormatSupported(GraphicsFormat.B10G11R11_UFloatPack32, FormatUsage.Blend))
		{
			m_DefaultHDRFormat = GraphicsFormat.B10G11R11_UFloatPack32;
		}
		else
		{
			m_DefaultHDRFormat = ((QualitySettings.activeColorSpace == ColorSpace.Linear) ? GraphicsFormat.R8G8B8A8_SRGB : GraphicsFormat.R8G8B8A8_UNorm);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		gaussianDepthOfField = null;
		bokehDepthOfField = null;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		m_Descriptor = context.descriptor;
		m_UseFastSRGBLinearConversion = renderingData.postProcessingData.useFastSRGBLinearConversion;
		RenderTargetIdentifier source = context.inputHandle.Identifier();
		RenderTargetIdentifier destination = context.outputHandle.Identifier();
		Rect pixelRect = context.cameraData.camera.pixelRect;
		if (Mode.value == DepthOfFieldMode.Gaussian)
		{
			DoGaussianDepthOfField(context.cameraData.camera, cmd, source, destination, pixelRect);
		}
		else if (Mode.value == DepthOfFieldMode.Bokeh)
		{
			DoBokehDepthOfField(cmd, source, destination, pixelRect);
		}
		return true;
	}

	private RenderTextureDescriptor GetCompatibleDescriptor()
	{
		return GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_Descriptor.graphicsFormat);
	}

	private RenderTextureDescriptor GetCompatibleDescriptor(int width, int height, GraphicsFormat format, int depthBufferBits = 0)
	{
		RenderTextureDescriptor descriptor = m_Descriptor;
		descriptor.depthBufferBits = depthBufferBits;
		descriptor.msaaSamples = 1;
		descriptor.width = width;
		descriptor.height = height;
		descriptor.graphicsFormat = format;
		return descriptor;
	}

	private void SetSourceSize(CommandBuffer cmd, RenderTextureDescriptor desc)
	{
		float num = desc.width;
		float num2 = desc.height;
		if (desc.useDynamicScale)
		{
			num *= ScalableBufferManager.widthScaleFactor;
			num2 *= ScalableBufferManager.heightScaleFactor;
		}
		cmd.SetGlobalVector(_SourceSize, new Vector4(num, num2, 1f / num, 1f / num2));
	}

	private BuiltinRenderTextureType BlitDstDiscardContent(CommandBuffer cmd, RenderTargetIdentifier rt)
	{
		cmd.SetRenderTarget(new RenderTargetIdentifier(rt, 0, CubemapFace.Unknown, -1), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
		return BuiltinRenderTextureType.CurrentActive;
	}

	private void DoGaussianDepthOfField(Camera camera, CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect pixelRect)
	{
		int num = 2;
		Material material = GaussianDepthOfField;
		if (material == null)
		{
			Debug.LogError("找不到材质：" + GameRender.DOFGaussian);
			return;
		}
		int num2 = m_Descriptor.width / num;
		int height = m_Descriptor.height / num;
		float value = GaussianStart.value;
		float y = Mathf.Max(value, GaussianEnd.value);
		float a = GaussianMaxRadius.value * ((float)num2 / 1080f);
		a = Mathf.Min(a, 2f);
		CoreUtils.SetKeyword(material, "_HIGH_QUALITY_SAMPLING", HighQualitySampling.value);
		material.SetVector(_CoCParams, new Vector3(value, y, a));
		cmd.GetTemporaryRT(_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(_HalfCoCTexture, GetCompatibleDescriptor(num2, height, m_GaussianCoCFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(_PingTexture, GetCompatibleDescriptor(num2, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(_PongTexture, GetCompatibleDescriptor(num2, height, m_DefaultHDRFormat), FilterMode.Bilinear);
		SetSourceSize(cmd, m_Descriptor);
		cmd.SetGlobalVector(_DownSampleScaleFactor, new Vector4(1f / (float)num, 1f / (float)num, num, num));
		cmd.Blit(source, _FullCoCTexture, material, 0);
		m_MRT2[0] = _HalfCoCTexture;
		m_MRT2[1] = _PingTexture;
		bool flag = renderingData.cameraData.IsCameraProjectionMatrixFlipped();
		cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		cmd.SetViewport(pixelRect);
		cmd.SetGlobalTexture(_ColorTexture, source);
		cmd.SetGlobalTexture(_FullCoCTexture, _FullCoCTexture);
		cmd.SetGlobalFloat(_DoFSourceUVFlipY, flag ? 1f : 0f);
		cmd.SetRenderTarget(m_MRT2, _HalfCoCTexture, 0, CubemapFace.Unknown, -1);
		cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, material, 0, 1);
		cmd.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
		cmd.SetGlobalTexture(_HalfCoCTexture, _HalfCoCTexture);
		cmd.Blit(_PingTexture, _PongTexture, material, 2);
		cmd.Blit(_PongTexture, BlitDstDiscardContent(cmd, _PingTexture), material, 3);
		cmd.SetGlobalTexture(_ColorTexture, _PingTexture);
		cmd.SetGlobalTexture(_FullCoCTexture, _FullCoCTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), material, 4);
		cmd.ReleaseTemporaryRT(_FullCoCTexture);
		cmd.ReleaseTemporaryRT(_HalfCoCTexture);
		cmd.ReleaseTemporaryRT(_PingTexture);
		cmd.ReleaseTemporaryRT(_PongTexture);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private float GetMaxBokehRadiusInPixels(float viewportHeight)
	{
		return Mathf.Min(0.05f, 14f / viewportHeight);
	}

	private void DoBokehDepthOfField(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Rect pixelRect)
	{
		int num = 2;
		Material material = BokehDepthOfField;
		int num2 = m_Descriptor.width / num;
		int num3 = m_Descriptor.height / num;
		float num4 = FocalLength.value / 1000f;
		float num5 = FocalLength.value / Aperture.value;
		float value = FocusDistance.value;
		float y = num5 * num4 / (value - num4);
		float maxBokehRadiusInPixels = GetMaxBokehRadiusInPixels(m_Descriptor.height);
		float num6 = 1f / ((float)num2 / (float)num3);
		CoreUtils.SetKeyword(material, "_USE_FAST_SRGB_LINEAR_CONVERSION", m_UseFastSRGBLinearConversion);
		cmd.SetGlobalVector(_CoCParams, new Vector4(value, y, maxBokehRadiusInPixels, num6));
		int hashCode = GetHashCode();
		if (hashCode != m_BokehHash || maxBokehRadiusInPixels != m_BokehMaxRadius || num6 != m_BokehRCPAspect)
		{
			m_BokehHash = hashCode;
			m_BokehMaxRadius = maxBokehRadiusInPixels;
			m_BokehRCPAspect = num6;
			PrepareBokehKernel(maxBokehRadiusInPixels, num6);
		}
		cmd.SetGlobalVectorArray(_BokehKernel, m_BokehKernel);
		cmd.GetTemporaryRT(_FullCoCTexture, GetCompatibleDescriptor(m_Descriptor.width, m_Descriptor.height, GraphicsFormat.R8_UNorm), FilterMode.Bilinear);
		cmd.GetTemporaryRT(_PingTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		cmd.GetTemporaryRT(_PongTexture, GetCompatibleDescriptor(num2, num3, GraphicsFormat.R16G16B16A16_SFloat), FilterMode.Bilinear);
		SetSourceSize(cmd, m_Descriptor);
		cmd.SetGlobalVector(_DownSampleScaleFactor, new Vector4(1f / (float)num, 1f / (float)num, num, num));
		float num7 = 1f / (float)m_Descriptor.height * (float)num;
		cmd.SetGlobalVector(_BokehConstants, new Vector4(num7, num7 * 2f));
		cmd.Blit(source, _FullCoCTexture, material, 0);
		cmd.SetGlobalTexture(_FullCoCTexture, _FullCoCTexture);
		cmd.Blit(source, _PingTexture, material, 1);
		cmd.Blit(_PingTexture, _PongTexture, material, 2);
		cmd.Blit(_PongTexture, BlitDstDiscardContent(cmd, _PingTexture), material, 3);
		cmd.SetGlobalTexture(_DofTexture, _PingTexture);
		cmd.Blit(source, BlitDstDiscardContent(cmd, destination), material, 4);
		cmd.ReleaseTemporaryRT(_FullCoCTexture);
		cmd.ReleaseTemporaryRT(_PingTexture);
		cmd.ReleaseTemporaryRT(_PongTexture);
	}

	private void PrepareBokehKernel(float maxRadius, float rcpAspect)
	{
		if (m_BokehKernel == null || m_BokehKernel.Length != 42)
		{
			m_BokehKernel = new Vector4[42];
		}
		int num = 0;
		float num2 = BladeCount.value;
		float p = 1f - BladeCurvature.value;
		float num3 = BladeRotation.value * ((float)Math.PI / 180f);
		for (int i = 1; i < 4; i++)
		{
			float num4 = 1f / 7f;
			float num5 = ((float)i + num4) / (3f + num4);
			int num6 = i * 7;
			for (int j = 0; j < num6; j++)
			{
				float num7 = (float)Math.PI * 2f * (float)j / (float)num6;
				float num8 = Mathf.Cos((float)Math.PI / num2);
				float num9 = Mathf.Cos(num7 - (float)Math.PI * 2f / num2 * Mathf.Floor((num2 * num7 + (float)Math.PI) / ((float)Math.PI * 2f)));
				float num10 = num5 * Mathf.Pow(num8 / num9, p);
				float num11 = num10 * Mathf.Cos(num7 - num3);
				float num12 = num10 * Mathf.Sin(num7 - num3);
				float num13 = num11 * maxRadius;
				float num14 = num12 * maxRadius;
				float num15 = num13 * num13;
				float num16 = num14 * num14;
				float z = Mathf.Sqrt(num15 + num16);
				float w = num13 * rcpAspect;
				m_BokehKernel[num] = new Vector4(num13, num14, z, w);
				num++;
			}
		}
	}

	public override void SetFloat(string key, float val)
	{
		switch (key)
		{
		case "GaussianStart":
			GaussianStart.value = val;
			break;
		case "GaussianEnd":
			GaussianEnd.value = val;
			break;
		case "GaussianMaxRadius":
			GaussianMaxRadius.value = val;
			break;
		case "FocusDistance":
			FocusDistance.value = val;
			break;
		case "Aperture":
			Aperture.value = val;
			break;
		case "FocalLength":
			FocalLength.value = val;
			break;
		case "BladeCurvature":
			BladeCurvature.value = val;
			break;
		case "BladeRotation":
			BladeRotation.value = val;
			break;
		}
	}

	public override float GetFloat(string key)
	{
		return key switch
		{
			"GaussianStart" => GaussianStart.value, 
			"GaussianEnd" => GaussianEnd.value, 
			"GaussianMaxRadius" => GaussianMaxRadius.value, 
			"FocusDistance" => FocusDistance.value, 
			"Aperture" => Aperture.value, 
			"FocalLength" => FocalLength.value, 
			"BladeCurvature" => BladeCurvature.value, 
			"BladeRotation" => BladeRotation.value, 
			_ => 0f, 
		};
	}

	public override void SetBool(string key, bool val)
	{
		if (key == "HighQualitySampling")
		{
			HighQualitySampling.value = val;
		}
		else
		{
			base.SetBool(key, val);
		}
	}

	public override bool GetBool(string key)
	{
		if (!(key == "HighQualitySampling"))
		{
			return false;
		}
		return HighQualitySampling.value;
	}

	public override void SetInt(string key, int val)
	{
		if (key == "BladeCount")
		{
			BladeCount.value = val;
		}
	}

	public override int GetInt(string key)
	{
		if (!(key == "BladeCount"))
		{
			return 0;
		}
		return BladeCount.value;
	}
}
