using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

[VolumeComponentMenuForRenderPipeline("IQIGame/Blur(模糊)", new Type[] { typeof(UniversalRenderPipeline) })]
[IQIGameSign("Blur(模糊)", GameRender.PropertyType.None, 1, null)]
public class BlurVolume : BaseVolume
{
	public enum BlurType
	{
		BoxBlur,
		DualKawaseBlur,
		DualGaussianBlur
	}

	[Tooltip("模糊类型")]
	public EnumTypeParameter<BlurType> type = new EnumTypeParameter<BlurType>(BlurType.DualKawaseBlur);

	[Tooltip("采样次数")]
	public ClampedIntParameter iterTimes = new ClampedIntParameter(1, 1, 8);

	[IQIGameSign("Radius 模糊半径", GameRender.PropertyType.Float, 1, null)]
	public ClampedFloatParameter radius = new ClampedFloatParameter(0f, 0f, 16f);

	[Tooltip("忽略透明通道")]
	public BoolParameter ignoreTransparents = new BoolParameter(value: false);

	private static readonly List<(BlurVolume volume, Camera camera, RenderTexture target)> pendingCaptures = new List<(BlurVolume, Camera, RenderTexture)>();

	public override string Name => CaptureID + GameRender.BlurVolumeKey;

	public override bool IsActive()
	{
		if (!SelfActive.value || !LODActive)
		{
			return false;
		}
		if (active)
		{
			return true;
		}
		foreach (var pendingCapture in pendingCaptures)
		{
			if (pendingCapture.volume == this)
			{
				return true;
			}
		}
		return false;
	}

	public void RequestCapture(Camera camera, RenderTexture target)
	{
		CancelCapture(target);
		pendingCaptures.Add((this, camera, target));
	}

	public static void CancelCapture(RenderTexture target)
	{
		for (int num = pendingCaptures.Count - 1; num >= 0; num--)
		{
			if ((object)pendingCaptures.get_Item(num).Item3 == target)
			{
				pendingCaptures.RemoveAt(num);
			}
		}
	}

	protected override void OnDisabled()
	{
		for (int num = pendingCaptures.Count - 1; num >= 0; num--)
		{
			if (pendingCaptures.get_Item(num).Item1 == this)
			{
				pendingCaptures.RemoveAt(num);
			}
		}
	}

	public override bool Execute(CommandBuffer cmd, ref GameRender.EffectContext context, ref RenderingData data)
	{
		if (pendingCaptures.Count > 0 && SelfActive.value && LODActive)
		{
			RenderTexture outputFirst = context.outputFirst;
			GameRender.MaterialPropertyBlock materialPropertyBlock = context.block;
			GameRender.ShaderEffectType shaderEffectType = context.type;
			try
			{
				for (int num = pendingCaptures.Count - 1; num >= 0; num--)
				{
					(BlurVolume, Camera, RenderTexture) tuple = pendingCaptures.get_Item(num);
					if (!(tuple.Item1 != this) && !(tuple.Item2 != data.cameraData.camera))
					{
						pendingCaptures.RemoveAt(num);
						if (!(tuple.Item3 == null))
						{
							context.outputFirst = tuple.Item3;
							context.block = Block;
							Draw(cmd, context);
						}
					}
				}
			}
			finally
			{
				context.outputFirst = outputFirst;
				context.block = materialPropertyBlock;
				context.type = shaderEffectType;
			}
		}
		if (active)
		{
			return base.Execute(cmd, ref context, ref data);
		}
		return false;
	}

	protected override bool Draw(CommandBuffer cmd, GameRender.EffectContext context)
	{
		Block.AddValue(GameRender.ShaderKeywords.BlurRadiusKey, radius.value);
		Block.AddValue(GameRender.ShaderKeywords.TimesKey, iterTimes.value);
		Block.AddValue(GameRender.ShaderKeywords.IgnoreAlpha, ignoreTransparents.value);
		switch (type.value)
		{
		case BlurType.BoxBlur:
			context.type = GameRender.ShaderEffectType.BoxBlur;
			break;
		case BlurType.DualKawaseBlur:
			context.type = GameRender.ShaderEffectType.DualKawaseBlur;
			break;
		case BlurType.DualGaussianBlur:
			context.type = GameRender.ShaderEffectType.DualKawaseBlur;
			break;
		}
		GameRender.RenderingUnit(context);
		return true;
	}

	public override void SetFloat(string key, float val)
	{
		radius.value = val;
	}

	public override float GetFloat(string key)
	{
		return radius.value;
	}
}
