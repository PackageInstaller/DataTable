using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/ImageretentionVolume(残影)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("ImageretentionVolume(残影)", GameRender.PropertyType.None, 1, null)]
public class ImageretentionVolume : BaseVolume, IPostProcessComponent
{
	private const int MaxFrameCount = 4;

	private const string HistoryNamePrefix = "ImageretentionHistory";

	[IQIGameSign("Intensity 强度", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

	[IQIGameSign("FrameCount 保留帧数", GameRender.PropertyType.Int, 1, null)]
	public ClampedIntParameter frameCount = new ClampedIntParameter(2, 1, 4);

	[IQIGameSign("RetentionTime 残留时间", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter retentionTime = new ClampedFloatParameter(0.5f, 0.05f, 3f);

	[IQIGameSign("FrameInterval 采样间隔", GameRender.PropertyType.Int, 1, null)]
	public ClampedIntParameter frameInterval = new ClampedIntParameter(1, 1, 6);

	private readonly RenderTexture[] historyTextures = new RenderTexture[4];

	private readonly Vector4 historyWeights = Vector4.zero;

	private int writeIndex;

	private int intervalCounter;

	private bool historyReady;

	private const string intensityKey = "intensity";

	private const string frameCountKey = "frameCount";

	private const string retentionTimeKey = "retentionTime";

	private const string frameIntervalKey = "frameInterval";

	public override string Name => CaptureID + GameRender.ImageretentionVolume;

	public override bool IsActive()
	{
		if (base.IsActive())
		{
			return intensity.value > 0f;
		}
		return false;
	}

	protected override void OnDisabled()
	{
		ReleaseHistory();
	}

	public override void OnFrameEnd(CommandBuffer cmd)
	{
		base.OnFrameEnd(cmd);
		if (!IsActive())
		{
			ReleaseHistory();
		}
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		RenderTextureDescriptor historyDescriptor = GetHistoryDescriptor(context.descriptor);
		EnsureHistory(historyDescriptor);
		if (!historyReady)
		{
			FillHistory(cmd, context);
		}
		context.type = GameRender.ShaderEffectType.Imageretention;
		SetHistoryParameters(context);
		GameRender.RenderingUnit(context);
		if (++intervalCounter >= Mathf.Max(1, frameInterval.value))
		{
			intervalCounter = 0;
			CopyCurrentToHistory(cmd, context);
			writeIndex = (writeIndex + 1) % 4;
		}
		return true;
	}

	private RenderTextureDescriptor GetHistoryDescriptor(RenderTextureDescriptor source)
	{
		RenderTextureDescriptor result = source;
		int num = Mathf.Max(1, downSampling.value);
		result.width = Mathf.Max(1, source.width / num);
		result.height = Mathf.Max(1, source.height / num);
		result.depthBufferBits = 0;
		result.msaaSamples = 1;
		result.bindMS = false;
		result.mipCount = 1;
		result.useMipMap = false;
		result.autoGenerateMips = false;
		return result;
	}

	private void EnsureHistory(RenderTextureDescriptor descriptor)
	{
		for (int i = 0; i < 4; i++)
		{
			if (NeedRecreateHistory(historyTextures[i], descriptor))
			{
				GameRender.ReleaseRT(historyTextures[i]);
				historyTextures[i] = CreateHistoryTexture(descriptor, i);
				historyReady = false;
			}
		}
	}

	private bool NeedRecreateHistory(RenderTexture rt, RenderTextureDescriptor descriptor)
	{
		if (GameRender.IsUnityNull(rt))
		{
			return true;
		}
		if (rt.width == descriptor.width && rt.height == descriptor.height && rt.graphicsFormat == descriptor.graphicsFormat)
		{
			return rt.sRGB != descriptor.sRGB;
		}
		return true;
	}

	private RenderTexture CreateHistoryTexture(RenderTextureDescriptor descriptor, int index)
	{
		RenderTexture renderTexture = new RenderTexture(descriptor);
		renderTexture.name = "ImageretentionHistory" + index;
		renderTexture.filterMode = FilterMode.Bilinear;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.Create();
		return renderTexture;
	}

	private void FillHistory(CommandBuffer cmd, GameRender.EffectContext context)
	{
		for (int i = 0; i < 4; i++)
		{
			BlitInput(cmd, context, historyTextures[i]);
		}
		writeIndex = 0;
		intervalCounter = 0;
		historyReady = true;
	}

	private void CopyCurrentToHistory(CommandBuffer cmd, GameRender.EffectContext context)
	{
		BlitInput(cmd, context, historyTextures[writeIndex]);
	}

	private void BlitInput(CommandBuffer cmd, GameRender.EffectContext context, RenderTexture target)
	{
		if (!(target == null))
		{
			if (context.inputTex != null)
			{
				cmd.Blit(context.inputTex, target);
			}
			else
			{
				cmd.Blit(context.inputHandle.Identifier(), target);
			}
		}
	}

	private void SetHistoryParameters(GameRender.EffectContext context)
	{
		int num = Mathf.Clamp(frameCount.value, 1, 4);
		float f = retentionTime.value / (retentionTime.value + 1f);
		float num2 = 0f;
		Vector4 value = historyWeights;
		value.x = ((num >= 1) ? Mathf.Pow(f, 1f) : 0f);
		value.y = ((num >= 2) ? Mathf.Pow(f, 2f) : 0f);
		value.z = ((num >= 3) ? Mathf.Pow(f, 3f) : 0f);
		value.w = ((num >= 4) ? Mathf.Pow(f, 4f) : 0f);
		num2 = value.x + value.y + value.z + value.w;
		if (num2 > 0f)
		{
			value *= intensity.value / num2;
		}
		context.block.AddValue(GameRender.ShaderKeywords.ImageretentionParams, value);
		context.block.AddValue(GameRender.ShaderKeywords.ImageretentionTex0, historyTextures[(writeIndex + 4 - 1) % 4]);
		context.block.AddValue(GameRender.ShaderKeywords.ImageretentionTex1, historyTextures[(writeIndex + 4 - 2) % 4]);
		context.block.AddValue(GameRender.ShaderKeywords.ImageretentionTex2, historyTextures[(writeIndex + 4 - 3) % 4]);
		context.block.AddValue(GameRender.ShaderKeywords.ImageretentionTex3, historyTextures[(writeIndex + 4 - 4) % 4]);
	}

	private void ReleaseHistory()
	{
		for (int i = 0; i < 4; i++)
		{
			GameRender.ReleaseRT(historyTextures[i]);
			historyTextures[i] = null;
		}
		historyReady = false;
		writeIndex = 0;
		intervalCounter = 0;
	}

	public override void SetFloat(string key, float val)
	{
		if (!(key == "intensity"))
		{
			if (key == "retentionTime")
			{
				retentionTime.value = val;
			}
		}
		else
		{
			intensity.value = val;
		}
	}

	public override float GetFloat(string key)
	{
		if (!(key == "intensity"))
		{
			if (key == "retentionTime")
			{
				return retentionTime.value;
			}
			return 0f;
		}
		return intensity.value;
	}

	public override void SetInt(string key, int val)
	{
		if (!(key == "frameCount"))
		{
			if (key == "frameInterval")
			{
				frameInterval.value = val;
			}
		}
		else
		{
			frameCount.value = val;
		}
	}

	public override int GetInt(string key)
	{
		if (!(key == "frameCount"))
		{
			if (key == "frameInterval")
			{
				return frameInterval.value;
			}
			return 0;
		}
		return frameCount.value;
	}
}
