using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public static class DamageTextUtil
{
	public const float TEXTURE_SIZE_WIDTH = 1024f;

	public const float TEXTURE_SIZE_HEIGHT = 2048f;

	private const int MAX_FONT_SIZE = 20;

	private const float PROJECTION_DISTANCE_SCALE = 0.0279f;

	private const float ORTHOGRAPHIC_DISTANCE_SCALE = 1f;

	private const float DAMAGE_TEXT_DEPTH = 100f;

	private const float UPICON_SPACEX = -175f;

	private static Dictionary<int, UVInfo> s_bigDamageTextUV;

	private static Dictionary<int, UVInfo> s_smallDamageTextUV;

	private static Dictionary<int, UVInfo> s_rampUV;

	public static float s_globalDamageTextScale = 1f;

	private static float? s_arenaDamageTextScale;

	private static Vector2? s_arenaDamageTextOffset;

	private static ETexureSizeType s_texSizeType;

	private static EFontSizeType s_fontSizetype;

	private static Stack<DamageTextCharacter> s_numers = new Stack<DamageTextCharacter>(10);

	private static float globalDamageTextScale
	{
		get
		{
			if (Singleton<BattleConfigManager>.isInstanced)
			{
				float valueOrDefault = s_arenaDamageTextScale.GetValueOrDefault();
				if (!s_arenaDamageTextScale.HasValue)
				{
					valueOrDefault = BattleConfigManager.Data.arenaDamageTextScale;
					s_arenaDamageTextScale = valueOrDefault;
				}
			}
			if (!s_arenaDamageTextScale.HasValue)
			{
				return s_globalDamageTextScale;
			}
			if (KiboDuelAPI.IsInKiBoArena())
			{
				return s_globalDamageTextScale * s_arenaDamageTextScale.Value;
			}
			return s_globalDamageTextScale;
		}
	}

	private static Vector2 arenaDamageTextOffset
	{
		get
		{
			Vector2 valueOrDefault = s_arenaDamageTextOffset.GetValueOrDefault();
			if (!s_arenaDamageTextOffset.HasValue)
			{
				valueOrDefault = BattleConfigManager.Data.arenaDamageTextOffset;
				s_arenaDamageTextOffset = valueOrDefault;
			}
			return s_arenaDamageTextOffset.Value;
		}
	}

	public static void GetGlobalDamageTextScale(DamageTextData damageTextData, int index, ref float x, ref float y, ref float w, ref float h, ref int useSmallTex)
	{
		switch ((!damageTextData.isRuntime) ? s_texSizeType : ApplyTextureSizeType(damageTextData))
		{
		case ETexureSizeType.Big:
			useSmallTex = 0;
			GetUV(index, s_bigDamageTextUV, ref x, ref y, ref w, ref h);
			break;
		case ETexureSizeType.Small:
			if (GetUV(index, s_smallDamageTextUV, ref x, ref y, ref w, ref h))
			{
				useSmallTex = 1;
				break;
			}
			useSmallTex = 0;
			GetUV(index, s_bigDamageTextUV, ref x, ref y, ref w, ref h);
			break;
		}
	}

	public static void SetFontSizeType(EFontSizeType sizeType)
	{
		s_fontSizetype = sizeType;
		switch (s_fontSizetype)
		{
		case EFontSizeType.Big:
			SetGlobalDamageTextScale(1f);
			break;
		case EFontSizeType.Middle:
			SetGlobalDamageTextScale(0.7f);
			break;
		case EFontSizeType.Small:
			SetGlobalDamageTextScale(0.4f);
			break;
		}
	}

	public static void SetGlobalDamageTextScale(float globalDamageTextScale)
	{
		s_globalDamageTextScale = globalDamageTextScale;
	}

	public static ETexureSizeType ApplyTextureSizeType(DamageTextData damageTextData)
	{
		return s_fontSizetype switch
		{
			EFontSizeType.Big => damageTextData.animationRuntimeBakedConfig.bigTexType, 
			EFontSizeType.Middle => damageTextData.animationRuntimeBakedConfig.middleTexType, 
			EFontSizeType.Small => damageTextData.animationRuntimeBakedConfig.smallTexType, 
			_ => damageTextData.animationRuntimeBakedConfig.bigTexType, 
		};
	}

	public static void SetGlobalDamageTextScale(EFontSizeType fontSizeType, ETexureSizeType textureSizeType)
	{
		SetFontSizeType(fontSizeType);
		s_texSizeType = textureSizeType;
	}

	public static void SetDamageTextUV(Dictionary<int, UVInfo> bigDamageTextUV, Dictionary<int, UVInfo> smallDamageTextUV)
	{
		s_bigDamageTextUV = bigDamageTextUV;
		s_smallDamageTextUV = smallDamageTextUV;
	}

	public static void SetDamageRampUV(Dictionary<int, UVInfo> rampUV)
	{
		s_rampUV = rampUV;
	}

	public static DamageTextDataInfo BuildDamageTextDataInfo(DamageTextData damageTextData, Func<int, int, int> OnGetSpacingCompensation)
	{
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		DamageTextDataInfo damageTextDataInfo = ClassManager.Get<DamageTextDataInfo>();
		int fontType = damageTextData.animationRuntimeBakedConfig.fontType;
		switch (fontType)
		{
		case 4:
		case 10:
		case 11:
		case 12:
		{
			DamageTextCowInfo damageTextCowInfo3 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo3.cowType = DamageTextCowInfo.ECowType.NormalText;
			int num = 96;
			num = fontType switch
			{
				10 => 96, 
				4 => 85, 
				_ => (int)GetBuffEffect(damageTextData.elementEffectType), 
			};
			TextColor textColor2 = GetTextColor(damageTextData);
			BuildIcon(scale: new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f), damageTextCharacterType: DamageTextCharacterType.GainReduceText, damageTextCowInfo: damageTextCowInfo3, damageTextData: damageTextData, index: num, spaceX: animationRuntimeBakedConfig.spaceX, color: textColor2, offset: Vector3.zero);
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo3);
			break;
		}
		case 3:
		{
			DamageTextCowInfo damageTextCowInfo6 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo6.cowType = DamageTextCowInfo.ECowType.NormalText;
			TextColor textColor5 = GetTextColor(damageTextData);
			BuildIcon(scale: new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f), damageTextCharacterType: DamageTextCharacterType.AddReduceIcon, damageTextCowInfo: damageTextCowInfo6, damageTextData: damageTextData, index: 0, spaceX: animationRuntimeBakedConfig.spaceX, color: textColor5, offset: Vector3.zero);
			BuildNumberArray(damageTextCowInfo6, damageTextData, textColor5);
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo6);
			break;
		}
		case 5:
		{
			DamageTextCowInfo damageTextCowInfo4 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo4.cowType = DamageTextCowInfo.ECowType.NormalText;
			TextColor textColor3 = GetTextColor(damageTextData);
			Vector3 scale3 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
			BuildIcon(DamageTextCharacterType.AddReduceIcon, damageTextCowInfo4, damageTextData, 1, animationRuntimeBakedConfig.spaceX, textColor3, scale3, Vector3.zero);
			BuildNumberArray(damageTextCowInfo4, damageTextData, textColor3);
			if (damageTextData.animationRuntimeBakedConfig.enableUpIcon)
			{
				BuildIcon(DamageTextCharacterType.UpIcon1, damageTextCowInfo4, damageTextData, 112, -175f, textColor3, scale3, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon2, damageTextCowInfo4, damageTextData, 112, -175f, textColor3, scale3, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon3, damageTextCowInfo4, damageTextData, 112, -175f, textColor3, scale3, Vector3.zero);
			}
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo4);
			break;
		}
		case 1:
		case 7:
		{
			TextColor textColor6 = GetTextColor(damageTextData);
			DamageTextCowInfo damageTextCowInfo7 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo7.cowType = DamageTextCowInfo.ECowType.NormalText;
			BuildNumberArray(damageTextCowInfo7, damageTextData, textColor6);
			if (damageTextData.animationRuntimeBakedConfig.enableUpIcon)
			{
				Vector3 scale6 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
				BuildIcon(DamageTextCharacterType.UpIcon1, damageTextCowInfo7, damageTextData, 112, -175f, textColor6, scale6, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon2, damageTextCowInfo7, damageTextData, 112, -175f, textColor6, scale6, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon3, damageTextCowInfo7, damageTextData, 112, -175f, textColor6, scale6, Vector3.zero);
			}
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo7);
			DamageTextCowInfo damageTextCowInfo8 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo8.cowType = DamageTextCowInfo.ECowType.CritEnglish;
			BuildIcon(scale: new Vector3(1024f * (float)animationRuntimeBakedConfig.additionCowFontInfo.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.additionCowFontInfo.fontSize / 20f, 1f), damageTextCharacterType: DamageTextCharacterType.CritialIcon, damageTextCowInfo: damageTextCowInfo8, damageTextData: damageTextData, index: 36, spaceX: animationRuntimeBakedConfig.additionCowFontInfo.fontSpaceX, color: textColor6, offset: Vector3.zero);
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo8);
			break;
		}
		case 0:
		case 6:
		{
			TextColor textColor7 = GetTextColor(damageTextData);
			DamageTextCowInfo damageTextCowInfo9 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo9.cowType = DamageTextCowInfo.ECowType.NormalText;
			BuildNumberArray(damageTextCowInfo9, damageTextData, textColor7);
			if (damageTextData.animationRuntimeBakedConfig.enableUpIcon)
			{
				Vector3 scale7 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
				BuildIcon(DamageTextCharacterType.UpIcon1, damageTextCowInfo9, damageTextData, 112, -175f, textColor7, scale7, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon2, damageTextCowInfo9, damageTextData, 112, -175f, textColor7, scale7, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon3, damageTextCowInfo9, damageTextData, 112, -175f, textColor7, scale7, Vector3.zero);
			}
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo9);
			break;
		}
		case 14:
		case 16:
		{
			TextColor textColor4 = GetTextColor(damageTextData);
			DamageTextCowInfo damageTextCowInfo5 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo5.cowType = DamageTextCowInfo.ECowType.NormalText;
			Vector3 scale4 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
			scale4 *= animationRuntimeBakedConfig.kiBoIconInfo.iconScale;
			BuildIcon(DamageTextCharacterType.KiBoIcon, damageTextCowInfo5, damageTextData, 111, animationRuntimeBakedConfig.kiBoIconInfo.spaceX, textColor4, scale4, Vector3.zero);
			BuildNumberArray(damageTextCowInfo5, damageTextData, textColor4);
			if (damageTextData.animationRuntimeBakedConfig.enableUpIcon)
			{
				Vector3 scale5 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
				BuildIcon(DamageTextCharacterType.UpIcon1, damageTextCowInfo5, damageTextData, 112, -175f, textColor4, scale5, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon2, damageTextCowInfo5, damageTextData, 112, -175f, textColor4, scale5, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon3, damageTextCowInfo5, damageTextData, 112, -175f, textColor4, scale5, Vector3.zero);
			}
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo5);
			break;
		}
		case 15:
		case 17:
		{
			TextColor textColor = GetTextColor(damageTextData);
			DamageTextCowInfo damageTextCowInfo = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo.cowType = DamageTextCowInfo.ECowType.NormalText;
			Vector3 scale = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
			scale *= animationRuntimeBakedConfig.kiBoIconInfo.iconScale;
			BuildIcon(DamageTextCharacterType.KiBoIcon, damageTextCowInfo, damageTextData, 111, animationRuntimeBakedConfig.kiBoIconInfo.spaceX, textColor, scale, Vector3.zero);
			BuildNumberArray(damageTextCowInfo, damageTextData, textColor);
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo);
			DamageTextCowInfo damageTextCowInfo2 = ClassManager.Get<DamageTextCowInfo>();
			damageTextCowInfo2.cowType = DamageTextCowInfo.ECowType.CritEnglish;
			BuildIcon(scale: new Vector3(1024f * (float)animationRuntimeBakedConfig.additionCowFontInfo.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.additionCowFontInfo.fontSize / 20f, 1f), damageTextCharacterType: DamageTextCharacterType.CritialIcon, damageTextCowInfo: damageTextCowInfo2, damageTextData: damageTextData, index: 36, spaceX: animationRuntimeBakedConfig.additionCowFontInfo.fontSpaceX, color: textColor, offset: Vector3.zero);
			if (damageTextData.animationRuntimeBakedConfig.enableUpIcon)
			{
				Vector3 scale2 = new Vector3(1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
				BuildIcon(DamageTextCharacterType.UpIcon1, damageTextCowInfo, damageTextData, 112, -175f, textColor, scale2, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon2, damageTextCowInfo, damageTextData, 112, -175f, textColor, scale2, Vector3.zero);
				BuildIcon(DamageTextCharacterType.UpIcon3, damageTextCowInfo, damageTextData, 112, -175f, textColor, scale2, Vector3.zero);
			}
			damageTextDataInfo.textCowInfos.Add(damageTextCowInfo2);
			break;
		}
		}
		damageTextDataInfo.Init(OnGetSpacingCompensation);
		return damageTextDataInfo;
	}

	public static int GetRampUvIndex(DamageTextData damageTextData, out int useRamp)
	{
		useRamp = 0;
		EDamageTextFontType fontType = (EDamageTextFontType)damageTextData.animationRuntimeBakedConfig.fontType;
		int result = 0;
		switch (fontType)
		{
		case EDamageTextFontType.Normal:
		case EDamageTextFontType.Crit:
		case EDamageTextFontType.BreakNormal:
		case EDamageTextFontType.BreakCrit:
		case EDamageTextFontType.NormalElement:
		case EDamageTextFontType.BreakElement:
		case EDamageTextFontType.KiBoNormal:
		case EDamageTextFontType.KiBoCrit:
		case EDamageTextFontType.KiBoBreakNormal:
		case EDamageTextFontType.KiBoBreakCrit:
			if (IsBeStrain(damageTextData))
			{
				result = 10;
				useRamp = 1;
			}
			else
			{
				result = (int)damageTextData.damageElementalType;
				useRamp = 1;
			}
			break;
		case EDamageTextFontType.Other:
			result = 0;
			useRamp = 0;
			break;
		case EDamageTextFontType.Heal:
			result = 11;
			useRamp = 1;
			break;
		case EDamageTextFontType.Reduce:
			result = 12;
			useRamp = 1;
			break;
		case EDamageTextFontType.Immune:
		case EDamageTextFontType.Dodge:
		case EDamageTextFontType.Gain:
		case EDamageTextFontType.Reducebenefits:
		case EDamageTextFontType.Reverberation:
			result = 0;
			useRamp = 0;
			break;
		}
		return result;
	}

	private static TextColor GetTextColor(DamageTextData damageTextData)
	{
		TextColor result = TextColor.defaultColor;
		switch ((EDamageTextFontType)damageTextData.animationRuntimeBakedConfig.fontType)
		{
		case EDamageTextFontType.Normal:
		case EDamageTextFontType.Crit:
		case EDamageTextFontType.BreakNormal:
		case EDamageTextFontType.BreakCrit:
		case EDamageTextFontType.NormalElement:
		case EDamageTextFontType.BreakElement:
		case EDamageTextFontType.KiBoNormal:
		case EDamageTextFontType.KiBoCrit:
		case EDamageTextFontType.KiBoBreakNormal:
		case EDamageTextFontType.KiBoBreakCrit:
			if (damageTextData.damageTextColor is ElementTextColorConfig elementTextColorConfig)
			{
				result = elementTextColorConfig.GetTextColor(damageTextData.damageElementalType);
			}
			break;
		case EDamageTextFontType.Other:
		case EDamageTextFontType.Heal:
		case EDamageTextFontType.Immune:
		case EDamageTextFontType.Reduce:
		case EDamageTextFontType.Dodge:
		case EDamageTextFontType.Gain:
		case EDamageTextFontType.Reducebenefits:
		case EDamageTextFontType.Reverberation:
			if (damageTextData.damageTextColor is TextColorConfig textColorConfig)
			{
				result = textColorConfig.textColor;
			}
			break;
		}
		return result;
	}

	public static DamageTextCharacter BuildIcon(DamageTextCharacterType damageTextCharacterType, DamageTextCowInfo damageTextCowInfo, DamageTextData damageTextData, int index, float spaceX, TextColor color, Vector3 scale, Vector3 offset)
	{
		Dictionary<int, UVInfo> textUV = s_rampUV;
		DamageTextCharacter damageTextCharacter = ClassManager.Get<DamageTextCharacter>();
		damageTextCharacter.uvIndex = index;
		damageTextCharacter.rampUvIndex = GetRampUvIndex(damageTextData, out var useRamp);
		damageTextCharacter.useRamp = useRamp;
		GetGlobalDamageTextScale(damageTextData, damageTextCharacter.uvIndex, ref damageTextCharacter.uv.z, ref damageTextCharacter.uv.w, ref damageTextCharacter.uv.x, ref damageTextCharacter.uv.y, ref damageTextCharacter.useSamllTex);
		GetUV(damageTextCharacter.rampUvIndex, textUV, ref damageTextCharacter.rampUV.z, ref damageTextCharacter.rampUV.w, ref damageTextCharacter.rampUV.x, ref damageTextCharacter.rampUV.y);
		damageTextCharacter.colorTop = color.colorTop.ToUnityColor();
		damageTextCharacter.colorBot = color.colorBot.ToUnityColor();
		damageTextCharacter.spaceX = spaceX;
		damageTextCharacter.characterType = damageTextCharacterType;
		damageTextCharacter.sizeScale = globalDamageTextScale * scale;
		damageTextCharacter.offset = offset;
		damageTextCowInfo.textCharacters.Add(damageTextCharacter);
		return damageTextCharacter;
	}

	private static bool IsBeStrain(DamageTextData damageTextData)
	{
		return damageTextData.restraintValue < 0f;
	}

	private static float GetCameraDistanceScale(Camera uiCamera)
	{
		if (uiCamera.orthographic)
		{
			return 1f;
		}
		return 0.0279f;
	}

	public static Vector3 CalculationRootPosition(DamageTextData damageTextData, Vector3 rootPosOffset, Camera mainCamera)
	{
		Vector3 hitPoint = damageTextData.hitPoint;
		float num = 960f / ((float)Screen.height / 2f);
		Vector3 result = mainCamera.WorldToScreenPoint(hitPoint);
		result -= new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f);
		result *= num;
		result += rootPosOffset;
		if (KiboDuelAPI.IsInKiBoArena())
		{
			Vector2 vector = arenaDamageTextOffset;
			result += new Vector3(vector.x, vector.y, 0f);
		}
		return result;
	}

	public static RenderDamageText.GlobalAnimationInfo CalculationGlobalPosition(DamageTextData damageTextData, float time)
	{
		RenderDamageText.GlobalAnimationInfo result = default;
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		result.globalAlpha = animationRuntimeBakedConfig.GetMainAlpha(time);
		result.globalScale = animationRuntimeBakedConfig.GetMainScale(time);
		result.globalPosition = animationRuntimeBakedConfig.GetMainPosition(time);
		return result;
	}

	public static void RenderNumberCow(DamageTextCowInfo damageTextCowInfo, DamageTextData damageTextData, float time, RenderDamageText.GlobalAnimationInfo globalPosition, Vector3 rootPosition, Camera uiCamera)
	{
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		int count = damageTextCowInfo.Count;
		float num = 0f - damageTextCowInfo.uvWidth;
		float num2 = (float)animationRuntimeBakedConfig.fontSize / 20f;
		for (int i = 0; i < count; i++)
		{
			DamageTextCharacter damageTextCharacter = damageTextCowInfo.textCharacters.get_Item(i);
			float num3 = time - (float)i * animationRuntimeBakedConfig.interval;
			if (i > 0 && num3 < 0f)
			{
				num3 = 0f;
			}
			damageTextCharacter.mainColor = Vector4.one;
			Vector3 vector = Vector3.one;
			Vector3 vector2 = Vector3.zero;
			if (damageTextCharacter.characterType == DamageTextCharacterType.Number || damageTextCharacter.characterType == DamageTextCharacterType.GainReduceText || damageTextCharacter.characterType == DamageTextCharacterType.ReverberationText || damageTextCharacter.characterType == DamageTextCharacterType.AddReduceIcon || damageTextCharacter.characterType == DamageTextCharacterType.KiBoIcon)
			{
				damageTextCharacter.alpha = globalPosition.globalAlpha * animationRuntimeBakedConfig.GetAlpha(num3);
				damageTextCharacter.flash = animationRuntimeBakedConfig.GetFlash(num3);
				damageTextCharacter.sweepColor = animationRuntimeBakedConfig.GetSweepColor(num3);
				damageTextCharacter.sweepInterval = animationRuntimeBakedConfig.GetSweepInterval(num3);
				damageTextCharacter.sweepValue = animationRuntimeBakedConfig.GetSweepValue(num3);
				damageTextCharacter.sweepWidth = animationRuntimeBakedConfig.GetSweepWidth(num3);
				damageTextCharacter.darkenColor = animationRuntimeBakedConfig.GetDarkenColor(num3);
				vector = animationRuntimeBakedConfig.GetScale(num3);
				vector2 = animationRuntimeBakedConfig.GetPosition(num3) + globalPosition.globalPosition;
			}
			else if (damageTextCharacter.characterType == DamageTextCharacterType.UpIcon1 || damageTextCharacter.characterType == DamageTextCharacterType.UpIcon2 || damageTextCharacter.characterType == DamageTextCharacterType.UpIcon3)
			{
				float time2 = time - (float)Mathf.Max(count - 6, 3) * animationRuntimeBakedConfig.interval - animationRuntimeBakedConfig.upIconDelayTime;
				int index = (int)(damageTextCharacter.characterType - 10);
				damageTextCharacter.alpha = globalPosition.globalAlpha * animationRuntimeBakedConfig.GetUpIconAlpha(time2, index);
				damageTextCharacter.flash = animationRuntimeBakedConfig.GetUpIconFlash(time2, index);
				vector = animationRuntimeBakedConfig.GetUpIconScale(time2, index);
				vector2 = (animationRuntimeBakedConfig.GetUpIconPosition(time2, index) + new Vector3(0f, animationRuntimeBakedConfig.upIconOffset, 0f)) * num2 + globalPosition.globalPosition;
				damageTextCharacter.sweepColor = animationRuntimeBakedConfig.GetUpIconSweepColor(time2, index);
				damageTextCharacter.sweepInterval = animationRuntimeBakedConfig.GetUpIconSweepInterval(time2, index);
				damageTextCharacter.sweepValue = animationRuntimeBakedConfig.GetUpIconSweepValue(time2, index);
				damageTextCharacter.sweepWidth = animationRuntimeBakedConfig.GetUpIconSweepWidth(time2, index);
				damageTextCharacter.darkenColor = animationRuntimeBakedConfig.GetUpIconDarkenColor(time2, index);
			}
			Vector3 vector3 = rootPosition + vector2 + damageTextCharacter.offset;
			num += damageTextCharacter.uv.x / 2f * 1024f;
			Vector3 pos = vector3 + Vector3.right * (num / 1024f * damageTextCharacter.sizeScale.x * globalPosition.globalScale.x);
			num += damageTextCharacter.uv.x / 2f * 1024f;
			num += damageTextCharacter.spaceX;
			Vector3 sizeScale = damageTextCharacter.sizeScale;
			Vector3 s = new Vector3(damageTextCharacter.uv.x * sizeScale.x * vector.x * globalPosition.globalScale.x, damageTextCharacter.uv.y * vector.y * sizeScale.y * globalPosition.globalScale.y, 0f) * GetCameraDistanceScale(uiCamera);
			pos *= GetCameraDistanceScale(uiCamera);
			pos.z = 100f;
			damageTextCharacter.matrix = Matrix4x4.TRS(pos, Quaternion.identity, s);
		}
	}

	public static void RenderCriticalCow(DamageTextCowInfo damageTextCowInfo, DamageTextData damageTextData, float time, RenderDamageText.GlobalAnimationInfo globalPosition, Vector3 rootPosition, Camera uiCamera)
	{
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		AdditionFontInfo additionCowFontInfo = damageTextData.animationRuntimeBakedConfig.additionCowFontInfo;
		Vector3 sizeScale = damageTextCowInfo.textCharacters.get_Item(0).sizeScale;
		Vector3 vector = new Vector3(0f, Mathf.Abs(additionCowFontInfo.cowY / 2048f) * sizeScale.y * globalPosition.globalScale.y * -1f, 0f);
		int count = damageTextCowInfo.Count;
		Vector3 vector2 = animationRuntimeBakedConfig.GetPosition(time) + globalPosition.globalPosition;
		Vector3 vector3 = rootPosition + vector2 + vector;
		Vector3 additionScale = animationRuntimeBakedConfig.GetAdditionScale(time);
		Vector3 additionPosition = animationRuntimeBakedConfig.GetAdditionPosition(time);
		Vector4 one = Vector4.one;
		Vector4 additionSweepColor = animationRuntimeBakedConfig.GetAdditionSweepColor(time);
		float additionSweepInterval = animationRuntimeBakedConfig.GetAdditionSweepInterval(time);
		float additionSweepValue = animationRuntimeBakedConfig.GetAdditionSweepValue(time);
		float additionSweepWidth = animationRuntimeBakedConfig.GetAdditionSweepWidth(time);
		Vector4 additionDarkenColor = animationRuntimeBakedConfig.GetAdditionDarkenColor(time);
		float alpha = globalPosition.globalAlpha * animationRuntimeBakedConfig.GetAdditionAlpha(time);
		float additionFlash = animationRuntimeBakedConfig.GetAdditionFlash(time);
		for (int i = 0; i < count; i++)
		{
			DamageTextCharacter damageTextCharacter = damageTextCowInfo.textCharacters.get_Item(i);
			damageTextCharacter.mainColor = one;
			damageTextCharacter.sweepColor = additionSweepColor;
			damageTextCharacter.sweepInterval = additionSweepInterval;
			damageTextCharacter.sweepValue = additionSweepValue;
			damageTextCharacter.sweepWidth = additionSweepWidth;
			damageTextCharacter.darkenColor = additionDarkenColor;
			damageTextCharacter.alpha = alpha;
			damageTextCharacter.flash = additionFlash;
			Vector3 pos = additionPosition + vector3;
			Vector3 s = new Vector3(damageTextCharacter.uv.x * sizeScale.x * additionScale.x * globalPosition.globalScale.x, damageTextCharacter.uv.y * sizeScale.y * additionScale.y * globalPosition.globalScale.y, 0f) * GetCameraDistanceScale(uiCamera);
			pos *= GetCameraDistanceScale(uiCamera);
			pos.z = 100f;
			damageTextCharacter.matrix = Matrix4x4.TRS(pos, Quaternion.identity, s);
		}
	}

	private static DamageTextCharacter BuildNumber(int uvIndex, DamageTextData damageTextData, TextColor textColor)
	{
		Dictionary<int, UVInfo> textUV = s_rampUV;
		DamageTextAnimationRuntimeBakedConfig animationRuntimeBakedConfig = damageTextData.animationRuntimeBakedConfig;
		DamageTextCharacter damageTextCharacter = ClassManager.Get<DamageTextCharacter>();
		damageTextCharacter.uvIndex = uvIndex;
		damageTextCharacter.rampUvIndex = GetRampUvIndex(damageTextData, out var useRamp);
		damageTextCharacter.useRamp = useRamp;
		damageTextCharacter.colorTop = textColor.colorTop.ToUnityColor();
		damageTextCharacter.colorBot = textColor.colorBot.ToUnityColor();
		GetGlobalDamageTextScale(damageTextData, damageTextCharacter.uvIndex, ref damageTextCharacter.uv.z, ref damageTextCharacter.uv.w, ref damageTextCharacter.uv.x, ref damageTextCharacter.uv.y, ref damageTextCharacter.useSamllTex);
		GetUV(damageTextCharacter.rampUvIndex, textUV, ref damageTextCharacter.rampUV.z, ref damageTextCharacter.rampUV.w, ref damageTextCharacter.rampUV.x, ref damageTextCharacter.rampUV.y);
		damageTextCharacter.spaceX = animationRuntimeBakedConfig.spaceX;
		damageTextCharacter.sizeScale = new Vector3(globalDamageTextScale * 1024f * (float)animationRuntimeBakedConfig.fontSize / 20f, globalDamageTextScale * 2048f * (float)animationRuntimeBakedConfig.fontSize / 20f, 1f);
		damageTextCharacter.characterType = DamageTextCharacterType.Number;
		return damageTextCharacter;
	}

	public static bool GetUV(int index, Dictionary<int, UVInfo> textUV, ref float x, ref float y, ref float w, ref float h)
	{
		if (textUV.TryGetValue(index, out var value))
		{
			x = value.x;
			y = value.y;
			w = value.w;
			h = value.h;
			return true;
		}
		return false;
	}

	public static void BuildNumberArray(DamageTextCowInfo damageTextCowInfo, DamageTextData damageTextData, TextColor textColor)
	{
		int num = damageTextData.value;
		s_numers.Clear();
		int num2 = Digits_Log10(num);
		for (int i = 0; i < num2; i++)
		{
			int uvIndex = GetUvIndex(num % 10, damageTextData.animationRuntimeBakedConfig.fontType);
			s_numers.Push(BuildNumber(uvIndex, damageTextData, textColor));
			num /= 10;
		}
		for (int num3 = s_numers.Count; num3 > 0; num3--)
		{
			damageTextCowInfo.textCharacters.Add(s_numers.Pop());
		}
	}

	public static EDamageTextIndex GetBuffEffect(ElementEffectType elementEffectType)
	{
		return elementEffectType switch
		{
			ElementEffectType.Shield => EDamageTextIndex.Shield, 
			ElementEffectType.SuperArmor => EDamageTextIndex.SuperArmor, 
			ElementEffectType.Invincible => EDamageTextIndex.Invincible, 
			ElementEffectType.Heal => EDamageTextIndex.Treat, 
			ElementEffectType.ReduceCD => EDamageTextIndex.ReduceCD, 
			ElementEffectType.Bleeding => EDamageTextIndex.Bleeding, 
			ElementEffectType.Poisoning => EDamageTextIndex.Poisoning, 
			ElementEffectType.Frozen => EDamageTextIndex.Frozen, 
			ElementEffectType.Vertigo => EDamageTextIndex.Vertigo, 
			ElementEffectType.Mockery => EDamageTextIndex.Mockery, 
			ElementEffectType.Bound => EDamageTextIndex.Bound, 
			_ => EDamageTextIndex.Shield, 
		};
	}

	public static int GetUvIndex(int num, int fontType)
	{
		int num2 = 0;
		switch (fontType)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 14:
		case 15:
		case 16:
		case 17:
			num2 = 15;
			break;
		}
		return num2 + num;
	}

	public static int Digits_Log10(int n)
	{
		if (n != 0)
		{
			return ((n > 0) ? 1 : 2) + (int)Mathf.Log10(Mathf.Abs((float)n));
		}
		return 1;
	}
}
