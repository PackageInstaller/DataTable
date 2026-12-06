using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class EffectDefine
{
	public enum EffectType
	{
		Other = 2,
		Always = 3,
		Always2 = 4,
		Dead = 5,
		Start = 6,
		Ready = 13,
		Shiled = 14,
		ShiledCrack = 15,
		ShiledRepair = 16,
		Move = 17,
		AlwaysOnFoot = 18
	}

	public const string EFFECT_DIR = "Effect/RoleEffects/";

	public const string BATTLEFILED_EFFECT_DIR = "Effect/BattleFieldEffect/";

	public const string NULL_EFFECT = "Null Effect";

	public const string EFFECT_SHIELD_TEST = "VFX_Shield00";

	public const string EFFECT_SHIELD_CRACK_TEST = "VFX_Shield_crack";

	public const string EFFECT_SHIELD_REPAIR = "VFX_Shield_Repair_new";

	public const string EFFECT_DUST = "VFX_Dust01";

	public const string EFFECT_AIR_DUST = "VFX_airDash";

	public const string EFFECT_HEALING = "VFX_healing";

	public const string EFFECT_BOMB = "VFX_Bomb01";

	public static string[] PRELOAD_ROLE_EFFECTS = new string[6] { "VFX_healing", "VFX_Bomb01", "VFX_Shield_crack", "VFX_Shield00", "VFX_Dust01", "VFX_airDash" };

	public const string EFFECT_GOAL_GRID_REACH = "Effect/BattleFieldEffect/dige_zhiding.prefab";

	public const string EFFECT_BATTLE_START_BTN = "Effect/UIEffect/tishi_kaishi.prefab";

	public const string UI_EFFECT_DIR = "Effect/UIEffect/";

	public const string ATTACK_SIGN = "Aim_normal";

	public const string ATTACK_WEAKNESS_SIGN = "Aim_weak";

	public const string REPAIR_SIGN = "quan_miaozhun_1";

	public const string EFFECT_SKILL_TIP = "effect_ui_skiltips";

	public const string EFFECT_SKILL_READY = "effect_ui_skilready";

	public const string EFFECT_UI_BS = "effect_ui_bs";

	public const string EFFECT_UI_AUTO = "effect_ui_auto";

	public const string WEAKNESS_EFF = "VFX_weakness";

	public const float DEFAULT_DURATION = 5f;

	public static string[] PRELOAD_UI_EFFECTS = new string[2] { "Aim_normal", "quan_miaozhun_1" };

	public static string[] EffectMapKeys = new string[9] { "always", "always2", "die", "start", "ready", "shiled", "shiled_crack", "shiled_repair", "move" };

	private static StringBuilder _sb = new StringBuilder();

	public static string GetExcelColumnName(EffectType type)
	{
		return type switch
		{
			EffectType.Always => "always", 
			EffectType.Always2 => "always2", 
			EffectType.AlwaysOnFoot => "always_on_foot", 
			EffectType.Dead => "die", 
			EffectType.Start => "start", 
			EffectType.Ready => "ready", 
			EffectType.Shiled => "shiled", 
			EffectType.ShiledCrack => "shiled_crack", 
			EffectType.ShiledRepair => "shiled_repair", 
			EffectType.Move => "move", 
			_ => string.Empty, 
		};
	}

	private static GameObject GetSelectSignBySize(Vector2Int size, string prefabPrefix)
	{
		_sb.Clear();
		_sb.Append("Effect/BattleFieldEffect/");
		_sb.Append(prefabPrefix);
		_sb.Append(size.x);
		_sb.Append("_");
		_sb.Append(size.y);
		_sb.Append(".prefab");
		string path = _sb.ToString();
		GameObject gameObject = WMResources.Load<GameObject>(path);
		if (gameObject == null)
		{
			_sb.Clear();
			_sb.Append("Effect/BattleFieldEffect/");
			_sb.Append(prefabPrefix);
			_sb.Append("1_1.prefab");
			return Object.Instantiate(WMResources.Load<GameObject>(_sb.ToString()));
		}
		return Object.Instantiate(gameObject);
	}

	public static GameObject GetSelectCubeEffBySize(Vector2Int size)
	{
		return GetSelectSignBySize(Vector2Int.one, "map_choice_");
	}

	public static GameObject GetSelectCubeGreenEffBySize(Vector2Int size)
	{
		return GetSelectSignBySize(Vector2Int.one, "map_friendly_");
	}

	public static GameObject GetAttackableSignBySize(Vector2Int size)
	{
		return GetSelectSignBySize(size, "map_targe_");
	}

	public static GameObject GetSkillSelectSignBySize(Vector2Int size)
	{
		return GetSelectSignBySize(size, "map_skill_");
	}

	public static string GetShieldHitEffectName(string hitEffectName)
	{
		if (!LogicCache.DicHitEffectOnShield.ContainsKey(hitEffectName))
		{
			return hitEffectName;
		}
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicHitEffectOnShield.get_Item(hitEffectName);
		return readOnlyDictionary.get_Item("effect_on_shield");
	}

	public static string GetEffectNameFromPath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return string.Empty;
		}
		string[] array = path.Split('/');
		string[] array2 = array[array.Length - 1].Split('.');
		return array2[0];
	}
}
