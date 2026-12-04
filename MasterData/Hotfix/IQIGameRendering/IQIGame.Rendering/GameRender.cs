using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public sealed class GameRender
{
	internal class Blur
	{
		private const int MaxTempRTCount = 32;

		private const string downSamplingKeyPrefix = "BlurDownTemp";

		private const string upSamplingKeyPrefix = "BlurUpTemp";

		private const string bloomMipDownKeyPrefix = "BloomMipDown";

		private const string bloomMipUpKeyPrefix = "BloomMipUp";

		private static readonly int[] downSamplingIDs = CreateTempRTIDs("BlurDownTemp");

		private static readonly int[] upSamplingIDs = CreateTempRTIDs("BlurUpTemp");

		private static readonly int[] bloomMipDownIDs = CreateTempRTIDs("BloomMipDown");

		private static readonly int[] bloomMipUpIDs = CreateTempRTIDs("BloomMipUp");

		private static string BloomSourceTex = "_SourceTexLowMip";

		private static readonly int BloomSourceTexID = Shader.PropertyToID(BloomSourceTex);

		private static readonly List<int> downCacheList = new List<int>();

		private static readonly List<int> upCacheList = new List<int>();

		private static readonly List<int> _BlurMipDown = new List<int>();

		private static readonly List<int> _BlurMipUp = new List<int>();

		private static int[] CreateTempRTIDs(string prefix)
		{
			int[] array = new int[32];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Shader.PropertyToID(prefix + i);
			}
			return array;
		}

		private static int GetTempRTID(int[] ids, string prefix, int index)
		{
			if ((uint)index < (uint)ids.Length)
			{
				return ids[index];
			}
			return Shader.PropertyToID(prefix + index);
		}

		internal static void BoxBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(BoxBlurShader);
			if (!(material == null))
			{
				SetKeyward(material, ShaderKeywords.IgnoreAlpha, data.block.GetBoolValue(ShaderKeywords.IgnoreAlpha));
				float floatValue = data.block.GetFloatValue(ShaderKeywords.BlurRadiusKey);
				material.SetFloat(ShaderKeywords.BlurRadiusKey, floatValue);
				Blit(data, material);
			}
		}

		internal static void DualGaussianBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			float floatValue = data.block.GetFloatValue(ShaderKeywords.BlurRadiusKey);
			if (floatValue <= 0f)
			{
				return;
			}
			Material material = Instance.GetMaterial(DualGaussianBlurShader);
			if (material == null)
			{
				return;
			}
			SetKeyward(material, ShaderKeywords.IgnoreAlpha, data.block.GetBoolValue(ShaderKeywords.IgnoreAlpha));
			material.SetFloat(ShaderKeywords.BlurRadiusKey, floatValue);
			int intValue = data.block.GetIntValue(ShaderKeywords.TimesKey);
			CommandBuffer cmd = data.cmd;
			RenderTextureDescriptor descriptor = data.descriptor;
			int num = -1;
			downCacheList.Clear();
			upCacheList.Clear();
			for (int i = 0; i < intValue; i++)
			{
				if (descriptor.width < 2)
				{
					break;
				}
				if (descriptor.height < 2)
				{
					break;
				}
				int temporaryRT = Instance.GetTemporaryRT(cmd, GetTempRTID(downSamplingIDs, "BlurDownTemp", i), descriptor);
				if (num == -1)
				{
					Blit(data, temporaryRT, material);
				}
				else
				{
					Blit(cmd, num, temporaryRT, material);
					if (i < intValue - 1)
					{
						int temporaryRT2 = instance.GetTemporaryRT(cmd, GetTempRTID(upSamplingIDs, "BlurUpTemp", i), descriptor);
						upCacheList.Add(temporaryRT2);
					}
				}
				num = temporaryRT;
				descriptor.width = Mathf.Max(descriptor.width >> 1, 1);
				descriptor.height = Mathf.Max(descriptor.height >> 1, 1);
				downCacheList.Add(temporaryRT);
			}
			int input = downCacheList.get_Item(downCacheList.Count - 1);
			for (int num2 = upCacheList.Count - 1; num2 >= 0; num2--)
			{
				Blit(cmd, input, upCacheList.get_Item(num2));
				input = upCacheList.get_Item(num2);
			}
			Blit(cmd, input, data.outputFirst, data.outputHandle);
			for (int j = 0; j < downCacheList.Count; j++)
			{
				Instance.ReleaseTemporaryRT(cmd, downCacheList.get_Item(j));
			}
			for (int k = 0; k < upCacheList.Count; k++)
			{
				Instance.ReleaseTemporaryRT(cmd, upCacheList.get_Item(k));
			}
		}

		internal static void DualKawaseBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(DualKawaseBlurShader);
			if (material == null)
			{
				return;
			}
			SetKeyward(material, ShaderKeywords.IgnoreAlpha, data.block.GetBoolValue(ShaderKeywords.IgnoreAlpha));
			float floatValue = data.block.GetFloatValue(ShaderKeywords.BlurRadiusKey);
			material.SetFloat(ShaderKeywords.BlurRadiusKey, floatValue);
			int intValue = data.block.GetIntValue(ShaderKeywords.TimesKey);
			CommandBuffer cmd = data.cmd;
			RenderTextureDescriptor descriptor = data.descriptor;
			int num = -1;
			downCacheList.Clear();
			upCacheList.Clear();
			for (int i = 0; i < intValue; i++)
			{
				if (descriptor.width < 2)
				{
					break;
				}
				if (descriptor.height < 2)
				{
					break;
				}
				int temporaryRT = Instance.GetTemporaryRT(cmd, GetTempRTID(downSamplingIDs, "BlurDownTemp", i), descriptor);
				if (num == -1)
				{
					Blit(data, temporaryRT, material);
				}
				else
				{
					Blit(cmd, num, temporaryRT, material);
					if (i < intValue - 1)
					{
						int temporaryRT2 = instance.GetTemporaryRT(cmd, GetTempRTID(upSamplingIDs, "BlurUpTemp", i), descriptor);
						upCacheList.Add(temporaryRT2);
					}
				}
				num = temporaryRT;
				descriptor.width = Mathf.Max(descriptor.width >> 1, 1);
				descriptor.height = Mathf.Max(descriptor.height >> 1, 1);
				downCacheList.Add(temporaryRT);
			}
			int input = downCacheList.get_Item(downCacheList.Count - 1);
			for (int num2 = upCacheList.Count - 1; num2 >= 0; num2--)
			{
				Blit(cmd, input, upCacheList.get_Item(num2));
				input = upCacheList.get_Item(num2);
			}
			Blit(cmd, input, data.outputFirst, data.outputHandle);
			for (int j = 0; j < downCacheList.Count; j++)
			{
				Instance.ReleaseTemporaryRT(cmd, downCacheList.get_Item(j));
			}
			for (int k = 0; k < upCacheList.Count; k++)
			{
				Instance.ReleaseTemporaryRT(cmd, upCacheList.get_Item(k));
			}
		}

		internal static void LODGaussianBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(LODGaussianBlurShader);
			if (material == null)
			{
				return;
			}
			SetKeyward(material, ShaderKeywords.IgnoreAlpha, data.block.GetBoolValue(ShaderKeywords.IgnoreAlpha));
			float value = Mathf.Lerp(0.05f, 0.95f, data.block.GetFloatValue(ShaderKeywords.RadiusKey));
			material.SetFloat(ShaderKeywords.RadiusKey, value);
			material.SetFloat(ShaderKeywords.Sigma, data.block.GetFloatValue(ShaderKeywords.Sigma));
			material.SetInt(ShaderKeywords.Mode, data.block.GetIntValue(ShaderKeywords.Mode));
			_BlurMipDown.Clear();
			_BlurMipUp.Clear();
			CommandBuffer cmd = data.cmd;
			RenderTextureDescriptor descriptor = data.descriptor;
			int num = -1;
			int intValue = data.block.GetIntValue(ShaderKeywords.TimesKey);
			intValue = Mathf.Max(2, intValue);
			for (int i = 0; i < intValue; i++)
			{
				if (descriptor.width < 2)
				{
					break;
				}
				if (descriptor.height < 2)
				{
					break;
				}
				int temporaryRT = Instance.GetTemporaryRT(cmd, GetTempRTID(bloomMipDownIDs, "BloomMipDown", i), descriptor);
				int temporaryRT2 = Instance.GetTemporaryRT(cmd, GetTempRTID(bloomMipUpIDs, "BloomMipUp", i), descriptor);
				if (num == -1)
				{
					Blit(data, temporaryRT2, material);
				}
				else
				{
					Blit(cmd, num, temporaryRT2, material);
				}
				Blit(cmd, temporaryRT2, temporaryRT, material, 1);
				num = temporaryRT;
				_BlurMipDown.Add(temporaryRT);
				_BlurMipUp.Add(temporaryRT2);
				descriptor.width = Mathf.Max(2, descriptor.width >> 1);
				descriptor.height = Mathf.Max(2, descriptor.height >> 1);
			}
			int count = _BlurMipDown.Count;
			if (count < 2)
			{
				if (count == 1)
				{
					Blit(cmd, _BlurMipDown.get_Item(0), data.outputFirst, data.outputHandle);
				}
				else
				{
					Blit(data);
				}
				for (int j = 0; j < _BlurMipDown.Count; j++)
				{
					Instance.ReleaseTemporaryRT(cmd, _BlurMipDown.get_Item(j));
				}
				for (int k = 0; k < _BlurMipUp.Count; k++)
				{
					Instance.ReleaseTemporaryRT(cmd, _BlurMipUp.get_Item(k));
				}
				return;
			}
			int num2 = num;
			for (int num3 = count - 2; num3 > 0; num3--)
			{
				int input = _BlurMipDown.get_Item(num3);
				int num4 = _BlurMipUp.get_Item(num3);
				cmd.SetGlobalTexture(BloomSourceTexID, num2);
				Blit(cmd, input, num4, material, 2);
				num2 = num4;
			}
			cmd.SetGlobalTexture(BloomSourceTexID, num2);
			Blit(data, material, 2);
			for (int l = 0; l < _BlurMipDown.Count; l++)
			{
				Instance.ReleaseTemporaryRT(cmd, _BlurMipDown.get_Item(l));
			}
			for (int m = 0; m < _BlurMipUp.Count; m++)
			{
				Instance.ReleaseTemporaryRT(cmd, _BlurMipUp.get_Item(m));
			}
		}

		internal static void BokenBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(BokenBlurShader);
			if (!(material == null))
			{
				data.block.SetMaterialProperties(material);
				Blit(data, material);
			}
		}

		internal static void RadialBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(RadialBlurShader);
			if (!(material == null))
			{
				data.block.SetMaterialProperties(material);
				Blit(data, material);
			}
		}

		internal static void UnityBloomGaussianBlur(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(UnityBloomGaussianBlurShader);
			if (material == null)
			{
				return;
			}
			float value = Mathf.Lerp(0.05f, 0.95f, data.block.GetFloatValue(ShaderKeywords.RadiusKey));
			material.SetFloat(ShaderKeywords.RadiusKey, value);
			material.SetFloat(ShaderKeywords.Sigma, data.block.GetFloatValue(ShaderKeywords.Sigma));
			_BlurMipDown.Clear();
			_BlurMipUp.Clear();
			CommandBuffer cmd = data.cmd;
			RenderTextureDescriptor descriptor = data.descriptor;
			int num = -1;
			int intValue = data.block.GetIntValue(ShaderKeywords.TimesKey);
			intValue = Mathf.Max(2, intValue);
			for (int i = 0; i < intValue; i++)
			{
				if (descriptor.width < 2)
				{
					break;
				}
				if (descriptor.height < 2)
				{
					break;
				}
				int temporaryRT = Instance.GetTemporaryRT(cmd, GetTempRTID(bloomMipDownIDs, "BloomMipDown", i), descriptor);
				int temporaryRT2 = Instance.GetTemporaryRT(cmd, GetTempRTID(bloomMipUpIDs, "BloomMipUp", i), descriptor);
				if (num == -1)
				{
					Blit(data, temporaryRT2, material);
				}
				else
				{
					Blit(cmd, num, temporaryRT2, material);
				}
				Blit(cmd, temporaryRT2, temporaryRT, material, 1);
				num = temporaryRT;
				_BlurMipDown.Add(temporaryRT);
				_BlurMipUp.Add(temporaryRT2);
				descriptor.width = Mathf.Max(2, descriptor.width >> 1);
				descriptor.height = Mathf.Max(2, descriptor.height >> 1);
			}
			int count = _BlurMipDown.Count;
			if (count < 2)
			{
				if (count == 1)
				{
					Blit(cmd, _BlurMipDown.get_Item(0), data.outputFirst, data.outputHandle);
				}
				else
				{
					Blit(data);
				}
				for (int j = 0; j < _BlurMipDown.Count; j++)
				{
					Instance.ReleaseTemporaryRT(cmd, _BlurMipDown.get_Item(j));
				}
				for (int k = 0; k < _BlurMipUp.Count; k++)
				{
					Instance.ReleaseTemporaryRT(cmd, _BlurMipUp.get_Item(k));
				}
				return;
			}
			int num2 = num;
			for (int num3 = count - 2; num3 > 0; num3--)
			{
				int input = _BlurMipDown.get_Item(num3);
				int num4 = _BlurMipUp.get_Item(num3);
				cmd.SetGlobalTexture(BloomSourceTexID, num2);
				Blit(cmd, input, num4, material, 2);
				num2 = num4;
			}
			cmd.SetGlobalTexture(BloomSourceTexID, num2);
			Blit(data, material, 2);
			for (int l = 0; l < _BlurMipDown.Count; l++)
			{
				Instance.ReleaseTemporaryRT(cmd, _BlurMipDown.get_Item(l));
			}
			for (int m = 0; m < _BlurMipUp.Count; m++)
			{
				Instance.ReleaseTemporaryRT(cmd, _BlurMipUp.get_Item(m));
			}
		}
	}

	internal class Common
	{
		internal static void SigmoidBlend(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(SigmoidBlendShader);
			if (!(material == null))
			{
				material.SetVector(ShaderKeywords.SigmoidParams, data.block.GetVectorValue(ShaderKeywords.SigmoidParams));
				material.SetColor(ShaderKeywords.Color, data.block.GetColorValue(ShaderKeywords.Color));
				Blit(data, material);
			}
		}

		internal static void BlendMode(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(BlendModeShader);
			if (!(material == null))
			{
				int intValue = data.block.GetIntValue(ShaderKeywords.BlendMode);
				if (intValue < 0 || intValue >= material.passCount)
				{
					Debug.LogError($"混合 Pass 越界：{intValue}。请通过 AddValue 的 BlendMode 枚举重载设置模式。");
					return;
				}
				data.block.SetMaterialProperties(material);
				Blit(data, material, intValue);
			}
		}
	}

	internal class Filter
	{
		internal static void BrightnessFilter(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(BrightnessFilterShader);
			if (!(material == null))
			{
				float floatValue = data.block.GetFloatValue(ShaderKeywords.ThresholdKey);
				material.SetFloat(ShaderKeywords.ThresholdKey, floatValue);
				float floatValue2 = data.block.GetFloatValue(ShaderKeywords.ClampKey);
				material.SetFloat(ShaderKeywords.ClampKey, floatValue2);
				Blit(data, material);
			}
		}

		internal static void FocusFilter(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(FocusFilterShader);
			if (!(material == null))
			{
				data.block.SetMaterialProperties(material);
				Blit(data, material);
			}
		}

		internal static void Sharpen(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(SharpenShader);
			if (!(material == null))
			{
				material.SetVector(ShaderKeywords.SharpenParams, data.block.GetVectorValue(ShaderKeywords.SharpenParams));
				int intValue = data.block.GetIntValue(ShaderKeywords.SharpenMode);
				Blit(data, material, intValue);
			}
		}

		internal static void SnowflakeScreen(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(SnowflakeScreenShader);
			if (!(material == null))
			{
				material.SetVector(ShaderKeywords.SnowflakeScreenParams, data.block.GetVectorValue(ShaderKeywords.SnowflakeScreenParams));
				Blit(data, material);
			}
		}

		internal static void Faultsignal(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(FaultsignalShader);
			if (!(material == null))
			{
				material.SetVector(ShaderKeywords.FaultsignalParams, data.block.GetVectorValue(ShaderKeywords.FaultsignalParams));
				material.SetVector(ShaderKeywords.FaultsignalParams2, data.block.GetVectorValue(ShaderKeywords.FaultsignalParams2));
				Blit(data, material);
			}
		}

		internal static void Imageretention(EffectContext data)
		{
			if (data.outputFirst == null)
			{
				_ = data.outputHandle;
			}
			Material material = Instance.GetMaterial(ImageretentionShader);
			if (!(material == null))
			{
				data.block.SetMaterialProperties(material);
				Blit(data, material);
			}
		}
	}

	public enum CameraType
	{
		MainCamera,
		UICamera
	}

	public enum LODLevel
	{
		Low,
		Medium,
		High,
		PC
	}

	public enum AntiAliasing
	{
		Disable = 0,
		FXAA = 1,
		_2xMSAA = 2,
		_4xMSAA = 4,
		_8xMSAA = 8
	}

	public enum ShadowType
	{
		Disable,
		HardShadows,
		PlanarShadow
	}

	public enum PropertyType
	{
		None = -1,
		Int,
		Float,
		Vector,
		VectorInt,
		Color,
		Texture,
		Bool,
		Matrix4x4,
		SingleMaterial
	}

	public enum ShaderEffectType
	{
		None,
		BoxBlur,
		KawaseBlur,
		DualKawaseBlur,
		DualGaussianBlur,
		LODGaussianBlur,
		BokenBlur,
		RadialBlur,
		BrightnessFilter,
		Sharpen,
		SnowflakeScreen,
		Faultsignal,
		Imageretention,
		SigmoidBlend,
		BlendMode,
		UnityBloomGaussianBlur,
		FocusFilter
	}

	public enum BlendMode
	{
		Blend = 0,
		Addtive = 1,
		Premultiply = 2,
		SoftAdd = 3,
		Multiply = 4,
		Multiply2x = 5,
		Darken = 6,
		Lighten = 7,
		Screen = 8,
		Luminance = 9,
		LuminanceStep = 10,
		Lerp = 100,
		AlphaLerp = 101,
		Invert = 102
	}

	public enum WeatherType
	{
		None,
		Rain,
		Snow,
		Thunderstorm
	}

	public enum FeatureStateType
	{
		Vegetation,
		CelAddLight,
		Volume,
		Weather,
		PrePass,
		SortingPass,
		ToneShape,
		PlanarShadow,
		ProceduralSkyBox
	}

	public static class ShaderKeywords
	{
		public static readonly string MainColor = "_MainColor";

		public static readonly string RadiusKey = "_Radius";

		public static readonly string BlurRadiusKey = "_BlurRadius";

		public static readonly string ThresholdKey = "_Threshold";

		public static readonly string ClampKey = "_Clamp";

		public static readonly string IntensityKey = "_Intensity";

		public static readonly string TimesKey = "_Times";

		public static readonly string UseRGBM = "_USE_RGBM";

		public static readonly string TargetTex = "_TempTargetTex";

		public static readonly string Color = "_Color";

		public static readonly string Color1 = "_Color1";

		public static readonly string Color2 = "_Color2";

		public static readonly string Mode = "_Mode";

		public static readonly string Sigma = "_Sigma";

		public static readonly string IgnoreAlpha = "_IGNORE_ALPHA";

		public static readonly string Center = "_Center";

		public static readonly string Offset = "_Offset";

		public static readonly string Smoothness = "_Smoothness";

		public static readonly string Ratio = "_Ratio";

		public static readonly string Index = "_Index";

		public static readonly string BlendMode = "_BlendMode";

		public static readonly string BlendOpacity = "_BlendOpacity";

		public static readonly string SourceTex = "_SourceBlendTex";

		public static readonly string NoiseTex = "_NoiseTex";

		public static readonly string WorldRootCenter = "_WorldRootCenter";

		public static readonly string EyeIndex = "_EyeIndex";

		public static readonly string MouthIndex = "_MouthIndex";

		public static readonly string PlanarShadowOff = "_PlanarShadowOff";

		public static readonly string ScreenSize = "_ScreenSize";

		public static readonly string UseHDR = "_UseHDR";

		public static readonly string UnityFXAAEnable = "_IQI_UNITY_FXAA_ON";

		public static readonly string BloomEnable = "_IQI_BLOOM_ON";

		public static readonly string BloomBlurTex = "_BloomBlurTex";

		public static readonly string BloomColor = "_BloomColor";

		public static readonly string SigmoidParams = "_SigmoidParams";

		public static readonly string VignetteColor = "_VignetteColor";

		public static readonly string VignetteParams = "_VignetteParams";

		public static readonly string ColorAdjustParams = "_ColorAdjustParams";

		public static readonly string ColorFilterParams = "_ColorFilter";

		public static readonly string UsedColorBalance = "_UsedColorBalance";

		public static readonly string ShaHiLimits = "_ShaHiLimits";

		public static readonly string Shadows = "_Shadows";

		public static readonly string Midtones = "_Midtones";

		public static readonly string Highlights = "_Highlights";

		public static readonly string UsedColorWheels = "_UsedColorWheels";

		public static readonly string Lift = "_Lift";

		public static readonly string Gamma = "_Gamma";

		public static readonly string Gain = "_Gain";

		public static readonly string RGBSplitEnable = "_IQI_RGBSPLIT_ON";

		public static readonly string RGBSplitParams = "_RGBSplitParams";

		public static readonly string BlackWhiteFlickerEnable = "_IQI_BLACKWHITEFLICKER_ON";

		public static readonly string BlackWhiteParams = "_BlackWhiteParams";

		public static readonly string BlackFlickerColor = "_BlackFlickerColor";

		public static readonly string WhiteFlickerColor = "_WhiteFlickerColor";

		public static readonly string FlickerBrushTex = "_FlickerBrushTex";

		public static readonly string NegativeParams = "_NegativeParams";

		public static readonly string SharpenParams = "_SharpenParams";

		public static readonly string SharpenMode = "_SharpenMode";

		public static readonly string SnowflakeScreenParams = "_SnowflakeScreenParams";

		public static readonly string FaultsignalParams = "_FaultsignalParams";

		public static readonly string FaultsignalParams2 = "_FaultsignalParams2";

		public static readonly string ImageretentionParams = "_ImageretentionParams";

		public static readonly string ImageretentionTex0 = "_ImageretentionTex0";

		public static readonly string ImageretentionTex1 = "_ImageretentionTex1";

		public static readonly string ImageretentionTex2 = "_ImageretentionTex2";

		public static readonly string ImageretentionTex3 = "_ImageretentionTex3";

		public static readonly string FogEnable = "_IQI_FOG_ON";

		public static readonly string RoomViewEnable = "_IQI_ROOM_VIEW_ON";

		public static readonly string FogNoise = "_FogNoiseTex";

		public static readonly string FogLinear = "_FogLinear";

		public static readonly string FogParams = "_FogParams";

		public static readonly string FogEdgeSoftness = "_FogEdgeSoftness";

		public static readonly string FogColor = "_FogColor";

		public static readonly string SkyFogColor = "_SkyFogColor";

		public static readonly string SkyMoonOffset = "_SkyMoonOffset";

		public static readonly string CrackInputTex = "_CrackInputTex";

		public static readonly string SDFFront = "_FaceSDFFront";

		public static readonly string SDFRight = "_FaceSDFRight";

		public static readonly string ShowTest = "_ShowTest";

		public static readonly string Focus = "_Focus";

		public static readonly string Power = "_Power";

		public static readonly string Params = "_Params";

		public static readonly string Params2 = "_Params2";

		public static readonly string ParamsTex = "_ParamsTex";

		public static readonly string RandomSeed = "_RandomSeed";

		public static readonly string FXAAParams = "_FXAAParams";

		public static readonly string WorldPlayerCenter = "_WorldPlayerCenter";

		public static readonly string CelMainLightForward = "_MainLightForward";

		public static readonly string CelMainLightLocalToWorld = "_MainLightLocalToWorldMatrix";

		public static readonly string CelMainLightColor1 = "_MainLightColor1";

		public static readonly string CelMainLightColor2 = "_MainLightColor2";

		public static readonly string CelLightCount = "_CelLightCount";

		public static readonly string CelLightsPosition = "_CelLightPositionBuffer";

		public static readonly string CelLightsColor1 = "_CelLightColorBuffer1";

		public static readonly string CelLightsColor2 = "_CelLightColorBuffer2";

		public static readonly string CelLightsAttenuation = "_CelLightAttenuationBuffer";

		public static readonly string ScreenSpaceShadowMap = "_ScreenSpaceShadowMap";

		public static readonly string ScreenSpaceShadowSpaceMatrix = "_ScreenSpaceShadowSpaceMatrix";

		public static readonly string WeatherCameraMatrix = "_WeatherCameraMatrix";

		public static readonly string WeatherParams = "_WeatherParmas";

		public static readonly string WeatherColor = "_WeatherColor";

		public static readonly string WeatherFeatures = "_WeatherFeatures";

		public static readonly string WeatherNoise = "_WeatherNoise";

		public static readonly string WeatherRipple = "_WeatherRipple";

		public static readonly string WindWaveParams = "_WindWaveParams";

		public static readonly string WindSpeed = "_WindSpeed";

		public static readonly string DayTime = "_DayTime";

		public static readonly string CameraForward = "_CameraForward";

		public static readonly string SkySunColor = "_SunColor";

		public static readonly string SkyMoonColor = "_MoonColor";

		public static readonly string SkyColor = "_SkyColor";

		public static readonly string SkyLineColor = "_SkyLineColor";

		public static readonly string SunMieColor = "_SunMieColor";

		public static readonly string MoonMieColor = "_MoonMieColor";

		public static readonly string CloudDarkColor = "_CloudDarkColor";

		public static readonly string CloudBrightColor = "_CloudBrightColor";

		public static readonly string OperableCharacter = "_OperableCharacter";

		public static readonly string OperablePerspectivity = "_OperablePerspectivity";

		public static readonly string GlobalCharacterExposure = "_GlobalCharacterExposure";

		public static readonly string GlobalSceneExposure = "_GlobalSceneExposure";

		public static readonly string GlobalCharacterFresnel = "_GlobalCharacterFresnel";

		public static readonly string GlobalCharacterFresnelColor = "_GlobalCharacterFresnelColor";

		public static readonly string CharacterDissovleParam = "_DissolveParams";

		public static readonly string CharacterDissolveCenter = "_DissolveCenter";

		public static readonly string CharacterDissovleColor = "_DissolveColor";

		public static readonly string VegetaionPointsInfo = "_VegetaionPointsInfo";

		public static readonly string VegetaionPosInfo = "_VegetaionPosInfo";

		public static readonly string VegetaionColorInfo = "_VegetaionColorInfo";

		public static readonly string VegetaionGroundInfo = "_VegetaionGroundInfo";

		public static readonly string UNITY_ADDITIONAL_LIGHT = "_ADDITIONAL_LIGHTS";

		public static readonly string UNITY_SHADOW = "_MAIN_LIGHT_SHADOWS";

		public static readonly string UNITY_SHADOW_CAST = "_MAIN_LIGHT_SHADOWS_CASCADE";

		public static readonly string UNITY_SHADOW_SOFT = "_SHADOWS_SOFT";

		public static readonly string UNITY_MAINLIGHT_SHADOWMAP = "_MainLightShadowmapTexture";
	}

	public static class ComputeShaderKeys
	{
		public static readonly string CS_UNITY_MAIN_SHADOWMAP = "_UnityMainLightShadowMapTexture";

		public static readonly string CullingMain = "CullingMain";

		public static readonly string LODCullingMain = "LODCullingMain";

		public static readonly string VegetationZCulling = "zCulling";

		public static readonly string VegetationPointsBuffer = "pointsBuffer";

		public static readonly string VegetationMaxPointsCount = "maxPointsCount";

		public static readonly string VegetationPointsCulling = "cullingBuffer";

		public static readonly string VegetationLOD0Buffer = "lod0Buffer";

		public static readonly string VegetationLOD1Buffer = "lod1Buffer";

		public static readonly string VegetationLOD2Buffer = "lod2Buffer";

		public static readonly string VegetationLODCameraPosition = "lodCameraPosition";

		public static readonly string VegetationLOD0SqrDistance = "lod0SqrDistance";

		public static readonly string VegetationLOD1SqrDistance = "lod1SqrDistance";

		public static readonly string VegetationLOD2SqrDistance = "lod2SqrDistance";

		public static readonly string TrepezoidClockwise = "trapezoidClockwise";

		public static readonly string VegetationCullingPlanes = "cullingPlanes";

		public static readonly string ColliderShadowMain = "ColliderShadowMain";

		public static readonly string ShaodwReceiverCount = "_ShaodwReceiverCount";

		public static readonly string ShadowReceiverBuffer = "_ShadowReceiverBuffer";

		public static readonly string ShadowAreaBuffer = "_ShadowAreaBuffer";
	}

	public static class SpineKeywords
	{
		public static readonly string PackingTex = "_BinPackingTex";

		public static readonly string SpineAmbientTex = "_SpineAmbientTex";

		public static readonly string SpineCommonNoiseTex = "_SpineCommonNoiseTex";

		public static readonly string PackingOrigParam = "_PackingOrigParam";

		public static readonly string PackingUVParam = "_PackingUVParam";

		public static readonly string PackingTransparentParam = "_TransparentParam";

		public static readonly string PackingOutlineParam = "_OutlineParam";

		public static readonly string SmokeColor = "_SmokeColor";

		public static readonly string SmokeParam = "_SmokeParmas";

		public static readonly string WaveParam = "_WaveParmas";

		public const string OutlineEnabledKey = "_OUTLINE_ON";

		public const string TransparentEnabledKey = "_TRANSPARENT_ON";

		public const string AmbientEnabledKey = "_AMBIENT_ON";

		public const string SmokeEnabledKey = "_SMOKE_ON";
	}

	public class EffectContext
	{
		public ShaderEffectType type;

		public CommandBuffer cmd;

		public MaterialPropertyBlock block;

		public int initialWidth;

		public int initialHeight;

		public RenderTargetHandle sourceHandle;

		public RenderTargetHandle inputHandle;

		public RenderTargetHandle outputHandle;

		public Texture inputTex;

		public RenderTexture outputFirst;

		public RenderTextureDescriptor descriptor;

		public CameraData cameraData;

		public ScriptableRenderContext renderer;
	}

	public class MaterialPropertyBlock
	{
		private Dictionary<string, float> floatProperties = new Dictionary<string, float>();

		private Dictionary<string, int> IntProperties = new Dictionary<string, int>();

		private Dictionary<string, Color> colorProperties = new Dictionary<string, Color>();

		private Dictionary<string, Vector4> vectorProperties = new Dictionary<string, Vector4>();

		private Dictionary<string, Texture> textureProperties = new Dictionary<string, Texture>();

		private Dictionary<string, bool> boolProperties = new Dictionary<string, bool>();

		public void AddValue(string key, float value)
		{
			floatProperties.set_Item(key, value);
		}

		public void AddValue(string key, int value)
		{
			IntProperties.set_Item(key, value);
		}

		public void AddValue(string key, BlendMode value)
		{
			if (key != ShaderKeywords.BlendMode)
			{
				throw new ArgumentException("BlendMode 仅支持混合模式参数。", "key");
			}
			IntProperties.set_Item(key, GameRenderUtility.GetBlendModePass(value));
		}

		public void AddValue(string key, bool value)
		{
			boolProperties.set_Item(key, value);
		}

		public void AddValue(string key, Color value)
		{
			colorProperties.set_Item(key, value);
		}

		public void AddValue(string key, Vector4 value)
		{
			vectorProperties.set_Item(key, value);
		}

		public void AddValue(string key, Texture value)
		{
			textureProperties.set_Item(key, value);
		}

		public float GetFloatValue(string key)
		{
			if (floatProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return 0f;
		}

		public int GetIntValue(string key)
		{
			if (IntProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return 0;
		}

		public bool GetBoolValue(string key)
		{
			if (boolProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return false;
		}

		public Color GetColorValue(string key)
		{
			if (colorProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return default;
		}

		public Vector4 GetVectorValue(string key)
		{
			if (vectorProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return default;
		}

		public Texture GetTextureValue(string key)
		{
			if (textureProperties.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}

		public void SetMaterialProperties(Material mat)
		{
			foreach (KeyValuePair<string, float> floatProperty in floatProperties)
			{
				mat.SetFloat(floatProperty.Key, floatProperty.Value);
			}
			foreach (KeyValuePair<string, int> intProperty in IntProperties)
			{
				mat.SetInt(intProperty.Key, intProperty.Value);
			}
			foreach (KeyValuePair<string, bool> boolProperty in boolProperties)
			{
				mat.SetFloat(boolProperty.Key, boolProperty.Value ? 1 : 0);
			}
			foreach (KeyValuePair<string, Color> colorProperty in colorProperties)
			{
				mat.SetColor(colorProperty.Key, colorProperty.Value);
			}
			foreach (KeyValuePair<string, Vector4> vectorProperty in vectorProperties)
			{
				mat.SetVector(vectorProperty.Key, vectorProperty.Value);
			}
			foreach (KeyValuePair<string, Texture> textureProperty in textureProperties)
			{
				mat.SetTexture(textureProperty.Key, textureProperty.Value);
			}
		}
	}

	private struct CelLightDatas
	{
		public Vector4 color1;

		public Vector4 color2;

		public Vector4 position;

		public Vector4 attenuation;
	}

	internal static class CelLightShaderConstant
	{
		public static int CelMainLightForwardProperty;

		public static int CelMainLightLocalToWorldProperty;

		public static int CelMainLightColor1Property;

		public static int CelMainLightColor2Property;

		public static int CelLightCountProperty;

		public static int CelLightsPositionProperty;

		public static int CelLightsColor1Property;

		public static int CelLightsColor2Property;

		public static int CelLightsAttenuationProperty;
	}

	private static GameRender instance;

	private Vector3 mainPlayerCenter;

	public static int MaxInstancedCount;

	public static int MaxInstancedCount_2;

	public static int MaxInstancedCount_4;

	public static readonly string DefaultMainCamera;

	public static readonly string DefaultUICamera;

	public static readonly string GlobalMainCameraFinal;

	public static readonly string GlobalMainCameraOpaque;

	public static readonly string GlobalCameraDepth;

	private static readonly Dictionary<CameraType, string> CameraNameDefine;

	private static readonly Dictionary<RenderPassEvent, string> PassEventNameDefine;

	public static readonly string ToneShaderTitle;

	public static readonly string UberPostShader;

	public static readonly string BoxBlurShader;

	public static readonly string DualKawaseBlurShader;

	public static readonly string DualGaussianBlurShader;

	public static readonly string LODGaussianBlurShader;

	public static readonly string BokenBlurShader;

	public static readonly string RadialBlurShader;

	public static readonly string BrightnessFilterShader;

	public static readonly string SharpenShader;

	public static readonly string SnowflakeScreenShader;

	public static readonly string FaultsignalShader;

	public static readonly string ImageretentionShader;

	public static readonly string SigmoidBlendShader;

	public static readonly string BlendModeShader;

	public static readonly string FocusFilterShader;

	public static readonly string CrackVolumeShader;

	public static readonly string CurtainInstancingShader;

	public static readonly string ProceduralSkyboxShader;

	public static readonly string InstancedMapGridShader;

	public static readonly string UnityBloomGaussianBlurShader;

	public static readonly string DOFGaussian;

	public static readonly string DOFBoken;

	public static readonly string SimpleCharacterShaderTitle;

	public static readonly string PlanarLightMode;

	public static readonly string ToneShadingLightMode;

	public static readonly string ToneShadingCharacterMode;

	public static readonly string ToneShadingDepthOnlyMode;

	public static readonly string ToneShadingHairMode;

	public static readonly string ToneShadingOutlineMode;

	public static readonly string ToneShadingShapeMode;

	public static readonly string ToneShadingEyebrowMode;

	public static readonly string CharacterPlanarShadowMode;

	public static readonly string NPCPlanarShadowMode;

	public static readonly string ToneShadingReflectionMode;

	public static readonly string UniversalForwardMode;

	public static readonly string UniversalForwardOnlyMode;

	public static readonly string LightweightForwardMode;

	public static readonly string SRPDefaultUnlitMode;

	public static readonly string Weather;

	public static readonly string CustomSortingByTag;

	public static readonly string Vegetation;

	public static readonly string SceneViewBake;

	public static readonly string PrePlanarShadow;

	public static readonly string ScreenSpaceShadow;

	public static readonly string BlurVolumeKey;

	public static readonly string BloomVolumeKey;

	public static readonly string VignetteVolumeKey;

	public static readonly string DepthOfFieldVolume;

	public static readonly string DepthOfFieldUnityVolume;

	public static readonly string RadialBlurVolume;

	public static readonly string FogVolume;

	public static readonly string RoomViewVolume;

	public static readonly string ColorAdjustmentsVolume;

	public static readonly string ColorCurvesVolume;

	public static readonly string LiftGammaGainVolume;

	public static readonly string ColorBalanceVolume;

	public static readonly string CrackVolume;

	public static readonly string FXAAVolume;

	public static readonly string RGBSplit;

	public static readonly string BlackWhiteVolume;

	public static readonly string NegativeVolume;

	public static readonly string SharpenVolume;

	public static readonly string SnowflakeScreenVolume;

	public static readonly string FaultsignalVolume;

	public static readonly string ImageretentionVolume;

	public static readonly string UseRGBMKey;

	public static readonly string ToneInstanced;

	public static readonly string ToneIndirect;

	public static readonly string VegetationAdjustEditor;

	public static readonly string ShaderLODLow;

	public static readonly string ShaderLODMedium;

	public static readonly string MaxAddLightCount;

	public static readonly string MaxVegetationAddLightCount;

	public static readonly string AddtionalLightEnabled;

	public static readonly string ShadowMapEnabled;

	public static readonly string RasterfadeEnabled;

	public static readonly string PlanarShadowOff;

	public static readonly string StandardToneShading;

	public static readonly string ToneOutlineDistanceFadeDisable;

	public static readonly string DefaultRTName;

	private const string CelLightProfilingKey = "CelLightProfiling";

	private const string DrawLightProfilingKey = "DrawCelLightsProfiling";

	private const uint MaxCurveCount = 8u;

	private const uint MaxCelLight = 8u;

	private Vector4 defaultMainLightFwd = Vector4.zero;

	private Matrix4x4 defaultMainLightLocalToWorld = Matrix4x4.identity;

	private Vector4 defaulMainLightColor1 = Vector4.zero;

	private Vector4 defaulMainLightColor2 = Vector4.zero;

	private CelLight directionalLight;

	private List<CelLight> _lightStack = new List<CelLight>();

	private List<CelLight> additionalLights = new List<CelLight>();

	private Comparison<CelLight> lightSortComparison;

	private ProfilingSampler lightProfiling;

	private Vector4[] lightsColor1Arr;

	private Vector4[] lightsColor2Arr;

	private Vector4[] lightsPositionArr;

	private Vector4[] lightsAttenuationArr;

	private List<RenderTexture> rendertextureReferences = new List<RenderTexture>();

	private List<int> cmdRenderTextureReferences = new List<int>();

	private Dictionary<string, Shader> shaderMap = new Dictionary<string, Shader>();

	private Dictionary<string, Material> materials = new Dictionary<string, Material>();

	public static GameRender Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new GameRender();
			}
			return instance;
		}
	}

	public Vector3 WorldPlayerCenter
	{
		get
		{
			return mainPlayerCenter;
		}
		private set
		{
			mainPlayerCenter = value;
		}
	}

	public int AddLightCount => additionalLights.Count;

	public bool enableMainLight { get; set; }

	public bool HasMainLight => directionalLight != null;

	public event Action<float, float> UpdateEvent;

	private GameRender()
	{
	}

	public void Update(float deltaTime, float unscaledDeltaTime)
	{
		GameRenderThermal.Instance.CheckApTemperature();
		UpdateEvent?.Invoke(deltaTime, unscaledDeltaTime);
	}

	public static void Blit(Texture src, RenderTexture dest)
	{
		Graphics.Blit(src, dest);
	}

	public static void Blit(CommandBuffer cmd, int input, int output, Material mat = null, int pass = 0)
	{
		cmd.Blit(input, output, mat, pass);
	}

	public static void Blit(EffectContext context, Material mat = null, int pass = 0)
	{
		CommandBuffer cmd = context.cmd;
		Texture inputTex = context.inputTex;
		RenderTexture outputFirst = context.outputFirst;
		RenderTargetHandle inputHandle = context.inputHandle;
		RenderTargetHandle outputHandle = context.outputHandle;
		if (cmd != null)
		{
			if (inputTex != null)
			{
				if (outputFirst != null)
				{
					cmd.Blit(inputTex, outputFirst, mat, pass);
				}
				else
				{
					cmd.Blit(inputTex, outputHandle.Identifier(), mat, pass);
				}
			}
			else if (outputFirst != null)
			{
				cmd.Blit(inputHandle.Identifier(), outputFirst, mat, pass);
			}
			else
			{
				cmd.Blit(inputHandle.Identifier(), outputHandle.Identifier(), mat, pass);
			}
		}
		else if (inputTex != null && outputFirst != null)
		{
			Graphics.Blit(inputTex, outputFirst, mat, pass);
		}
	}

	public static void Blit(EffectContext context, int output, Material mat = null, int pass = 0)
	{
		CommandBuffer cmd = context.cmd;
		if (cmd != null)
		{
			Texture inputTex = context.inputTex;
			RenderTargetHandle inputHandle = context.inputHandle;
			if (inputTex != null)
			{
				cmd.Blit(inputTex, output, mat, pass);
			}
			else
			{
				cmd.Blit(inputHandle.Identifier(), output, mat, pass);
			}
		}
	}

	public static void Blit(CommandBuffer cmd, int input, RenderTexture output, RenderTargetHandle? outputHandle, Material mat = null, int pass = 0)
	{
		if (cmd != null)
		{
			if (output != null)
			{
				cmd.Blit(input, output, mat, pass);
			}
			else if (outputHandle.HasValue)
			{
				cmd.Blit(input, outputHandle.Value.Identifier(), mat, pass);
			}
		}
	}

	public static T ConvertParam<T>(object[] args, int index)
	{
		if (args == null || args.Length <= index)
		{
			return default;
		}
		return (T)args[index];
	}

	public static void SetKeyward(Material mat, string key, bool enable)
	{
		if (!(mat == null))
		{
			if (enable)
			{
				mat.EnableKeyword(key);
			}
			else
			{
				mat.DisableKeyword(key);
			}
		}
	}

	public static void SetKeyward(string key, bool enable)
	{
		if (enable)
		{
			Shader.EnableKeyword(key);
		}
		else
		{
			Shader.DisableKeyword(key);
		}
	}

	public static void SetToneOutlineDistanceFadeDisable(bool enabled)
	{
		Shader.SetGlobalInt(ToneOutlineDistanceFadeDisable, enabled ? 1 : 0);
	}

	public static T GetOrAddComponent<T>(GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public static Action TryFindMaterialsByRenderer(Renderer[] renderer, List<Material> mats, string title = null)
	{
		return TryFindMaterialsByRenderer(renderer, mats, title, null);
	}

	public static Action TryFindMaterialsByRenderer(Renderer[] renderer, List<Material> mats, string title, IMaterialSourceProvider materialSourceProvider)
	{
		if (renderer == null || renderer.Length < 1 || mats == null)
		{
			return null;
		}
		bool flag = false;
		if (mats.Count < 1)
		{
			flag = FindMaterialsByRenderer(renderer, mats, title, materialSourceProvider);
		}
		if (flag)
		{
			List<Material> ownedMaterials = mats;
			return () =>
			{
				for (int i = 0; i < ownedMaterials.Count; i++)
				{
					DestroyUnityObject(ownedMaterials.get_Item(i));
				}
				ownedMaterials = null;
			};
		}
		return null;
	}

	public static Action TryFindMaterialsMapByRenderer(GameObject root, Renderer[] renderer, Dictionary<int, HashSet<Material>> matsMap, string title = null)
	{
		if (renderer == null || renderer.Length < 1 || matsMap == null)
		{
			return null;
		}
		bool flag = false;
		if (matsMap.Count < 1)
		{
			IMaterialSourceProvider materialSourceProvider = ((root != null) ? root.GetComponent<IMaterialSourceProvider>() : null);
			flag = FindMaterialsMapByRenderer(renderer, matsMap, title, materialSourceProvider);
		}
		if (flag)
		{
			Dictionary<int, HashSet<Material>> ownedMaterialMap = matsMap;
			return () =>
			{
				foreach (KeyValuePair<int, HashSet<Material>> item in ownedMaterialMap)
				{
					foreach (Material item2 in item.Value)
					{
						DestroyUnityObject(item2);
					}
				}
				ownedMaterialMap = null;
			};
		}
		return null;
	}

	public static bool FindMaterialsByRenderer(Renderer[] renderer, List<Material> mats, string title = null)
	{
		return FindMaterialsByRenderer(renderer, mats, title, null);
	}

	public static bool FindMaterialsByRenderer(Renderer[] renderer, List<Material> mats, string title, IMaterialSourceProvider materialSourceProvider)
	{
		mats.Clear();
		bool result = false;
		bool isPlaying = Application.isPlaying;
		foreach (Renderer renderer2 in renderer)
		{
			if (renderer2 == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer2.sharedMaterials;
			if (sharedMaterials == null || sharedMaterials.Length < 1)
			{
				continue;
			}
			Material[] array = null;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (material == null || material.shader == null || (!string.IsNullOrEmpty(title) && !material.shader.name.StartsWith(title)))
				{
					continue;
				}
				if (isPlaying)
				{
					if (array == null)
					{
						array = GetRendererRuntimeMaterials(renderer2, sharedMaterials, materialSourceProvider);
					}
					Material item = array[j];
					if (!mats.Contains(item))
					{
						mats.Add(item);
					}
					result = true;
				}
				else if (!mats.Contains(material))
				{
					mats.Add(material);
				}
			}
		}
		return result;
	}

	public static bool FindMaterialsMapByRenderer(Renderer[] rendererArr, Dictionary<int, HashSet<Material>> matMap, string title = null)
	{
		return FindMaterialsMapByRenderer(rendererArr, matMap, title, null);
	}

	public static bool FindMaterialsMapByRenderer(Renderer[] rendererArr, Dictionary<int, HashSet<Material>> matMap, string title, IMaterialSourceProvider materialSourceProvider)
	{
		matMap.Clear();
		bool isPlaying = Application.isPlaying;
		foreach (Renderer renderer in rendererArr)
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			int num = sharedMaterials.Length;
			Material[] array = null;
			for (int j = 0; j < num; j++)
			{
				Material material = sharedMaterials[j];
				if (material == null || material.shader == null || (!string.IsNullOrEmpty(title) && !material.shader.name.StartsWith(title)))
				{
					continue;
				}
				int instanceID = material.GetInstanceID();
				int key = materialSourceProvider?.GetSourceMaterialId(instanceID) ?? instanceID;
				if (!matMap.TryGetValue(key, out var value))
				{
					value = new HashSet<Material>();
					matMap.TryAdd(key, value);
				}
				if (isPlaying)
				{
					if (array == null)
					{
						array = GetRendererRuntimeMaterials(renderer, sharedMaterials, materialSourceProvider);
					}
					Material item = array[j];
					value.Add(item);
				}
				else
				{
					value.Add(material);
				}
			}
		}
		return isPlaying;
	}

	private static Material[] GetRendererRuntimeMaterials(Renderer renderer, Material[] sharedMaterials, IMaterialSourceProvider materialSourceProvider)
	{
		Material[] array = renderer.materials;
		if (materialSourceProvider == null)
		{
			return array;
		}
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material material = sharedMaterials[i];
			if (!(material == null))
			{
				int instanceID = material.GetInstanceID();
				int sourceMaterialId = materialSourceProvider.GetSourceMaterialId(instanceID);
				materialSourceProvider.RecordMaterialSource(array[i].GetInstanceID(), sourceMaterialId);
			}
		}
		return array;
	}

	public void SetWorldPlayerCenter(Vector3 center)
	{
		WorldPlayerCenter = center;
		GameRenderLOD.Instance.UpdateAdaptiveShadowDistance(center);
	}

	static GameRender()
	{
		MaxInstancedCount = 500;
		MaxInstancedCount_2 = 1000;
		MaxInstancedCount_4 = 2000;
		DefaultMainCamera = "MainCamera";
		DefaultUICamera = "UICamera";
		GlobalMainCameraFinal = "_MainCameraFinalColor";
		GlobalMainCameraOpaque = "_MainCameraOpaqueColor";
		GlobalCameraDepth = "_CameraDepthTexture";
		CameraNameDefine = new Dictionary<CameraType, string>
		{
			{
				CameraType.MainCamera,
				CameraType.MainCamera.ToString()
			},
			{
				CameraType.UICamera,
				CameraType.UICamera.ToString()
			}
		};
		PassEventNameDefine = new Dictionary<RenderPassEvent, string>
		{
			{
				RenderPassEvent.BeforeRendering,
				RenderPassEvent.BeforeRendering.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingShadows,
				RenderPassEvent.BeforeRenderingShadows.ToString()
			},
			{
				RenderPassEvent.AfterRenderingShadows,
				RenderPassEvent.AfterRenderingShadows.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingPrePasses,
				RenderPassEvent.BeforeRenderingPrePasses.ToString()
			},
			{
				RenderPassEvent.AfterRenderingPrePasses,
				RenderPassEvent.AfterRenderingPrePasses.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingGbuffer,
				RenderPassEvent.BeforeRenderingGbuffer.ToString()
			},
			{
				RenderPassEvent.AfterRenderingGbuffer,
				RenderPassEvent.AfterRenderingGbuffer.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingDeferredLights,
				RenderPassEvent.BeforeRenderingDeferredLights.ToString()
			},
			{
				RenderPassEvent.AfterRenderingDeferredLights,
				RenderPassEvent.AfterRenderingDeferredLights.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingOpaques,
				RenderPassEvent.BeforeRenderingOpaques.ToString()
			},
			{
				RenderPassEvent.AfterRenderingOpaques,
				RenderPassEvent.AfterRenderingOpaques.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingSkybox,
				RenderPassEvent.BeforeRenderingSkybox.ToString()
			},
			{
				RenderPassEvent.AfterRenderingSkybox,
				RenderPassEvent.AfterRenderingSkybox.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingTransparents,
				RenderPassEvent.BeforeRenderingTransparents.ToString()
			},
			{
				RenderPassEvent.AfterRenderingTransparents,
				RenderPassEvent.AfterRenderingTransparents.ToString()
			},
			{
				RenderPassEvent.BeforeRenderingPostProcessing,
				RenderPassEvent.BeforeRenderingPostProcessing.ToString()
			},
			{
				RenderPassEvent.AfterRenderingPostProcessing,
				RenderPassEvent.AfterRenderingPostProcessing.ToString()
			},
			{
				RenderPassEvent.AfterRendering,
				RenderPassEvent.AfterRendering.ToString()
			}
		};
		ToneShaderTitle = "IQIRendering/CelToneShading";
		UberPostShader = "IQIRendering/UberPostCombine";
		BoxBlurShader = "IQIRendering/Blur/BoxBlur";
		DualKawaseBlurShader = "IQIRendering/Blur/DualKawaseBlur";
		DualGaussianBlurShader = "IQIRendering/Blur/DualGaussianBlur";
		LODGaussianBlurShader = "IQIRendering/Blur/LODGaussianBlur";
		BokenBlurShader = "IQIRendering/Blur/BokenBlur";
		RadialBlurShader = "IQIRendering/Blur/RadialBlur";
		BrightnessFilterShader = "IQIRendering/BrightnessFilter";
		SharpenShader = "IQIRendering/Sharpen";
		SnowflakeScreenShader = "IQIRendering/SnowflakeScreen";
		FaultsignalShader = "IQIRendering/Faultsignal";
		ImageretentionShader = "IQIRendering/Imageretention";
		SigmoidBlendShader = "IQIRendering/SigmoidBlend";
		BlendModeShader = "IQIRendering/BlendMode";
		FocusFilterShader = "IQIRendering/FocusFilter";
		CrackVolumeShader = "IQIRendering/Crack";
		CurtainInstancingShader = "IQIRendering/Weather/Curtain Instancing";
		ProceduralSkyboxShader = "IQIRendering/Weather/ProceduralSkybox";
		InstancedMapGridShader = "IQIRendering/InstancedObjects/MapGrid";
		UnityBloomGaussianBlurShader = "IQIRendering/Blur/UnityBloomGaussianBlur";
		DOFGaussian = "IQIRendering/GaussianDepthOfField";
		DOFBoken = "IQIRendering/BokehDepthOfField";
		SimpleCharacterShaderTitle = "IQIRendering/CelToneShading/Character_NPC";
		PlanarLightMode = "PlanarShadow";
		ToneShadingLightMode = "ToneShading";
		ToneShadingCharacterMode = "ToneCharacter";
		ToneShadingDepthOnlyMode = "ToneShadingDepthOnly";
		ToneShadingHairMode = "ToneShadingHair";
		ToneShadingOutlineMode = "ToneShadingOutline";
		ToneShadingShapeMode = "ToneShadingShape";
		ToneShadingEyebrowMode = "ToneShadingEyebrow";
		CharacterPlanarShadowMode = "CharacterPlanarShadow";
		NPCPlanarShadowMode = "NPCPlanarShadow";
		ToneShadingReflectionMode = "ToneShadingReflection";
		UniversalForwardMode = "UniversalForward";
		UniversalForwardOnlyMode = "UniversalForwardOnly";
		LightweightForwardMode = "LightweightForward";
		SRPDefaultUnlitMode = "SRPDefaultUnlit";
		Weather = "Weather";
		CustomSortingByTag = "CustomSortingByTag";
		Vegetation = "Vegetation";
		SceneViewBake = "SceneViewBake";
		PrePlanarShadow = "PrePlanarShadow";
		ScreenSpaceShadow = "ScreenSpaceShadow";
		BlurVolumeKey = "BlurVolume";
		BloomVolumeKey = "BloomVolume";
		VignetteVolumeKey = "VignetteVolume";
		DepthOfFieldVolume = "DepthOfFieldVolume";
		DepthOfFieldUnityVolume = "DepthOfFieldUnityVolume";
		RadialBlurVolume = "RadialBlurVolume";
		FogVolume = "FogVolume";
		RoomViewVolume = "RoomViewVolume";
		ColorAdjustmentsVolume = "ColorAdjustmentsVolume";
		ColorCurvesVolume = "ColorCurvesVolume";
		LiftGammaGainVolume = "LiftGammaGainVolume";
		ColorBalanceVolume = "ColorBalanceVolume";
		CrackVolume = "CrackVolume";
		FXAAVolume = "FXAAVolume";
		RGBSplit = "RGBSplitVolume";
		BlackWhiteVolume = "BlackWhiteVolume";
		NegativeVolume = "NegativeVolume";
		SharpenVolume = "SharpenVolume";
		SnowflakeScreenVolume = "SnowflakeScreenVolume";
		FaultsignalVolume = "FaultsignalVolume";
		ImageretentionVolume = "ImageretentionVolume";
		UseRGBMKey = "_USE_RGBM";
		ToneInstanced = "_IQI_TONE_INSTANCED_ON";
		ToneIndirect = "_IQI_TONE_INDIRECT_ON";
		VegetationAdjustEditor = "_IQI_VEGETATION_ADJUST_EDITOR";
		ShaderLODLow = "_IQI_SHADER_LOD_LOW";
		ShaderLODMedium = "_IQI_SHADER_LOD_MEDIUM";
		MaxAddLightCount = "_MaxAddtionalLightCount";
		MaxVegetationAddLightCount = "_MaxVegetationAddLightCount";
		AddtionalLightEnabled = "_IQI_ADDLIGHTS";
		ShadowMapEnabled = "_IQI_SHADOWMAP";
		RasterfadeEnabled = "_RASTERFADE_ON";
		PlanarShadowOff = "_PLANAR_SHADOW_OFF";
		StandardToneShading = "_TONESHADING_STANDARD_ON";
		ToneOutlineDistanceFadeDisable = "_ToneOutlineDistanceFadeDisable";
		DefaultRTName = "DefaultTemporaryRT";
	}

	public static string GetCaptureCameraKey(CameraType type, RenderPassEvent _event)
	{
		return CameraNameDefine.get_Item(type) + ":" + PassEventNameDefine.get_Item(_event);
	}

	public static string GetCaptureCameraKey(string camera, RenderPassEvent _event)
	{
		return camera + ":" + PassEventNameDefine.get_Item(_event);
	}

	public static bool CameraTagEqual(string tag, ref CameraData cameraData)
	{
		return cameraData.camera?.CompareTag(tag) ?? false;
	}

	public static bool CameraTagsEqual(string[] tags, ref CameraData cameraData)
	{
		Camera camera = cameraData.camera;
		if (camera == null)
		{
			return false;
		}
		foreach (string tag in tags)
		{
			if (camera.CompareTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CameraTagsEqual(List<string> tags, ref CameraData cameraData)
	{
		Camera camera = cameraData.camera;
		if (camera == null)
		{
			return false;
		}
		foreach (string tag in tags)
		{
			if (camera.CompareTag(tag))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CameraTagOrSceneCamera(string tag, CameraData cameraData)
	{
		return CameraTagEqual(tag, ref cameraData);
	}

	public static bool CameraTagsOrSceneCamera(string[] tags, CameraData cameraData)
	{
		return CameraTagsEqual(tags, ref cameraData);
	}

	public static bool CameraTagsOrSceneCamera(List<string> tags, CameraData cameraData)
	{
		return CameraTagsEqual(tags, ref cameraData);
	}

	public static bool IsShaderTitleStartWith(string title, Shader shader)
	{
		return shader.name.StartsWith(title);
	}

	public static void RenderingUnit(EffectContext data)
	{
		switch (data.type)
		{
		case ShaderEffectType.BoxBlur:
			Blur.BoxBlur(data);
			break;
		case ShaderEffectType.DualKawaseBlur:
			Blur.DualKawaseBlur(data);
			break;
		case ShaderEffectType.DualGaussianBlur:
			Blur.DualGaussianBlur(data);
			break;
		case ShaderEffectType.LODGaussianBlur:
			Blur.LODGaussianBlur(data);
			break;
		case ShaderEffectType.BokenBlur:
			Blur.BokenBlur(data);
			break;
		case ShaderEffectType.RadialBlur:
			Blur.RadialBlur(data);
			break;
		case ShaderEffectType.BrightnessFilter:
			Filter.BrightnessFilter(data);
			break;
		case ShaderEffectType.Sharpen:
			Filter.Sharpen(data);
			break;
		case ShaderEffectType.SnowflakeScreen:
			Filter.SnowflakeScreen(data);
			break;
		case ShaderEffectType.Faultsignal:
			Filter.Faultsignal(data);
			break;
		case ShaderEffectType.Imageretention:
			Filter.Imageretention(data);
			break;
		case ShaderEffectType.SigmoidBlend:
			Common.SigmoidBlend(data);
			break;
		case ShaderEffectType.BlendMode:
			Common.BlendMode(data);
			break;
		case ShaderEffectType.FocusFilter:
			Filter.FocusFilter(data);
			break;
		case ShaderEffectType.UnityBloomGaussianBlur:
			Blur.UnityBloomGaussianBlur(data);
			break;
		default:
			Debug.LogError($"当前渲染效果不存在或未定义：{data.type}");
			break;
		}
	}

	public void CreateLight()
	{
		CelLightShaderConstant.CelMainLightForwardProperty = Shader.PropertyToID(ShaderKeywords.CelMainLightForward);
		CelLightShaderConstant.CelMainLightLocalToWorldProperty = Shader.PropertyToID(ShaderKeywords.CelMainLightLocalToWorld);
		CelLightShaderConstant.CelMainLightColor1Property = Shader.PropertyToID(ShaderKeywords.CelMainLightColor1);
		CelLightShaderConstant.CelMainLightColor2Property = Shader.PropertyToID(ShaderKeywords.CelMainLightColor2);
		CelLightShaderConstant.CelLightCountProperty = Shader.PropertyToID(ShaderKeywords.CelLightCount);
		CelLightShaderConstant.CelLightsPositionProperty = Shader.PropertyToID(ShaderKeywords.CelLightsPosition);
		CelLightShaderConstant.CelLightsColor1Property = Shader.PropertyToID(ShaderKeywords.CelLightsColor1);
		CelLightShaderConstant.CelLightsColor2Property = Shader.PropertyToID(ShaderKeywords.CelLightsColor2);
		CelLightShaderConstant.CelLightsAttenuationProperty = Shader.PropertyToID(ShaderKeywords.CelLightsAttenuation);
		lightProfiling = new ProfilingSampler("CelLightProfiling");
		lightSortComparison = LightSort;
		CreateArr();
	}

	private void CreateArr()
	{
		lightsColor1Arr = new Vector4[8];
		lightsColor2Arr = new Vector4[8];
		lightsPositionArr = new Vector4[8];
		lightsAttenuationArr = new Vector4[8];
	}

	public void AddLight(CelLight light)
	{
		if (light.type == CelLight.LightType.Directional)
		{
			AddMainLight(light);
		}
		else if (GameRenderLOD.Instance.GetState(FeatureStateType.CelAddLight) && !additionalLights.Contains(light))
		{
			additionalLights.Add(light);
			GameRenderLOD.Instance.SetAddtionalLightKeywords(forcelyClose: false);
		}
	}

	public CelLight GetMainLight()
	{
		return directionalLight;
	}

	public void RemoveLight(CelLight light)
	{
		if (light.type == CelLight.LightType.Directional)
		{
			RemoveMainLight(light);
			return;
		}
		int num = additionalLights.IndexOf(light);
		if (num >= 0)
		{
			ClearLightData(num);
			additionalLights.Remove(light);
			if (additionalLights.Count < 1)
			{
				ClearAdditionalLightData();
			}
			GameRenderLOD.Instance.SetAddtionalLightKeywords(additionalLights.Count < 1);
		}
	}

	public void RefreshLight(CelLight light)
	{
		if (_lightStack.Contains(light))
		{
			_lightStack.Remove(light);
		}
		if (additionalLights.Contains(light))
		{
			additionalLights.Remove(light);
		}
		AddLight(light);
		int num = _lightStack.Count - 1;
		while (num >= 0)
		{
			directionalLight = _lightStack.get_Item(num);
			if (directionalLight == null)
			{
				_lightStack.RemoveAt(num);
				num--;
				continue;
			}
			break;
		}
	}

	private void ClearLightData(int index)
	{
		if ((long)index < 8L)
		{
			lightsColor1Arr[index] = Vector4.zero;
			lightsColor2Arr[index] = Vector4.zero;
			lightsPositionArr[index] = Vector4.zero;
			lightsAttenuationArr[index] = Vector4.zero;
		}
	}

	private void PrepareDirectinoalLight()
	{
		if (directionalLight == null)
		{
			if (enableMainLight)
			{
				Debug.LogError("没有主光源");
			}
			return;
		}
		Vector3 forward = directionalLight.transform.forward;
		defaultMainLightFwd = new Vector4(forward.x, forward.y, forward.z, directionalLight.intensity);
		defaultMainLightLocalToWorld = directionalLight.transform.localToWorldMatrix;
		Color directionalColor = directionalLight.directionalColor;
		Color directionalColor2 = directionalLight.directionalColor;
		defaulMainLightColor1 = new Vector4(directionalColor.r, directionalColor.g, directionalColor.b, 0f);
		defaulMainLightColor2 = new Vector4(directionalColor2.r, directionalColor2.g, directionalColor2.b, 0f);
	}

	private void PrepareAddtionalLight()
	{
		if (lightSortComparison == null)
		{
			lightSortComparison = LightSort;
		}
		additionalLights.Sort(lightSortComparison);
		for (int i = 0; (long)i < 8L && additionalLights.Count > i; i++)
		{
			CelLight light = additionalLights.get_Item(i);
			CelLightDatas lightDatas = GetLightDatas(light);
			int num = i;
			lightsColor1Arr[num] = lightDatas.color1;
			lightsColor2Arr[num] = lightDatas.color2;
			lightsPositionArr[num] = lightDatas.position;
			lightsAttenuationArr[num] = lightDatas.attenuation;
		}
	}

	private int LightSort(CelLight l, CelLight r)
	{
		if ((object)l == r)
		{
			return 0;
		}
		if (l == null)
		{
			return 1;
		}
		if (r == null)
		{
			return -1;
		}
		Vector3 vector = l.transform.position - instance.WorldPlayerCenter;
		Vector3 vector2 = r.transform.position - instance.WorldPlayerCenter;
		return vector.sqrMagnitude.CompareTo(vector2.sqrMagnitude);
	}

	private void ClearMainLightData()
	{
		Shader.SetGlobalInt(CelLightShaderConstant.CelLightCountProperty, 0);
		Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightForwardProperty, Vector4.zero);
		Shader.SetGlobalMatrix(CelLightShaderConstant.CelMainLightLocalToWorldProperty, Matrix4x4.identity);
		Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightColor1Property, Vector4.zero);
		Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightColor2Property, Vector4.zero);
	}

	private void ClearAdditionalLightData()
	{
		Shader.SetGlobalInt(CelLightShaderConstant.CelLightCountProperty, 0);
		for (int i = 0; (long)i < 8L; i++)
		{
			lightsColor1Arr[i] = Vector4.zero;
			lightsColor2Arr[i] = Vector4.zero;
			lightsPositionArr[i] = Vector4.zero;
			lightsAttenuationArr[i] = Vector4.zero;
		}
		Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsPositionProperty, lightsPositionArr);
		Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsColor1Property, lightsColor1Arr);
		Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsColor2Property, lightsColor2Arr);
		Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsAttenuationProperty, lightsAttenuationArr);
	}

	private CelLightDatas GetLightDatas(CelLight light)
	{
		if (light == null)
		{
			return default;
		}
		bool flag = light.type == CelLight.LightType.Point;
		Vector3 vector = (flag ? light.transform.position : light.transform.forward);
		return new CelLightDatas
		{
			color1 = light.color.Evaluate(0f),
			color2 = light.color.Evaluate(1f),
			position = new Vector4(vector.x, vector.y, vector.z, flag ? 1 : 0),
			attenuation = GetLightDistanceAttenuation(light.range, light.intensity, light.smoothRange)
		};
	}

	public void SetupLights(CommandBuffer cmd)
	{
		using (new ProfilingScope(null, lightProfiling))
		{
			PrepareDirectinoalLight();
			Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightForwardProperty, defaultMainLightFwd);
			Shader.SetGlobalMatrix(CelLightShaderConstant.CelMainLightLocalToWorldProperty, defaultMainLightLocalToWorld);
			Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightColor1Property, defaulMainLightColor1);
			Shader.SetGlobalVector(CelLightShaderConstant.CelMainLightColor2Property, defaulMainLightColor2);
			if (lightsColor1Arr == null || lightsColor1Arr.Length < 1)
			{
				CreateArr();
			}
			PrepareAddtionalLight();
			int num = Mathf.Min(additionalLights.Count, 8);
			if (num >= 1)
			{
				Shader.SetGlobalInt(CelLightShaderConstant.CelLightCountProperty, num);
				Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsPositionProperty, lightsPositionArr);
				Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsColor1Property, lightsColor1Arr);
				Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsColor2Property, lightsColor2Arr);
				Shader.SetGlobalVectorArray(CelLightShaderConstant.CelLightsAttenuationProperty, lightsAttenuationArr);
			}
		}
	}

	private Vector4 GetLightDistanceAttenuation(float range, float intensity, Vector2 smoothRange)
	{
		return new Vector4(range, intensity, smoothRange.x, smoothRange.y);
	}

	public void DrawCelLight(CommandBuffer cmd, Shader shader, Mesh defaultMesh, float alpha)
	{
		_ = additionalLights.Count;
		_ = 1;
	}

	public void AddMainLight(CelLight light)
	{
		if (!(light == null))
		{
			directionalLight = light;
			_lightStack.Remove(light);
			_lightStack.Add(light);
		}
	}

	public void RemoveMainLight(CelLight light)
	{
		if (!(light == null))
		{
			_lightStack.Remove(light);
			if (_lightStack.Count > 0)
			{
				directionalLight = _lightStack.get_Item(_lightStack.Count - 1);
				return;
			}
			directionalLight = null;
			ClearMainLightData();
		}
	}

	public void SetGlobalShader(string name, Shader shader)
	{
		if (!(shader == null))
		{
			shaderMap.set_Item(name, shader);
		}
	}

	public static bool IsUnityNull(object obj)
	{
		if (obj != null)
		{
			if (obj is UnityEngine.Object)
			{
				return (UnityEngine.Object)obj == null;
			}
			return false;
		}
		return true;
	}

	public static void DestroyUnityObject(UnityEngine.Object obj)
	{
		if (!IsUnityNull(obj))
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	private static bool ToleranceCheck(int w1, int h1, int w2, int h2, float tolerance)
	{
		if (w1 == 0 || h1 == 0)
		{
			return false;
		}
		float num = (float)Mathf.Abs(w2 - w1) / (float)w1;
		float num2 = (float)Mathf.Abs(h2 - h1) / (float)h1;
		if (num <= tolerance)
		{
			return num2 <= tolerance;
		}
		return false;
	}

	public void ReSizeTemporaryRT(ref RenderTexture rt, int w, int h, float tolerance = 0f)
	{
		if (!IsUnityNull(rt) && !ToleranceCheck(rt.width, rt.height, w, h, tolerance))
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
		}
	}

	public static RenderTexture ResizeRT(RenderTexture rt, int w, int h, string name, float tolerance = 0f, RenderTextureFormat format = RenderTextureFormat.ARGB32)
	{
		bool flag = IsUnityNull(rt);
		int num = ((!flag) ? rt.width : 0);
		int num2 = ((!flag) ? rt.height : 0);
		if ((num == w && num2 == h) || ToleranceCheck(num, num2, w, h, tolerance))
		{
			return rt;
		}
		if (!flag)
		{
			if (rt.IsCreated())
			{
				rt.Release();
			}
			DestroyUnityObject(rt);
			rt = null;
		}
		rt = new RenderTexture(w, h, 0, format);
		rt.Create();
		rt.name = name;
		return rt;
	}

	public static void ReleaseRT(RenderTexture rt)
	{
		if (!IsUnityNull(rt))
		{
			if (rt.IsCreated())
			{
				rt.Release();
			}
			DestroyUnityObject(rt);
		}
	}

	public RenderTexture GetTemporaryRT(int w, int h, string name, FilterMode mode = FilterMode.Bilinear, RenderTextureFormat format = RenderTextureFormat.ARGB32)
	{
		if (w <= 0 || h <= 0)
		{
			return null;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(w, h, 0, format);
		if (string.IsNullOrEmpty(name))
		{
			name = DefaultRTName;
		}
		temporary.name = name;
		temporary.filterMode = mode;
		rendertextureReferences.Add(temporary);
		return temporary;
	}

	public RenderTexture GetTemporaryRT(string name, RenderTextureDescriptor desc, FilterMode mode = FilterMode.Bilinear)
	{
		if (desc.width <= 0 || desc.height <= 0)
		{
			return null;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		if (string.IsNullOrEmpty(name))
		{
			name = DefaultRTName;
		}
		temporary.name = name;
		temporary.filterMode = mode;
		rendertextureReferences.Add(temporary);
		return temporary;
	}

	public int GetTemporaryRT(CommandBuffer cmd, string name, RenderTextureDescriptor descriptor)
	{
		int id = Shader.PropertyToID(name);
		return GetTemporaryRT(cmd, id, descriptor);
	}

	public int GetTemporaryRT(CommandBuffer cmd, int id, RenderTextureDescriptor descriptor)
	{
		if (cmdRenderTextureReferences.Contains(id))
		{
			return 0;
		}
		cmd.GetTemporaryRT(id, descriptor, FilterMode.Bilinear);
		cmdRenderTextureReferences.Add(id);
		return id;
	}

	public void ReleaseTemporaryRT(RenderTexture rt)
	{
		if (!(rt == null))
		{
			if (rendertextureReferences.Contains(rt))
			{
				rendertextureReferences.Remove(rt);
			}
			RenderTexture.ReleaseTemporary(rt);
		}
	}

	public void ReleaseTemporaryRT(CommandBuffer cmd, int id)
	{
		if (cmdRenderTextureReferences.Contains(id))
		{
			cmd.ReleaseTemporaryRT(id);
			cmdRenderTextureReferences.Remove(id);
		}
	}

	public void RelaseAllTemporaryRT()
	{
		foreach (RenderTexture rendertextureReference in rendertextureReferences)
		{
			RenderTexture.ReleaseTemporary(rendertextureReference);
		}
		rendertextureReferences.Clear();
	}

	public Shader FindShader(string path)
	{
		if (shaderMap.TryGetValue(path, out var value))
		{
			return value;
		}
		if (value == null)
		{
			Debug.LogError("shader路径错误：" + path);
		}
		return value;
	}

	public Material GetMaterial(string path)
	{
		if (materials.TryGetValue(path, out var value) && !IsUnityNull(value))
		{
			return value;
		}
		materials.Remove(path);
		Shader shader = FindShader(path);
		if (shader == null)
		{
			return null;
		}
		value = new Material(shader);
		materials.set_Item(path, value);
		return value;
	}

	public void RemoveMaterial(string path)
	{
		if (materials.ContainsKey(path))
		{
			UnityEngine.Object.Destroy(materials.get_Item(path));
			materials.Remove(path);
		}
	}

	public void RemoveAllMaterial()
	{
		foreach (KeyValuePair<string, Material> material in materials)
		{
			UnityEngine.Object.Destroy(material.Value);
		}
		materials.Clear();
	}

	public static RenderTextureDescriptor GetSimpleCameraTargetDesc(RenderTextureDescriptor cameraDesc)
	{
		RenderTextureDescriptor result = cameraDesc;
		result.autoGenerateMips = false;
		result.mipCount = -1;
		result.depthBufferBits = 0;
		result.depthStencilFormat = GraphicsFormat.None;
		return result;
	}
}
