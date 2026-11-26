using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers;

public class EffectUtility
{
	public struct TimelineColorAdjustArgs
	{
		public float saturation;

		public float contrast;

		public float brightness;
	}

	public enum DissolveValueMode : byte
	{
		Character,
		ValueAndAlpha,
		ValueOnly
	}

	public struct DissolveArgs
	{
		public Texture tex;

		public Color color;

		public float texDissolveRange;

		public float uvDissolveRange;

		public float uvDissolveNoiseIntensity;
	}

	public struct EffectCommonArgs
	{
		public Color color;

		public float depthOffset;

		public float fresnelPower;

		public float fresnelScale;

		public Color fresnelColor;

		public int fresnelMode;
	}

	public enum EFadeOnType : byte
	{
		Fade,
		Dissolve,
		Outline
	}

	public struct GhostCommonArgs
	{
		public float gradientThreshold;

		public float gradientPower;

		public Texture maskMap;

		public float maskScale;

		public float fresnelPower;

		public float fresnelScale;

		public Color fresnelColor;

		public Color fresnelSecondColor;

		public float fresnelGradientThreshold;

		public float fresnelGradientPower;

		public float fresnelMode;

		public float gradientDir;
	}

	public struct GhostFrameArgs
	{
		public Color color;

		public Color secondColor;

		public Matrix4x4 hipsMatrix;

		public GhostCommonArgs common;
	}

	public struct MultiColorArgs
	{
		public Color color;
	}

	public struct OutlineAnimArgs
	{
		public Color outlineColor;

		public float lerpEffectColor;

		public float outlineWidth;

		public float fadeAlpha;

		public float outlineFadeAlphaLerp;

		public float outlineFadeAlpha;
	}

	public struct RimLightArgs(Color lightColor, float lightIntensity, float fresnelPower)
	{
		public Color lightColor = lightColor;

		public float lightIntensity = lightIntensity;

		public float fresnelPower = fresnelPower;
	}

	public struct CharacterStencilArgs
	{
		public int stencilRef;

		public int faceStencilRef;

		public int faceStencilReadMask;

		public int faceStencilWriteMask;

		public int hairStencilRef;

		public int hairWriteMask;

		public int stencilComp;

		public int stencilReadMask;

		public int stencilWriteMask;

		public int renderQueueBias;

		public float perspectcor;

		public bool setPerspectcor;

		public bool syncEyebrowStencilRef;
	}

	public struct EffectStencilArgs
	{
		public int stencilRef;

		public int stencilComp;

		public int renderQueueBias;
	}

	public struct EffectStencilRestoreArgs
	{
		public int stencilRef;

		public int stencilComp;

		public int renderQueue;
	}

	private const string RendererMaterialOwner = "EffectUtility";

	private static List<Material> m_MatTempList = new List<Material>();

	private static readonly MaterialPropertyBlock s_ParticlePropertyBlock = new MaterialPropertyBlock();

	private static readonly List<Material> s_SharedMaterialTempList = new List<Material>();

	private static readonly List<Material> s_WritableMaterialTempList = new List<Material>();

	public static void SetTimelineColorAdjust(Material mat, in TimelineColorAdjustArgs args)
	{
		mat.SetFloat(MaterialPropId.TimelineSaturation, args.saturation);
		mat.SetFloat(MaterialPropId.TimelineContrast, args.contrast);
		mat.SetFloat(MaterialPropId.TimelineBrightness, args.brightness);
	}

	private static bool TryBeginParticlePropertyBlock(ParticleSystemRenderer particleRenderer, out MaterialPropertyBlock block)
	{
		if (!particleRenderer)
		{
			block = null;
			return false;
		}
		block = s_ParticlePropertyBlock;
		block.Clear();
		particleRenderer.AZGetPropertyBlock("EffectUtility", block);
		return true;
	}

	private static void EndParticlePropertyBlock(Renderer renderer, MaterialPropertyBlock block)
	{
		renderer.AZSetPropertyBlock("EffectUtility", block);
		block.Clear();
	}

	private static bool HasMaterialKeyword(Material material, string keyword)
	{
		if (!material || !material.shader)
		{
			return false;
		}
		if (!material.shader.keywordSpace.FindKeyword(keyword).isValid)
		{
			return material.IsKeywordEnabled(keyword);
		}
		return true;
	}

	private static bool HasSharedMaterialKeyword(Renderer renderer, string keyword)
	{
		if (!renderer)
		{
			return false;
		}
		s_SharedMaterialTempList.Clear();
		renderer.GetSharedMaterials(s_SharedMaterialTempList);
		for (int i = 0; i < s_SharedMaterialTempList.Count; i++)
		{
			if (HasMaterialKeyword(s_SharedMaterialTempList.get_Item(i), keyword))
			{
				s_SharedMaterialTempList.Clear();
				return true;
			}
		}
		s_SharedMaterialTempList.Clear();
		return false;
	}

	private static bool HasSharedMaterialPropertyOrKeyword(Renderer renderer, int propertyId, string keyword)
	{
		if (!renderer)
		{
			return false;
		}
		s_SharedMaterialTempList.Clear();
		renderer.GetSharedMaterials(s_SharedMaterialTempList);
		for (int i = 0; i < s_SharedMaterialTempList.Count; i++)
		{
			Material material = s_SharedMaterialTempList.get_Item(i);
			if ((bool)material && (material.HasProperty(propertyId) || HasMaterialKeyword(material, keyword)))
			{
				s_SharedMaterialTempList.Clear();
				return true;
			}
		}
		s_SharedMaterialTempList.Clear();
		return false;
	}

	private static bool HasMaterialPass(Material material, string passName)
	{
		if ((bool)material)
		{
			return material.FindPass(passName) >= 0;
		}
		return false;
	}

	private static bool HasSharedMaterialPass(Renderer renderer, string passName)
	{
		if (!renderer)
		{
			return false;
		}
		s_SharedMaterialTempList.Clear();
		renderer.GetSharedMaterials(s_SharedMaterialTempList);
		for (int i = 0; i < s_SharedMaterialTempList.Count; i++)
		{
			if (HasMaterialPass(s_SharedMaterialTempList.get_Item(i), passName))
			{
				s_SharedMaterialTempList.Clear();
				return true;
			}
		}
		s_SharedMaterialTempList.Clear();
		return false;
	}

	private static bool TryGetWritableMaterials(Renderer renderer, List<Material> outMaterials)
	{
		outMaterials.Clear();
		return RendererMaterialInstanceManager.TryGetWritableMaterials(renderer, "EffectUtility", outMaterials);
	}

	private static bool TryGetWritableMaterialsByKeyword(Renderer renderer, string keyword, List<Material> outMaterials)
	{
		outMaterials.Clear();
		if (renderer is ParticleSystemRenderer && !HasSharedMaterialKeyword(renderer, keyword))
		{
			return false;
		}
		return RendererMaterialInstanceManager.TryGetWritableMaterials(renderer, "EffectUtility", outMaterials);
	}

	private static bool HasSharedCharacterWeaponMaterial(ParticleSystemRenderer renderer)
	{
		if (!renderer)
		{
			return false;
		}
		s_SharedMaterialTempList.Clear();
		renderer.GetSharedMaterials(s_SharedMaterialTempList);
		for (int i = 0; i < s_SharedMaterialTempList.Count; i++)
		{
			if (CharacterShaderUtility.IsCharacterWeaponShader(s_SharedMaterialTempList.get_Item(i)))
			{
				s_SharedMaterialTempList.Clear();
				return true;
			}
		}
		s_SharedMaterialTempList.Clear();
		return false;
	}

	private static bool TryGetWritableCharacterWeaponMaterials(ParticleSystemRenderer renderer, List<Material> outMaterials)
	{
		outMaterials.Clear();
		if (!HasSharedCharacterWeaponMaterial(renderer))
		{
			return false;
		}
		return RendererMaterialInstanceManager.TryGetWritableMaterials(renderer, "EffectUtility", outMaterials);
	}

	private static bool TryGetWritableMaterialsByPass(Renderer renderer, string passName, List<Material> outMaterials)
	{
		outMaterials.Clear();
		if (renderer is ParticleSystemRenderer && !HasSharedMaterialPass(renderer, passName))
		{
			return false;
		}
		return RendererMaterialInstanceManager.TryGetWritableMaterials(renderer, "EffectUtility", outMaterials);
	}

	public static IEnumerable<Material> GetSharedMaterials(Renderer renderer)
	{
		m_MatTempList.Clear();
		renderer.GetSharedMaterials(m_MatTempList);
		foreach (Material matTemp in m_MatTempList)
		{
			yield return matTemp;
		}
		m_MatTempList.Clear();
	}

	public static IEnumerable<Material> GetMaterials(Renderer renderer)
	{
		m_MatTempList.Clear();
		renderer.GetMaterials(m_MatTempList);
		foreach (Material matTemp in m_MatTempList)
		{
			yield return matTemp;
		}
		m_MatTempList.Clear();
	}

	public static void SetScriptable(Material mat, bool val)
	{
		if (val)
		{
			mat.SetFloat(MaterialPropId.UseScripDir, 1f);
			mat.EnableKeyword("_USE_SCRIPT_VALUE");
		}
		else
		{
			mat.SetFloat(MaterialPropId.UseScripDir, 0f);
			mat.DisableKeyword("_USE_SCRIPT_VALUE");
		}
	}

	public static void SetUVCoordinates(MaterialPropertyBlock block, float u, float v)
	{
		block.SetFloat(MaterialPropId.U, u);
		block.SetFloat(MaterialPropId.V, v);
	}

	public static void SetScreenSpaceUV(MaterialPropertyBlock block, Vector2 screenPos)
	{
		block.SetFloat(MaterialPropId.U, screenPos.x / (float)Screen.width);
		block.SetFloat(MaterialPropId.V, screenPos.y / (float)Screen.height);
	}

	public static void SyncMainControlTransform(Vector3 position, Vector3 direction)
	{
		Shader.SetGlobalVector(MaterialPropId.PlayerPosition, position);
		Shader.SetGlobalVector(MaterialPropId.PlayerDirection, direction);
	}

	public static void InitDissolveConfig(Renderer renderer, in DissolveArgs args, DissolveValueMode mode = DissolveValueMode.Character, bool initVal = true)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				InitDissolveConfig(s_WritableMaterialTemp, in args, mode, initVal);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void InitDissolveConfig(Material mat, in DissolveArgs args, DissolveValueMode mode = DissolveValueMode.Character, bool initVal = true)
	{
		if (initVal)
		{
			SetDissolveValue(mat, 0f, mode);
		}
		mat.SetTexture(MaterialPropId.DissolveTex, args.tex);
		mat.SetColor(MaterialPropId.DissolveColor, args.color);
		mat.SetFloat(MaterialPropId.TexDissolveRange, args.texDissolveRange);
		mat.SetFloat(MaterialPropId.UvDissolveRange, args.uvDissolveRange);
		mat.SetFloat(MaterialPropId.UvDissolveNoiseIntensity, args.uvDissolveNoiseIntensity);
	}

	public static void ClearDissolveConfig(Material mat, DissolveValueMode mode = DissolveValueMode.Character)
	{
		SetDissolveValue(mat, 0f, mode);
		mat.SetTexture(MaterialPropId.DissolveTex, null);
	}

	public static void ClearDissolveConfig(Renderer renderer)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				ClearDissolveConfig(s_WritableMaterialTemp);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetDissolveValue(Renderer renderer, float disVal, DissolveValueMode mode = DissolveValueMode.Character)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetDissolveValue(s_WritableMaterialTemp, disVal, mode);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetDissolveValue(Material mat, float disVal, DissolveValueMode mode = DissolveValueMode.Character)
	{
		float num = 1f - disVal;
		float value = num * num * num * num * num;
		if (mode == DissolveValueMode.Character)
		{
			SetFadeOn(mat, disVal > 0f, EFadeOnType.Dissolve);
		}
		mat.SetFloat(MaterialPropId.TexDissolveValue, disVal);
		mat.SetFloat(MaterialPropId.UvDissolveValue, disVal);
		if (mode != DissolveValueMode.ValueOnly)
		{
			mat.SetFloat(MaterialPropId.AlphaIntensity, value);
			if (mode == DissolveValueMode.Character)
			{
				mat.SetFloat(MaterialPropId.FadeControl, value);
			}
		}
	}

	public static void SetDissolveValue(MaterialPropertyBlock block, float texDissolveValue, float uvDissolveValue)
	{
		block.SetFloat(MaterialPropId.TexDissolveValue, texDissolveValue);
		block.SetFloat(MaterialPropId.UvDissolveValue, uvDissolveValue);
	}

	public static void SetTrailDissolveRange(ParticleSystemRenderer renderer, float dissolveValue)
	{
		if (!renderer.IsNull())
		{
			Material trailMaterial = renderer.trailMaterial;
			if ((bool)trailMaterial && trailMaterial.HasProperty(MaterialPropId.DissolveRange))
			{
				trailMaterial.SetFloat(MaterialPropId.DissolveRange, dissolveValue);
			}
		}
	}

	public static void SetEffectCommon(MaterialPropertyBlock block, in EffectCommonArgs args)
	{
		block.SetColor(MaterialPropId.Color, args.color);
		block.SetFloat(MaterialPropId.DepthOffset, args.depthOffset);
		block.SetFloat(MaterialPropId.FresnelPower, args.fresnelPower);
		block.SetFloat(MaterialPropId.FresnelScale, args.fresnelScale);
		block.SetColor(MaterialPropId.FresnelColor, args.fresnelColor);
		block.SetInt(MaterialPropId.FresnelMode, args.fresnelMode);
	}

	public static void SetEffectCommon(Material mat, in EffectCommonArgs args)
	{
		mat.SetColor(MaterialPropId.Color, args.color);
		mat.SetFloat(MaterialPropId.DepthOffset, args.depthOffset);
		mat.SetFloat(MaterialPropId.FresnelPower, args.fresnelPower);
		mat.SetFloat(MaterialPropId.FresnelScale, args.fresnelScale);
		mat.SetColor(MaterialPropId.FresnelColor, args.fresnelColor);
		mat.SetInt(MaterialPropId.FresnelMode, args.fresnelMode);
	}

	public static void SetBaseMapOffset(Renderer renderer, Vector4 value)
	{
		if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetBaseMapOffset(s_WritableMaterialTemp, value);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetBaseMapOffset(Material mat, Vector4 value)
	{
		mat.SetVector(MaterialPropId.BaseMap_ST, value);
	}

	public static void SetExpressColorMask(Renderer renderer, float value)
	{
		if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetExpressionColorMask(s_WritableMaterialTemp, value);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void DisableExpressColorMask(Renderer renderer)
	{
		if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				DisableExpressColorMask(s_WritableMaterialTemp);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetExpressionColorMask(Material mat, float value)
	{
		mat.SetFloat(MaterialPropId.ExpressionColorMask, 1f);
		mat.SetFloat(MaterialPropId.ExpressionMaskIntensity, value);
	}

	public static void DisableExpressColorMask(Material mat)
	{
		mat.SetFloat(MaterialPropId.ExpressionColorMask, 0f);
	}

	public static void SetFaceDirection(Renderer renderer, Vector3 forwardWS, Vector3 leftWS)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetFaceDirection(s_WritableMaterialTemp, forwardWS, leftWS);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetFaceDirection(Material mat, Vector3 forwardWS, Vector3 leftWS)
	{
		mat.SetVector(MaterialPropId.ForwardWS, forwardWS);
		mat.SetVector(MaterialPropId.LeftWS, leftWS);
	}

	public static void SetFaceDirection(MaterialPropertyBlock block, Vector3 forwardWS, Vector3 leftWS)
	{
		block.SetVector(MaterialPropId.ForwardWS, forwardWS);
		block.SetVector(MaterialPropId.LeftWS, leftWS);
	}

	public static void SetFadeClip(Renderer renderer, float value)
	{
		if (renderer is ParticleSystemRenderer particleSystemRenderer)
		{
			SetFadeOn(particleSystemRenderer, value < 1f, EFadeOnType.Fade);
			if (TryBeginParticlePropertyBlock(particleSystemRenderer, out var block))
			{
				SetFadeClip(block, value);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					SetFadeClip(s_WritableMaterialTemp, value);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetFade(Renderer renderer, float value)
	{
		if (renderer is ParticleSystemRenderer particleRenderer)
		{
			if (TryBeginParticlePropertyBlock(particleRenderer, out var block))
			{
				SetFade(block, value);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					SetFade(s_WritableMaterialTemp, value);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetFade(Material mat, float value)
	{
		mat.SetFloat(MaterialPropId.Fade, value);
	}

	public static void SetFade(MaterialPropertyBlock block, float value)
	{
		block.SetFloat(MaterialPropId.Fade, value);
	}

	public static void SetFadeClip(Material mat, float value, bool withFadeOn = true)
	{
		if (withFadeOn)
		{
			SetFadeOn(mat, value < 1f, EFadeOnType.Fade);
		}
		mat.SetFloat(MaterialPropId.FadeClip, value);
	}

	public static void SetFadeClip(MaterialPropertyBlock block, float value)
	{
		block.SetFloat(MaterialPropId.FadeClip, value);
	}

	public static void SetFadeControl(Renderer renderer, float value)
	{
		if (renderer is ParticleSystemRenderer particleRenderer)
		{
			if (TryBeginParticlePropertyBlock(particleRenderer, out var block))
			{
				SetFadeControl(block, value);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					SetFadeControl(s_WritableMaterialTemp, value);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetFadeControl(Material mat, float value)
	{
		mat.SetFloat(MaterialPropId.FadeControl, value);
	}

	public static void SetFadeControl(MaterialPropertyBlock block, float value)
	{
		block.SetFloat(MaterialPropId.FadeControl, value);
	}

	public static void SetFXFadeControl(Material mat, float value)
	{
		mat.SetFloat(MaterialPropId.FXFadeControl, value);
	}

	public static void SetFXFadeControl(MaterialPropertyBlock block, float value)
	{
		block.SetFloat(MaterialPropId.FXFadeControl, value);
	}

	private static void SetFadeOn(ParticleSystemRenderer renderer, bool enable, EFadeOnType type)
	{
		if (!TryGetWritableCharacterWeaponMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetFadeOn(s_WritableMaterialTemp, enable, type);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetFadeOn(Material mat, bool enable, EFadeOnType type)
	{
		if (mat.HasProperty(MaterialPropId.IsLockFadeEnable) && Mathf.Approximately(mat.GetFloat(MaterialPropId.IsLockFadeEnable), 1f))
		{
			return;
		}
		if (mat.HasProperty(MaterialPropId.FadeOnMask))
		{
			int num = mat.GetInt(MaterialPropId.FadeOnMask);
			bool flag = num > 0;
			int num2 = 1 << (int)type;
			num = (enable ? (num | num2) : (num & ~num2));
			enable = num > 0;
			mat.SetInt(MaterialPropId.FadeOnMask, num);
			if (flag == enable)
			{
				return;
			}
		}
		EnableFadeOnKeyword(mat, enable);
	}

	public static void EnableFadeOnKeyword(Material mat, bool enable)
	{
		if (enable)
		{
			mat.EnableKeyword("_FADE_ON");
		}
		else
		{
			mat.DisableKeyword("_FADE_ON");
		}
	}

	public static void SetGhostCommon(MaterialPropertyBlock block, in GhostCommonArgs args)
	{
		block.SetFloat(MaterialPropId.GradientThreshold, args.gradientThreshold);
		block.SetFloat(MaterialPropId.GradientPower, args.gradientPower);
		if (args.maskMap != null)
		{
			block.SetTexture(MaterialPropId.MaskMap, args.maskMap);
			block.SetFloat(MaterialPropId.MaskScale, args.maskScale);
		}
		block.SetFloat(MaterialPropId.FresnelPower, args.fresnelPower);
		block.SetFloat(MaterialPropId.FresnelScale, args.fresnelScale);
		block.SetColor(MaterialPropId.FresnelColor, args.fresnelColor);
		block.SetColor(MaterialPropId.FresnelSecondColor, args.fresnelSecondColor);
		block.SetFloat(MaterialPropId.FresnelGradientThreshold, args.fresnelGradientThreshold);
		block.SetFloat(MaterialPropId.FresnelGradientPower, args.fresnelGradientPower);
		block.SetFloat(MaterialPropId.FresnelMode, args.fresnelMode);
		block.SetFloat(MaterialPropId.GradientDir, args.gradientDir);
	}

	public static void SetGhostFrame(MaterialPropertyBlock block, in GhostFrameArgs args)
	{
		block.SetColor(MaterialPropId.Color, args.color);
		block.SetColor(MaterialPropId.SecondColor, args.secondColor);
		block.SetMatrix(MaterialPropId.HipsMatrix, args.hipsMatrix);
		SetGhostCommon(block, in args.common);
	}

	public static void SetIceOn(Renderer renderer, bool enable)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetIceOn(s_WritableMaterialTemp, enable);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetIceOn(Material mat, bool enable)
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			mat.SetFloat(MaterialPropId.Ice, enable ? 1 : 0);
		}
		else if (enable)
		{
			mat.EnableKeyword("_ICE_ON");
		}
		else
		{
			mat.DisableKeyword("_ICE_ON");
		}
	}

	public static void SetIceFade(Renderer renderer, float val)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetIceFade(s_WritableMaterialTemp, val);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetIceFade(Material mat, float value)
	{
		mat.SetFloat(MaterialPropId.IceFade, value);
	}

	public static void InitIceConfig(Renderer renderer, in BattleConfigData.FrozenControl args)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				InitIceConfig(s_WritableMaterialTemp, in args);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void InitIceConfig(Material mat, in BattleConfigData.FrozenControl args)
	{
		mat.SetTexture(MaterialPropId.IceMap, args.frozenIceMap);
		mat.SetVector(MaterialPropId.IceMapTiling, args.frozenIceMapTiling);
		mat.SetColor(MaterialPropId.IceTint, args.frozenIceTint);
		mat.SetTexture(MaterialPropId.IceMatCap, args.frozenMatCap);
		mat.SetFloat(MaterialPropId.IceMatCapIntensity, args.frozenMatCapIntensity);
		mat.SetColor(MaterialPropId.IceMatCapTint, args.frozenMatCapTint);
		mat.SetFloat(MaterialPropId.IceSurfaceIntensity, args.frozenIceSurfaceIntensity);
		mat.SetFloat(MaterialPropId.IceAlphaIntensity, args.frozenIceAlphaIntensity);
		mat.SetColor(MaterialPropId.IceSurfaceColor, args.frozenIceIceMapBColor);
		mat.SetColor(MaterialPropId.IceMaskACol, args.frozenIceIceMapAColor);
		mat.SetFloat(MaterialPropId.IceSurPower, args.frozenIceSurPower);
		mat.SetColor(MaterialPropId.IceFresnelCol, args.frozenIceFresnelCol);
		mat.SetFloat(MaterialPropId.IceFresnelIntensity, args.frozenIceFresnelIntensity);
		mat.SetFloat(MaterialPropId.IceFresnelRange, args.frozenIceFresnelRange);
		mat.SetFloat(MaterialPropId.IceBumpScale, args.frozenIceBumpScale);
	}

	public static void ClearIceConfig(Renderer renderer)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				ClearIceConfig(s_WritableMaterialTemp);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void ClearIceConfig(Material mat)
	{
		mat.DisableKeyword("_ICE_ON");
	}

	public static void SetMultiColor(MaterialPropertyBlock block, in MultiColorArgs args)
	{
		block.SetColor(MaterialPropId.EffectMultiColor, args.color);
	}

	public static void SetMultiColor(Material mat, in MultiColorArgs args)
	{
		mat.SetColor(MaterialPropId.EffectMultiColor, args.color);
	}

	public static void SetMultiColorOn(MaterialPropertyBlock block, bool enable, Color color)
	{
		SetMultiColorEnable(block, enable ? 10 : 0, color);
	}

	public static void SetMultiColorOn(Material mat, bool enable)
	{
		SetMultiColorEnable(mat, enable ? 1 : 0);
	}

	public static void SetMultiColorEnable(MaterialPropertyBlock block, float enabled, Color color)
	{
		block.SetFloat(MaterialPropId.EffectMultiColorEnable, enabled);
		block.SetFloat(MaterialPropId.EffectMultiColorAlphaValue, (color.r != 0f) ? 1 : 100);
	}

	public static void SetMultiColorEnable(Material mat, float enabled)
	{
		mat.SetFloat(MaterialPropId.EffectMultiColorEnable, enabled);
	}

	public static void SetMultiColorAlphaValue(Material mat, Color color)
	{
		mat.SetFloat(MaterialPropId.EffectMultiColorAlphaValue, (color.r != 0f) ? 1 : 100);
	}

	public static void SetOutlineOn(Renderer renderer, bool enable)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetOutlineOn(s_WritableMaterialTemp, enable);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetOutlineOn(Material mat, bool enabled)
	{
		mat.SetShaderPassEnabled("OutlineGBuffer", enabled);
	}

	public static void SetOutlineFade(Renderer renderer, float outlineFadeValue)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetOutlineFade(s_WritableMaterialTemp, outlineFadeValue);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetOutlineFade(Material mat, float outlineFadeValue)
	{
		float value = ((outlineFadeValue < 1f) ? 1 : 0);
		SetFadeOn(mat, outlineFadeValue < 1f, EFadeOnType.Outline);
		mat.SetFloat(MaterialPropId.OutlineFadeAlphaLerp, value);
		mat.SetFloat(MaterialPropId.OutlineFadeAlpha, outlineFadeValue);
	}

	public static void SetOutlineAnim(Material mat, in OutlineAnimArgs args)
	{
		SetOutlineAnimOutline(mat, args.outlineColor, args.lerpEffectColor, args.outlineWidth);
		SetOutlineAnimFade(mat, args.fadeAlpha, args.outlineFadeAlphaLerp, args.outlineFadeAlpha);
	}

	public static void SetOutlineAnimOutline(Material mat, Color outlineColor, float lerpEffectColor, float outlineWidth)
	{
		mat.SetColor(MaterialPropId.EffectOutlineCol, outlineColor);
		mat.SetFloat(MaterialPropId.LerpEffectColor, lerpEffectColor);
		mat.SetFloat(MaterialPropId.OutlineWidth, outlineWidth);
	}

	public static void SetOutlineAnimFade(Material mat, float fadeAlpha, float outlineFadeAlphaLerp, float outlineFadeAlpha)
	{
		mat.SetFloat(MaterialPropId.FadeAlpha, fadeAlpha);
		mat.SetFloat(MaterialPropId.OutlineFadeAlphaLerp, outlineFadeAlphaLerp);
		mat.SetFloat(MaterialPropId.OutlineFadeAlpha, outlineFadeAlpha);
	}

	public static void SetOutlineAnimFadeAlpha(Material mat, float fadeAlpha)
	{
		mat.SetFloat(MaterialPropId.FadeAlpha, fadeAlpha);
	}

	public static void SetOutlineAnimWidth(Material mat, float outlineWidth)
	{
		mat.SetFloat(MaterialPropId.OutlineWidth, outlineWidth);
	}

	public static void ClearOutlineAnim(Material mat)
	{
		mat.SetFloat(MaterialPropId.FadeAlpha, 1f);
		ClearOutlineAnimKeepFadeAlpha(mat);
	}

	public static void ClearOutlineAnimKeepFadeAlpha(Material mat)
	{
		mat.SetFloat(MaterialPropId.LerpEffectColor, 0f);
		mat.SetFloat(MaterialPropId.OutlineFadeAlphaLerp, 0f);
		mat.SetFloat(MaterialPropId.OutlineFadeAlpha, 1f);
	}

	public static void SetRimLightIntensity(Renderer renderer, in RimLightArgs args)
	{
		if (renderer is ParticleSystemRenderer particleRenderer)
		{
			if (TryBeginParticlePropertyBlock(particleRenderer, out var block))
			{
				SetRimLightIntensity(block, in args);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					SetRimLightIntensity(s_WritableMaterialTemp, in args);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetRimLightIntensity(Material mat, in RimLightArgs args)
	{
		mat.SetColor(MaterialPropId.RimLightColor, args.lightColor);
		mat.SetFloat(MaterialPropId.RimLightStrength, args.lightIntensity);
		mat.SetFloat(MaterialPropId.FresnelPow, args.fresnelPower);
	}

	public static void SetRimLightIntensity(MaterialPropertyBlock block, in RimLightArgs args)
	{
		block.SetColor(MaterialPropId.RimLightColor, args.lightColor);
		block.SetFloat(MaterialPropId.RimLightStrength, args.lightIntensity);
		block.SetFloat(MaterialPropId.FresnelPow, args.fresnelPower);
	}

	public static void SetScale(Renderer renderer, bool useScale, float scaleValue)
	{
		if (renderer is ParticleSystemRenderer particleRenderer)
		{
			if (TryBeginParticlePropertyBlock(particleRenderer, out var block))
			{
				SetScale(block, useScale, scaleValue);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					SetScale(s_WritableMaterialTemp, useScale, scaleValue);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetScale(Material mat, bool useScale, float scaleValue)
	{
		mat.SetFloat(MaterialPropId.UseSelfScale, useScale ? 1f : 0f);
		mat.SetFloat(MaterialPropId.SelfScale, scaleValue);
	}

	public static void SetScale(MaterialPropertyBlock block, bool useScale, float scaleValue)
	{
		block.SetFloat(MaterialPropId.UseSelfScale, useScale ? 1f : 0f);
		block.SetFloat(MaterialPropId.SelfScale, scaleValue);
	}

	public static void SetTimeOffset(Renderer renderer, float offset)
	{
		if (renderer is ParticleSystemRenderer particleRenderer)
		{
			if (TryBeginParticlePropertyBlock(particleRenderer, out var block))
			{
				block.SetFloat(MaterialPropId.TimeOffset, offset);
				EndParticlePropertyBlock(renderer, block);
			}
		}
		else
		{
			if (!TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
			{
				return;
			}
			foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
			{
				if ((bool)s_WritableMaterialTemp)
				{
					s_WritableMaterialTemp.SetFloat(MaterialPropId.TimeOffset, offset);
				}
			}
			s_WritableMaterialTempList.Clear();
		}
	}

	public static void SetReceiveSelfShadow(Renderer renderer, bool enable)
	{
		if (renderer is ParticleSystemRenderer || !TryGetWritableMaterials(renderer, s_WritableMaterialTempList))
		{
			return;
		}
		foreach (Material s_WritableMaterialTemp in s_WritableMaterialTempList)
		{
			if ((bool)s_WritableMaterialTemp)
			{
				SetReceiveSelfShadow(s_WritableMaterialTemp, enable);
			}
		}
		s_WritableMaterialTempList.Clear();
	}

	public static void SetReceiveSelfShadow(Material mat, bool enable)
	{
		CoreUtils.SetKeyword(mat, "_RECEIVE_SELF_SHADOW", enable);
	}

	public static void SetCharacterStencil(Material mat, in CharacterStencilArgs args)
	{
		mat.SetInt(MaterialPropId.StencilRef, args.stencilRef);
		mat.SetInt(MaterialPropId.FaceStencilRef, args.faceStencilRef);
		mat.SetInt(MaterialPropId.FaceStencilReadMask, args.faceStencilReadMask);
		mat.SetInt(MaterialPropId.FaceStencilWriteMask, args.faceStencilWriteMask);
		mat.SetInt(MaterialPropId.HairStencilRef, args.hairStencilRef);
		mat.SetInt(MaterialPropId.HairWriteMask, args.hairWriteMask);
		mat.SetInt(MaterialPropId.StencilComp, args.stencilComp);
		mat.SetInt(MaterialPropId.StencilReadMask, args.stencilReadMask);
		mat.SetInt(MaterialPropId.StencilWriteMask, args.stencilWriteMask);
		if (args.setPerspectcor)
		{
			mat.SetFloat(MaterialPropId.Perspectcor, args.perspectcor);
		}
		mat.renderQueue = mat.shader.renderQueue + args.renderQueueBias;
		if (args.syncEyebrowStencilRef && mat.name.Contains("_eyebrow"))
		{
			mat.SetInt(MaterialPropId.StencilRef, args.faceStencilRef);
		}
	}

	public static void ClearCharacterStencil(Material mat, bool resetPerspectcor)
	{
		if (resetPerspectcor)
		{
			mat.SetFloat(MaterialPropId.Perspectcor, 1f);
		}
		mat.SetInt(MaterialPropId.StencilRef, 1);
		mat.SetInt(MaterialPropId.FaceStencilRef, 3);
		mat.SetInt(MaterialPropId.FaceStencilReadMask, 255);
		mat.SetInt(MaterialPropId.FaceStencilWriteMask, 255);
		mat.SetInt(MaterialPropId.HairStencilRef, 5);
		mat.SetInt(MaterialPropId.HairWriteMask, 255);
		mat.SetInt(MaterialPropId.StencilComp, 8);
		mat.SetInt(MaterialPropId.StencilWriteMask, 255);
		mat.SetInt(MaterialPropId.StencilReadMask, 255);
		mat.renderQueue = mat.shader.renderQueue;
	}

	public static void SetEffectStencil(Material mat, in EffectStencilArgs args)
	{
		mat.SetInt(MaterialPropId.StencilRef, args.stencilRef);
		mat.SetInt(MaterialPropId.StencilComp, args.stencilComp);
		if (mat.HasProperty(MaterialPropId.QueueOffset))
		{
			mat.SetInt(MaterialPropId.QueueOffset, args.renderQueueBias);
		}
		mat.renderQueue = mat.shader.renderQueue + args.renderQueueBias;
	}

	public static void RestoreEffectStencil(Material mat, in EffectStencilRestoreArgs args)
	{
		mat.SetInt(MaterialPropId.StencilRef, args.stencilRef);
		mat.SetInt(MaterialPropId.StencilComp, args.stencilComp);
		mat.renderQueue = args.renderQueue;
	}

	public static void SetStencilZOffset(MaterialPropertyBlock block, float zOffset)
	{
		block.SetFloat(MaterialPropId.CatchZOffset, zOffset);
	}
}
