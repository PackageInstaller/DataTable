using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIBattle
{
	private const string AtlasName = "UIBattle";

	public static readonly Color WeaknessShieldIconDarkColor = new Color(77f / 255f, 77f / 255f, 77f / 255f, 1f);

	public const string HeroHpBarBg = "Res/05_Images/Sprite/UIBattle/HpBar_Player_1.png";

	public const string HeroHpBarFill = "Res/05_Images/Sprite/UIBattle/HpBar_Player_2.png";

	public const string MonsterHpBarBg = "Res/05_Images/Sprite/UIBattle/HpBar_Monster_1.png";

	public const string MonsterHpBarFill = "Res/05_Images/Sprite/UIBattle/HpBar_Monster_2.png";

	public const string StrikeEnemyLoadingEffect = "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight.prefab";

	public const string NormalLoadingEffect = "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight.prefab";

	public const string StrikeSelfLoadingEffect = "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterFight_02.prefab";

	public const float MaxHpBarScale = 1.5f;

	public const float MinHpBarLength = 0.3f;

	public const float MinHpBarScale = 0.5f;

	public const float MaxHpBarLength = 10f;

	public const string PlayerHpBar = "Res/03_Prefabs/UI/Battle/UIN_PlayerHpBar.prefab";

	public const string MonsterHpBar = "Res/03_Prefabs/UI/Battle/UIN_MonsterHpBar.prefab";

	public const string BossHpBar = "Res/03_Prefabs/UI/Battle/UIN_BossHpBar.prefab";

	public const float OrderMoveSpeed = 0.1f;

	public const float OrderMainHideSpeed = 0.1f;

	public const float OrderMainShowSpeed = 0.1f;

	public const float BossSkillOrderMoveSpeed = 0.1f;

	public const float BossSkillOrderFadeInSpeed = 0.1f;

	public const float BossSkillOrderFadeOutSpeed = 0.1f;

	public const float SkillJoystickLongPressTime = 1f;

	public const float SkillJoystickLongPressThreshold = 400f;

	public static Vector2 SkillJoystickLongPressPos = new Vector2(-10f, 114f);

	public const float BossHpBarEffectLength = 0.03f;

	public static readonly EAttributeType[] DetailAttr = new EAttributeType[5]
	{
		EAttributeType.Atk,
		EAttributeType.Def,
		EAttributeType.Crit,
		EAttributeType.CritDamage,
		EAttributeType.Speed
	};

	public const int DebuffTag = 1002;

	public const float SpriteHudScale = 2f;

	public const float HudContinuousTimeThreshold = 0.5f;

	public const float HudContinuousOffsetRange = 0.3f;

	public const float HudMaxOffset = 1f;

	public const int HudMaxCountInFrame = 2;

	public const float WeaknessBreakEffectDuration = 1f;

	public static string SkillCdDesc => UIAPI.GetText(1000043);

	public static string SkillWeakDesc => UIAPI.GetText(1000044);

	public static string SkillCostDesc => UIAPI.GetText(1000045);

	public static string GetWeakNessIcon(EWeaknessType type)
	{
		return type switch
		{
			EWeaknessType.Physical => "Res/05_Images/Sprite/Icon_Type/Monster_ElementType_01.png", 
			EWeaknessType.Magic => "Res/05_Images/Sprite/Icon_Type/Monster_ElementType_02.png", 
			EWeaknessType.Ice => "Res/05_Images/Sprite/Icon_Type/Monster_ElementType_03.png", 
			EWeaknessType.Fire => "Res/05_Images/Sprite/Icon_Type/Monster_ElementType_04.png", 
			EWeaknessType.Electricity => "Res/05_Images/Sprite/Icon_Type/Monster_ElementType_05.png", 
			_ => string.Empty, 
		};
	}

	public static string GetWeakNessShieldIcon(EWeaknessType type)
	{
		string text = type switch
		{
			EWeaknessType.Physical => "Shield_Monster_1", 
			EWeaknessType.Magic => "Shield_Monster_2", 
			EWeaknessType.Ice => "Shield_Monster_3", 
			EWeaknessType.Fire => "Shield_Monster_4", 
			EWeaknessType.Electricity => "Shield_Monster_5", 
			_ => "", 
		};
		if (!string.IsNullOrEmpty(text))
		{
			return PathConstant.GetBattleSpritePath(text);
		}
		return "";
	}

	public static string GetWeakNessShieldEffect(EWeaknessType type)
	{
		string text = type switch
		{
			EWeaknessType.Physical => "FX_UI_ruodianxuanzhong_05", 
			EWeaknessType.Magic => "FX_UI_ruodianxuanzhong_04", 
			EWeaknessType.Ice => "FX_UI_ruodianxuanzhong_03", 
			EWeaknessType.Fire => "FX_UI_ruodianxuanzhong_02", 
			EWeaknessType.Electricity => "FX_UI_ruodianxuanzhong_01", 
			_ => "", 
		};
		if (!string.IsNullOrEmpty(text))
		{
			return "Res/03_Prefabs/Effect/UI_Effect/" + text + ".prefab";
		}
		return "";
	}

	public static string GetBuffLastRoundText(int round)
	{
		if (round < 0)
		{
			return "∞";
		}
		return round.ToString();
	}

	public static string GetHeroClassIcon(int heroClass)
	{
		return heroClass switch
		{
			1 => "Res/05_Images/Sprite/UIBattle/HeroClass_1.png", 
			2 => "Res/05_Images/Sprite/UIBattle/HeroClass_2.png", 
			3 => "Res/05_Images/Sprite/UIBattle/HeroClass_3.png", 
			_ => "", 
		};
	}

	public static string GetHeroElementTypeIcon(int heroElementType)
	{
		return heroElementType switch
		{
			1 => "Res/05_Images/Sprite/UIBattle/HeroElementType_1.png", 
			2 => "Res/05_Images/Sprite/UIBattle/HeroElementType_2.png", 
			3 => "Res/05_Images/Sprite/UIBattle/HeroElementType_3.png", 
			4 => "Res/05_Images/Sprite/UIBattle/HeroElementType_4.png", 
			5 => "Res/05_Images/Sprite/UIBattle/HeroElementType_5.png", 
			_ => "", 
		};
	}

	public static string GetLvText(int lv)
	{
		return $"LV.{lv.ToString()}";
	}

	public static string GetSkillCostStr(int cost)
	{
		if (cost <= 0)
		{
			return UIAPI.GetText(1000040);
		}
		return cost.ToString();
	}

	public static string GetSkillCdStr(int curCd, int skillCd)
	{
		if (skillCd <= 0)
		{
			return UIAPI.GetText(1000040);
		}
		return string.Format(UIAPI.GetText(1000041), curCd, skillCd);
	}

	public static string GetSkillLvStr(int lv)
	{
		return string.Format(UIAPI.GetText(1000042), lv);
	}

	public static string GetAccelerateIcon(bool isAccelerate)
	{
		if (!isAccelerate)
		{
			return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_DoubleSpeed_1");
		}
		return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_DoubleSpeed_1");
	}

	public static string GetSkipCloseUpIcon(bool isSkipCloseUp)
	{
		if (!isSkipCloseUp)
		{
			return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_DoubleSpeed_1");
		}
		return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_DoubleSpeed_1");
	}

	public static string GetAutoBattleIcon(bool isAuto)
	{
		if (!isAuto)
		{
			return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_Auto_1");
		}
		return PathConstant.GetAtlasSpritePath("UIBattle", "BattleUI_Auto_2");
	}

	public static string GetSkillElementIcon(int configDamageType)
	{
		return GetSkillElementIcon((EDamageType)(1 << configDamageType));
	}

	public static string GetSkillElementIcon(EDamageType damageType)
	{
		return damageType switch
		{
			EDamageType.Physical => "Res/05_Images/Sprite/UIBattle/BattleUI_SkillCircle_Physical.png", 
			EDamageType.Magic => "Res/05_Images/Sprite/UIBattle/BattleUI_SkillCircle_Magic.png", 
			EDamageType.Fire => "Res/05_Images/Sprite/UIBattle/BattleUI_SkillCircle_Fire.png", 
			EDamageType.Ice => "Res/05_Images/Sprite/UIBattle/BattleUI_SkillCircle_Ice.png", 
			EDamageType.Electricity => "Res/05_Images/Sprite/UIBattle/BattleUI_SkillCircle_Electricity.png", 
			_ => "", 
		};
	}

	public static string GetBuffTipDesc(string buffName, string buffDesc)
	{
		return $"[{buffName}]\u00a0{buffDesc}";
	}

	public static string GetBigSkillElementEffect(EDamageType damageType)
	{
		string text = damageType switch
		{
			EDamageType.Physical => "FX_UI_dazhaoanjian_wuli", 
			EDamageType.Magic => "FX_UI_dazhaoanjian_mofa", 
			EDamageType.Fire => "FX_UI_dazhaoanjian_huo", 
			EDamageType.Ice => "FX_UI_dazhaoanjian_bing", 
			EDamageType.Electricity => "FX_UI_dazhaoanjian_lei", 
			_ => "", 
		};
		if (!string.IsNullOrEmpty(text))
		{
			return "Res/03_Prefabs/Effect/UI_Effect/" + text + ".prefab";
		}
		return "";
	}
}
