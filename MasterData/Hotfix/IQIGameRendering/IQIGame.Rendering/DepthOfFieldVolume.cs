using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/DepthOfFieldVolume(景深)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("DepthOfFieldVolume(景深)", GameRender.PropertyType.None, 1, null)]
public class DepthOfFieldVolume : BaseVolume, IPostProcessComponent
{
	public BoolParameter ShowTest = new BoolParameter(value: false);

	[IQIGameSign("FocusDistance 距离", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter FocusDistance = new FloatParameter(0f);

	[IQIGameSign("Center 对焦点", GameRender.PropertyType.Vector, 1, null)]
	public Vector2Parameter Center = new Vector2Parameter(new Vector2(0f, 0f));

	public Vector2Parameter Shape = new Vector2Parameter(new Vector2(1f, 1f));

	public Vector2Parameter Smooth = new Vector2Parameter(new Vector2(0f, 1f));

	public ClampedFloatParameter FocusPower = new ClampedFloatParameter(0f, 0f, 20f);

	[IQIGameSign("BlurRadius 光圈", GameRender.PropertyType.Float, 1, null)]
	public FloatParameter BlurRadius = new FloatParameter(0f);

	public FloatParameter FarScale = new FloatParameter(1f);

	public FloatParameter NearScale = new FloatParameter(1f);

	private RenderTargetHandle focusFilterCache;

	private RenderTargetHandle blurCache;

	private const string FocusDistanceKey = "FocusDistance";

	private const string BlurRadiusKey = "BlurRadius";

	public override string Name => CaptureID + GameRender.DepthOfFieldVolume;

	public override bool IsUberPost()
	{
		return false;
	}

	protected override void OnEnabled()
	{
		focusFilterCache = default;
		focusFilterCache.Init("FocusFilterTemp");
		blurCache = default;
		blurCache.Init("DofBlurTemp");
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		RenderTextureDescriptor descriptor = context.descriptor;
		descriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
		int temporaryRT = GameRender.Instance.GetTemporaryRT(cmd, focusFilterCache.id, descriptor);
		RenderTargetHandle inputHandle = context.inputHandle;
		RenderTargetHandle outputHandle = context.outputHandle;
		context.outputHandle = focusFilterCache;
		FocusFilter(context);
		int temporaryRT2 = GameRender.Instance.GetTemporaryRT(cmd, blurCache.id, descriptor);
		context.inputHandle = focusFilterCache;
		context.outputHandle = blurCache;
		Blur(context);
		context.inputHandle = blurCache;
		cmd.SetGlobalTexture(GameRender.ShaderKeywords.SourceTex, inputHandle.Identifier());
		context.outputHandle = outputHandle;
		Combine(context);
		context.inputHandle = inputHandle;
		GameRender.Instance.ReleaseTemporaryRT(cmd, temporaryRT);
		GameRender.Instance.ReleaseTemporaryRT(cmd, temporaryRT2);
		return true;
	}

	private void FocusFilter(GameRender.EffectContext unit)
	{
		unit.type = GameRender.ShaderEffectType.FocusFilter;
		Block.AddValue(GameRender.ShaderKeywords.ShowTest, ShowTest.value ? 1 : 0);
		Block.AddValue(GameRender.ShaderKeywords.Focus, FocusDistance.value);
		Block.AddValue(GameRender.ShaderKeywords.Power, FocusPower.value);
		Block.AddValue(GameRender.ShaderKeywords.Params, new Vector4(FarScale.value, NearScale.value, Smooth.value.x, Smooth.value.y));
		Block.AddValue(GameRender.ShaderKeywords.Params2, new Vector4(Center.value.x, Center.value.y, Shape.value.x, Shape.value.y));
		GameRender.RenderingUnit(unit);
	}

	private void Blur(GameRender.EffectContext unit)
	{
		unit.type = GameRender.ShaderEffectType.BokenBlur;
		Block.AddValue(GameRender.ShaderKeywords.BlurRadiusKey, BlurRadius.value);
		GameRender.RenderingUnit(unit);
	}

	private void Combine(GameRender.EffectContext unit)
	{
		unit.type = GameRender.ShaderEffectType.BlendMode;
		Block.AddValue(GameRender.ShaderKeywords.BlendMode, 1);
		GameRender.RenderingUnit(unit);
	}

	public override void SetFloat(string key, float val)
	{
		if (!(key == "FocusDistance"))
		{
			if (key == "BlurRadius")
			{
				BlurRadius.value = val;
			}
		}
		else
		{
			FocusDistance.value = val;
		}
	}

	public override float GetFloat(string key)
	{
		if (!(key == "FocusDistance"))
		{
			if (key == "BlurRadius")
			{
				return BlurRadius.value;
			}
			return 0f;
		}
		return FocusDistance.value;
	}

	public override void SetVector(string key, Vector4 val)
	{
		Center.value = val;
	}

	public override Vector4 GetVector(string key)
	{
		return Center.value;
	}
}
