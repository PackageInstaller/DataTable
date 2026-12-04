using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Framework.UniversalParticleSystem;

public static class TextureSheetAnimationModuleSerializer
{
	public static void Read(this ref ParticleSystem.TextureSheetAnimationModule textureSheetAnimation, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		byte value = 0;
		reader.Serialize(ref value);
		textureSheetAnimation.mode = (ParticleSystemAnimationMode)value;
		if (textureSheetAnimation.mode == ParticleSystemAnimationMode.Grid)
		{
			int value2 = 0;
			int value3 = 0;
			reader.Serialize(ref value2);
			reader.Serialize(ref value3);
			textureSheetAnimation.numTilesX = value2;
			textureSheetAnimation.numTilesY = value3;
		}
		else
		{
			for (int i = 0; i < proxy.contexts[index].textureSheetAnimationSprites.Length; i++)
			{
				textureSheetAnimation.AddSprite(proxy.contexts[index].textureSheetAnimationSprites[i]);
			}
		}
		byte value4 = 0;
		reader.Serialize(ref value4);
		textureSheetAnimation.animation = (ParticleSystemAnimationType)value4;
		if (textureSheetAnimation.animation == ParticleSystemAnimationType.SingleRow)
		{
			byte value5 = 0;
			reader.Serialize(ref value5);
			textureSheetAnimation.rowMode = (ParticleSystemAnimationRowMode)value5;
			if (textureSheetAnimation.rowMode == ParticleSystemAnimationRowMode.Custom)
			{
				int value6 = 0;
				reader.Serialize(ref value6);
				textureSheetAnimation.rowIndex = value6;
			}
		}
		byte value7 = 0;
		reader.Serialize(ref value7);
		textureSheetAnimation.timeMode = (ParticleSystemAnimationTimeMode)value7;
		if (textureSheetAnimation.timeMode == ParticleSystemAnimationTimeMode.Lifetime)
		{
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			minMaxCurve.Read(reader);
			textureSheetAnimation.frameOverTime = minMaxCurve;
		}
		else if (textureSheetAnimation.timeMode == ParticleSystemAnimationTimeMode.FPS)
		{
			Vector2 value8 = default;
			reader.Serialize(ref value8);
			textureSheetAnimation.speedRange = value8;
		}
		else
		{
			float value9 = 0f;
			reader.Serialize(ref value9);
			textureSheetAnimation.fps = value9;
		}
		ParticleSystem.MinMaxCurve minMaxCurve2 = default;
		minMaxCurve2.Read(reader);
		textureSheetAnimation.startFrame = minMaxCurve2;
		int value10 = 0;
		reader.Serialize(ref value10);
		textureSheetAnimation.cycleCount = value10;
		UVChannelFlags value11 = (UVChannelFlags)0;
		reader.Serialize(ref value11);
		textureSheetAnimation.uvChannelMask = value11;
	}
}
