using UnityEngine;

namespace Lens.Gameplay.Managers;

public class MaterialPropId
{
	public static readonly int Color = Shader.PropertyToID("_Color");

	public static readonly int MainTex = Shader.PropertyToID("_MainTex");

	public static readonly int Metallic = Shader.PropertyToID("_Metallic");

	public static readonly int Glossiness = Shader.PropertyToID("_Glossiness");

	public static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	public static readonly int Alpha = Shader.PropertyToID("_Alpha");

	public static readonly int DepthOffset = Shader.PropertyToID("_DepthOffset");

	public static readonly int UseSelfScale = Shader.PropertyToID("_UseSelfScale");

	public static readonly int SelfScale = Shader.PropertyToID("_SelfScale");

	public static readonly int TimeOffset = Shader.PropertyToID("_TimeOffset");

	public static readonly int Height = Shader.PropertyToID("_Height");

	public static readonly int BaseMap_ST = Shader.PropertyToID("_BaseMap_ST");

	public static readonly int ExpressionColorMask = Shader.PropertyToID("_ExpressionColorMask");

	public static readonly int ExpressionMaskIntensity = Shader.PropertyToID("_ExpressionMaskIntensity");

	public static readonly int DiffuseColor = Shader.PropertyToID("_DiffuseColor");

	public static readonly int TotalEmissionIntensity = Shader.PropertyToID("_TotalEmissionIntensity");

	public static readonly int TotalEmissionColor = Shader.PropertyToID("_TotalEmissionColor");

	public static readonly int DiffuseMap = Shader.PropertyToID("_DiffuseMap");

	public static readonly int TotalEmissionTex = Shader.PropertyToID("_TotalEmissionTex");

	public static readonly int Fade = Shader.PropertyToID("_FADE");

	public static readonly int FadeOnMask = Shader.PropertyToID("_FadeOnMask");

	public static readonly int UseScripDir = Shader.PropertyToID("_UseScripDir");

	public static readonly int FadeClip = Shader.PropertyToID("_FadeClip");

	public static readonly int FadeControl = Shader.PropertyToID("_FadeControl");

	public static readonly int FXFadeControl = Shader.PropertyToID("_FXFadeControl");

	public static readonly int OutlineFadeAlphaLerp = Shader.PropertyToID("_OutlineFadeAlphaLerp");

	public static readonly int OutlineFadeAlpha = Shader.PropertyToID("_OutlineFadeAlpha");

	public static readonly int IsLockFadeEnable = Shader.PropertyToID("_IsLockFadeEnable");

	public static readonly int DissolveRange = Shader.PropertyToID("_DissolveRange");

	public static readonly int TexDissolveValue = Shader.PropertyToID("_TexDissolveValue");

	public static readonly int UvDissolveRange = Shader.PropertyToID("_UvDissolveRange");

	public static readonly int UvDissolveValue = Shader.PropertyToID("_UvDissolveValue");

	public static readonly int AlphaIntensity = Shader.PropertyToID("_AlphaIntensity");

	public static readonly int DissolveTex = Shader.PropertyToID("_DissolveTex");

	public static readonly int DissolveColor = Shader.PropertyToID("_DissolveColor");

	public static readonly int TexDissolveRange = Shader.PropertyToID("_TexDissolveRange");

	public static readonly int UvDissolveNoiseIntensity = Shader.PropertyToID("_UvDissolveNoiseIntensity");

	public static readonly int ForwardWS = Shader.PropertyToID("_ForwardWS");

	public static readonly int LeftWS = Shader.PropertyToID("_LeftWS");

	public static readonly int EyebrowScale = Shader.PropertyToID("_EyebrowScale");

	public static readonly int PlayerPosition = Shader.PropertyToID("_PlayerPosition");

	public static readonly int PlayerDirection = Shader.PropertyToID("_PlayerDirection");

	public static readonly int Ice = Shader.PropertyToID("_Ice");

	public static readonly int IceMap = Shader.PropertyToID("_IceMap");

	public static readonly int IceMapTiling = Shader.PropertyToID("_IceMapTiling");

	public static readonly int IceTint = Shader.PropertyToID("_IceTint");

	public static readonly int IceMatCap = Shader.PropertyToID("_IceMatCap");

	public static readonly int IceMatCapIntensity = Shader.PropertyToID("_IceMatCapIntensity");

	public static readonly int IceMatCapTint = Shader.PropertyToID("_IceMatCapTint");

	public static readonly int IceSurfaceIntensity = Shader.PropertyToID("_IceSurfaceIntensity");

	public static readonly int IceAlphaIntensity = Shader.PropertyToID("_IceAlphaInten");

	public static readonly int IceSurfaceColor = Shader.PropertyToID("_IceSurfaceColor");

	public static readonly int IceMaskACol = Shader.PropertyToID("_IceMaskACol");

	public static readonly int IceSurPower = Shader.PropertyToID("_IceSurPower");

	public static readonly int IceFresnelCol = Shader.PropertyToID("_IceFresnelCol");

	public static readonly int IceFresnelIntensity = Shader.PropertyToID("_IceFresnelIntensity");

	public static readonly int IceFresnelRange = Shader.PropertyToID("_IceFresnelRange");

	public static readonly int IceBumpScale = Shader.PropertyToID("_IceBumpScale");

	public static readonly int IceFade = Shader.PropertyToID("_IceFade");

	public static readonly int RimLightColor = Shader.PropertyToID("_RimLightColor");

	public static readonly int RimLightStrength = Shader.PropertyToID("_RimLightStrength");

	public static readonly int FresnelPow = Shader.PropertyToID("_FresnelPow");

	public static readonly int EffectOutlineCol = Shader.PropertyToID("_EffectOutlineCol");

	public static readonly int LerpEffectColor = Shader.PropertyToID("_LerpEffectColor");

	public static readonly int OutlineWidth = Shader.PropertyToID("_OutlineWidth");

	public static readonly int FadeAlpha = Shader.PropertyToID("_FadeAlpha");

	public static readonly int StencilRef = Shader.PropertyToID("_StencilRef");

	public static readonly int FaceStencilRef = Shader.PropertyToID("_FaceStencilRef");

	public static readonly int FaceStencilReadMask = Shader.PropertyToID("_FaceStencilReadMask");

	public static readonly int FaceStencilWriteMask = Shader.PropertyToID("_FaceStencilWritMask");

	public static readonly int HairStencilRef = Shader.PropertyToID("_HairStencilRef");

	public static readonly int HairWriteMask = Shader.PropertyToID("_HairWriteMask");

	public static readonly int StencilComp = Shader.PropertyToID("_StencilComp");

	public static readonly int StencilReadMask = Shader.PropertyToID("_StencilReadMask");

	public static readonly int StencilWriteMask = Shader.PropertyToID("_StencilWriteMask");

	public static readonly int QueueOffset = Shader.PropertyToID("_QueueOffset");

	public static readonly int CatchZOffset = Shader.PropertyToID("_CatchZOffset");

	public static readonly int Perspectcor = Shader.PropertyToID("_Perspectcor");

	public static readonly int FresnelPower = Shader.PropertyToID("_FresnelPower");

	public static readonly int FresnelScale = Shader.PropertyToID("_FresnelScale");

	public static readonly int FresnelColor = Shader.PropertyToID("_FresnelColor");

	public static readonly int FresnelMode = Shader.PropertyToID("_FresnelMode");

	public static readonly int SecondColor = Shader.PropertyToID("_SecondColor");

	public static readonly int HipsMatrix = Shader.PropertyToID("_HipsMatrix");

	public static readonly int GradientThreshold = Shader.PropertyToID("_GradientThreshold");

	public static readonly int GradientPower = Shader.PropertyToID("_GradientPower");

	public static readonly int MaskMap = Shader.PropertyToID("_MaskMap");

	public static readonly int MaskScale = Shader.PropertyToID("_MaskScale");

	public static readonly int GradientDir = Shader.PropertyToID("_GradientDir");

	public static readonly int FresnelSecondColor = Shader.PropertyToID("_FresnelSecondColor");

	public static readonly int FresnelGradientThreshold = Shader.PropertyToID("_FresnelGradientThreshold");

	public static readonly int FresnelGradientPower = Shader.PropertyToID("_FresnelGradientPower");

	public static readonly int EffectMultiColor = Shader.PropertyToID("_L_EffectMultiColor");

	public static readonly int EffectMultiColorEnable = Shader.PropertyToID("_EffectMultiColorEnable");

	public static readonly int EffectMultiColorAlphaValue = Shader.PropertyToID("_EffectMultiColorAlphaValue");

	public static readonly int TimelineSaturation = Shader.PropertyToID("_TimelineSaturation");

	public static readonly int TimelineContrast = Shader.PropertyToID("_TimelineContrast");

	public static readonly int TimelineBrightness = Shader.PropertyToID("_TimelineBrightness");

	public static readonly int U = Shader.PropertyToID("_U");

	public static readonly int V = Shader.PropertyToID("_V");

	public static readonly int InnerTex1 = Shader.PropertyToID("_InnerTex1");

	public static readonly int Layer1GradualColor1 = Shader.PropertyToID("_Layer1GradualColor1");

	public static readonly int Layer1GradualColor2 = Shader.PropertyToID("_Layer1GradualColor2");

	public static readonly int Hue = Shader.PropertyToID("_InnerTex1Hue");

	public static readonly int Saturation = Shader.PropertyToID("_InnerTex1Saturation");

	public static readonly int Value = Shader.PropertyToID("_InnerTex1Value");

	public static readonly int FlowColor = Shader.PropertyToID("_FlowColor");

	public static readonly int ScaleOffset = Shader.PropertyToID("_ScaleOffset");

	public static readonly int IsHarmony = Shader.PropertyToID("_IsHarmony");

	public static readonly int TintColor = Shader.PropertyToID("_TintColor");

	public static readonly int TintRange = Shader.PropertyToID("_TintRange");

	public static readonly int RimPower = Shader.PropertyToID("_RimPower");

	public static readonly int InnerScalePercentId = Shader.PropertyToID("_InnerScalePercent");

	public static readonly int AngleId = Shader.PropertyToID("_Angle");
}
