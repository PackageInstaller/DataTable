using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public static class ShaderEffectUtils
{
	public static readonly int TimeStampID = Shader.PropertyToID("_TimeStamp");

	public static readonly string PreDepthAlphaTestPass = "PreDepthAlphaTest";

	public static readonly string GFOutlinePass = "GFOutline";

	public static readonly string DissolveKeyword = "_DISSOLVE_ON";

	public static readonly string FreezeKeyword = "_FREEZE_ON";

	public static readonly string ConcealKeyword = "_CONCEAL_ON";

	public static readonly string BeAttackedKeyword = "_HIT_ON";

	public static readonly string FresnelInnerKeyword = "_FRESNEL_INNER";

	public static readonly string CharacterEffectName = "_CHARACTER_EFFECT";

	public static readonly string TransparentKeyword = "_TRANSPARENT";

	public static readonly string ClothBrokenName = "_CLOTH_BROKEN";

	public static readonly string CharacterAlphaClip = "_ALPHATEST_ON";

	public static readonly string CampOutlineName = "_CAMPOUTLINE";

	public static readonly string CampFresnelWidthName = "_CampFresnelWidth";

	public static readonly int DissolveIntensityID = Shader.PropertyToID("_DissolveIntensity");

	public static readonly int ClothBrokenValueID = Shader.PropertyToID("_ClothBrokenValue");

	public static readonly int ConcealLerpID = Shader.PropertyToID("_ConcealLerp");

	public static readonly int FreezeLerpID = Shader.PropertyToID("_FreezeLerp");

	public static readonly int UVFlowSpeedID = Shader.PropertyToID("_UVFlowSpeed");

	public static readonly int AlphaClipID = Shader.PropertyToID("_AlphaClip");

	public static readonly int DitherAlphaID = Shader.PropertyToID("_DitherAlpha");

	public static readonly int TransparentAlphaID = Shader.PropertyToID("_TransparentAlpha");

	public static readonly int MuzzleLerpID = Shader.PropertyToID("_MuzzleLerp");

	public static readonly int IntensityID = Shader.PropertyToID("_Intensity");

	public static readonly int FresnelColorID = Shader.PropertyToID("_FresnelColor");

	public static readonly int GoldLerpID = Shader.PropertyToID("_GoldLerp");

	public static readonly int AttackedColorID = Shader.PropertyToID("_OnHitColor");

	public static readonly int FresnelPowerID = Shader.PropertyToID("_FresnelPower");

	public static readonly int FresnelIntensityID = Shader.PropertyToID("_FresnelIntensity");

	public static readonly int FresnelWidthID = Shader.PropertyToID("_FresnelWidth");

	public static readonly int FresnelDistID = Shader.PropertyToID("_FresnelDist");

	public static readonly int IsEnemyID = Shader.PropertyToID("_IsEnemy");

	public static readonly int StrengthFresnelWidthID = Shader.PropertyToID("_StrengthFresnelWidth");

	public static readonly int StrengthFresnelTimeStampID = Shader.PropertyToID("_StrengthFresnelTimeStamp");

	public static readonly int CampFresnelColorID = Shader.PropertyToID("_CampFresnelColor");

	public static readonly int GlitchIntensityID = Shader.PropertyToID("_GlitchIntensity");

	public static readonly int DissolveValueID = Shader.PropertyToID("_DissolveValue");

	public static bool SetUberShaderEffect(Entity entity, FMaterialLerpSetData setData)
	{
		if (entity == null)
		{
			return false;
		}
		if (!(entity.GetEntityActor<IEntityActor>() is IShaderEffectHolder shaderEffectHolder))
		{
			return false;
		}
		shaderEffectHolder.PendingShaderEffect(setData);
		return true;
	}

	public static EffectType GetEffectTypeBySkillPassiveShaderEffect(EPassiveSkillShaderEffectType effectType)
	{
		_ = 1;
		return EffectType.StrengthFresnel;
	}

	public static void SetMaterialIsHostile(Material[] matArray, bool isHostile)
	{
		if (matArray != null)
		{
			for (int i = 0; i < matArray.Length; i++)
			{
				matArray[i].SetFloat(IsEnemyID, isHostile ? 1 : 0);
			}
		}
	}
}
