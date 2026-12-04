using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Game;

public class PathConstant : FrameworkPath
{
	public const string SceneLightmapConfigPath = "Res/01_Scenes/LightmapConfig/";

	public const string CharacterPath = "Res/02_Character/";

	public const string EntityPath = "Res/03_Prefabs/Entity/";

	public const string Live2DPath = "Res/03_Prefabs/Live2D/";

	public const string PlayerBusinessCardPath = "Res/03_Prefabs/UI/PlayerBusinessCard/";

	private const string Live2DUIPath = "Res/03_Prefabs/Live2D/UI/";

	public const string MiniGameAssetRootPath = "Res/03_Prefabs/MiniGame";

	public const string TargetSelectPath = "Res/03_Prefabs/Common/Battle/TargetSelect/";

	public const string BattleCommonPrefabPath = "Res/03_Prefabs/Common/Battle/";

	public const string commonVFXAssetPath = "Res/03_Prefabs/Common/Timeline/common_entity_vfx.playable";

	private const string SpinePath = "Res/03_Prefabs/Spine/UI/";

	private const string EffectPath = "Res/03_Prefabs/Effect/";

	public const string BuffEffectPath = "Res/03_Prefabs/Effect/Buff_Effect/";

	public const string HitEffectPath = "Res/03_Prefabs/Effect/Hit_Effect/";

	public const string UIEffectPath = "Res/03_Prefabs/Effect/UI_Effect/";

	public const string CommonEffectPath = "Res/03_Prefabs/Effect/Common_Effect/";

	public const string ShowRoleEffect = "Res/03_Prefabs/Effect/Common_Effect/FX_Scene_Interactivity01.prefab";

	public const string ComboRangeEffect = "Res/03_Prefabs/Effect/Common_Effect/FX_combo_range.prefab";

	public const string StoryDialogPrefab = "Res/03_Prefabs/UI/Story/StoryLightDialog.prefab";

	private const string PuzzleAdvPrefabPath = "Res/03_Prefabs/UI/PuzzleAdv/";

	private const string SpineAssetPath = "Res/04_ArtModel/Spine/";

	private const string StoryIconSpritePath = "Res/05_Images/Sprite/Icon_StoryItem/";

	public const string PlayerBusinessCardImagePath = "Res/05_Images/Sprite/Icon_PlayerBusinessCard/";

	private const string StoryBackgroundPath = "Res/05_Images/Texture/Story/Background/";

	private const string HUDSpritePath = "Res/05_Images/Sprite/HUD/";

	public const string TableResPath = "Res/11_Tables/";

	public const string NavMeshPath = "Res/12_ModuleCfg/NavMesh/";

	public const string SceneGameplayCfg = "Res/12_ModuleCfg/SceneGamePlay/";

	public const string SkillCfg = "Res/12_ModuleCfg/Skill/";

	public const string StoryCfgPath = "Res/12_ModuleCfg/Story/";

	public const string StoryActionCfgPath = "Res/12_ModuleCfg/StoryAction/StoryAction.bytes";

	public const string BattleSceneCfgPath = "Res/12_ModuleCfg/Battle/BattleSceneConfig.bytes";

	private const string EffectReuseCfgPath = "Res/12_ModuleCfg/Battle/EffectReuseConfig.bytes";

	public const string PushMeshCfgPath = "Res/12_ModuleCfg/Level/PushEntity/";

	public const string HomeLandInteractCfgPath = "Res/12_ModuleCfg/HomeLand/Interact/interact.bytes";

	public const string HomeLandBTCfgPath = "Res/12_ModuleCfg/HomeLand/BehaviorTrees/";

	public const string BehaviacCfgRoot = "Res/13_Behaviac";

	public const string ScriptableObjectPath = "Res/16_ScriptableConfig";

	public const string TimelinePath = "Res/24_Timeline";

	public const string ConfigurableFSMRoot = "Res/25_ConfigurableFSM";

	public const string BehavScriptRoot = "Res/26_BehavScript/";

	public const string BehaviacMetaName = "Behaviac";

	private const string SkeletonDataSuffix = "_SkeletonData.asset";

	public const string GeneralFullScreenFadeOut = "Res/03_Prefabs/UI/Common/GeneralFullScreenFadeOut.prefab";

	public static string GetUnitVideoPath(string roleName, string fileName)
	{
		return "Battle/" + roleName + "/" + fileName;
	}

	public static string GetAtlasSpritePath(string altasName, string spriteName)
	{
		return string.Concat("Res/05_Images/Sprite/", altasName, "/", spriteName + ".png");
	}

	public static string GetTexturePath(string texturePath)
	{
		return "Res/05_Images/Texture/" + texturePath + ".png";
	}

	public static string GetSceneBlockPrefabPath(string originalSceneName, string sceneName, int xId, int zId)
	{
		return "Res/01_Scenes/" + originalSceneName + "/Prefab/" + sceneName + "_" + xId + "_" + zId + ".prefab";
	}

	public static string GetSceneLightmapConfigPath(string configName)
	{
		return "Res/01_Scenes/LightmapConfig/" + configName + ".asset";
	}

	public static string GetCharacterLevelPrefabPath(string prefabName)
	{
		return string.Concat("Res/02_Character/", prefabName, "/m_" + prefabName + ".prefab");
	}

	public static string GetEntityLevelPrefabPath(string prefabName)
	{
		return string.Concat("Res/03_Prefabs/Entity/", prefabName, "/m_" + prefabName + ".prefab");
	}

	public static string GetCharacterStoryPrefabPath(string prefabName)
	{
		return string.Concat("Res/02_Character/", prefabName, "/mst_" + prefabName + ".prefab");
	}

	public static string GetEntityStoryPrefabPath(string prefabName)
	{
		return string.Concat("Res/03_Prefabs/Entity/", prefabName, "/mst_" + prefabName + ".prefab");
	}

	public static string GetEffectPrefabPath(string prefabPath)
	{
		return string.Concat("Res/03_Prefabs/Effect/", prefabPath + ".prefab");
	}

	public static string GetSceneGameplayCfg(string name)
	{
		return "Res/12_ModuleCfg/SceneGamePlay/" + name + ".bytes";
	}

	public static string GetNavMeshCfg(string name)
	{
		return "Res/12_ModuleCfg/NavMesh/" + name + ".bytes";
	}

	public static string GetBehaviacCfg(string name)
	{
		return "Res/13_Behaviac/" + name + ".bson.bytes";
	}

	public static string GetBehaviacMetaPath()
	{
		return "Res/13_Behaviac/meta/Behaviac.meta.bson.bytes";
	}

	public static string GetCharacterBattlePrefabPath(string prefabName)
	{
		return string.Concat("Res/02_Character/", prefabName, "/mb_" + prefabName + ".prefab");
	}

	public static string GetMonsterBattlePrefabPath(string prefabName)
	{
		return string.Concat("Res/03_Prefabs/Entity/", prefabName, "/mb_" + prefabName + ".prefab");
	}

	public static string GetHeroTimelinePath(string roleName, string timelineName)
	{
		return string.Concat("Res/02_Character/", roleName + "/Timeline/", timelineName + ".playable");
	}

	public static string GetMonsterTimelinePath(string roleName, string timelineName)
	{
		return string.Concat("Res/03_Prefabs/Entity/", roleName + "/Timeline/", timelineName + ".playable");
	}

	public static string GetJumpConfigAsset(string name)
	{
		return "Res/16_ScriptableConfig/JumpConfig/" + name + ".asset";
	}

	public static string GetCameraShakeAsset()
	{
		return "Res/16_ScriptableConfig/Level/CameraConfig/CameraShakeAsset.asset";
	}

	public static string GetSkillConfigPath(string name)
	{
		return "Res/12_ModuleCfg/Skill/" + name + ".bytes";
	}

	public static string GetSkillPrefabPath()
	{
		return "Res/12_ModuleCfg/Skill/Prefab.bytes";
	}

	public static string GetSkillSelectPath(string name)
	{
		return "Res/03_Prefabs/Common/Battle/TargetSelect/" + name + ".prefab";
	}

	public static string GetBattleCommonPrefabPath(string name)
	{
		return "Res/03_Prefabs/Common/Battle/" + name + ".prefab";
	}

	public static string GetHeroEffectPath(string roleName, string effectName)
	{
		return string.Concat("Res/02_Character/", roleName, "/Effect/" + effectName + ".prefab");
	}

	public static string GetMonsterEffectPath(string roleName, string effectName)
	{
		return string.Concat("Res/03_Prefabs/Entity/", roleName, "/Effect/" + effectName + ".prefab");
	}

	public static string GetBattleHitEffectPath(string effectName)
	{
		return "Res/03_Prefabs/Effect/Hit_Effect/" + effectName + ".prefab";
	}

	public static string GetBattleSpritePath(string spriteName)
	{
		return "Res/05_Images/Sprite/" + "UIBattle/" + spriteName + ".png";
	}

	public static string GetStoryCfgPath(string language, string storyName)
	{
		return "Res/12_ModuleCfg/Story/" + language + "/" + storyName + ".bytes";
	}

	public static string GetHUDConfigPath()
	{
		return "Res/16_ScriptableConfig" + "/Battle/HUDConfig/BattleHUDAsset.asset";
	}

	public static string GetBulletConfigPath()
	{
		return "Res/16_ScriptableConfig" + "/Battle/BulletConfig/BattleBulletAsset.asset";
	}

	public static string GetBattleCameraCurvePath(string roleName, string rCurveName)
	{
		return string.Concat("Res/16_ScriptableConfig", "/Battle/CameraConfig/", roleName + "/" + rCurveName, ".asset");
	}

	public static string GetBattleAnimationMoveCurvePath(string rCurveName)
	{
		return "Res/16_ScriptableConfig" + "/Battle/AnimationMoveConfig/" + rCurveName + ".asset";
	}

	public static string GetStoryCameraCurvePath(string rCurveName)
	{
		return "Res/16_ScriptableConfig" + "/Story/CameraConfig/" + rCurveName + ".asset";
	}

	public static string GetStateMachineConfigPath(string fileNameWithShortDir)
	{
		return "Res/25_ConfigurableFSM/" + fileNameWithShortDir + ".bytes";
	}

	public static string GetCharacterEffectReuseConfigPath()
	{
		return "Res/12_ModuleCfg/Battle/EffectReuseConfig.bytes";
	}

	public static string GetCharacterEffectPreloadConfigPath()
	{
		return "Res/16_ScriptableConfig/Battle/EffectReuse/EffectPreload.asset";
	}

	public static string GetLive2DPath(string name)
	{
		return "Res/03_Prefabs/Live2D/UI/mlu_" + name + ".prefab";
	}

	public static string GetHeroWidgetPath(string roleName, string widgetName)
	{
		if (string.IsNullOrEmpty(widgetName))
		{
			return string.Empty;
		}
		return "Res/02_Character/" + roleName + "/Widget/mb_" + widgetName + ".prefab";
	}

	public static string GetEntityVFXAssetPath(bool isCharacter, string entityName)
	{
		if (isCharacter)
		{
			return "Res/02_Character/" + entityName + "/Timeline/" + entityName + ".playable";
		}
		return "Res/03_Prefabs/Entity/" + entityName + "/Timeline/" + entityName + ".playable";
	}

	public static string GetStoryTimelinePath(string name)
	{
		return "Res/24_Timeline/Story/" + name + ".playable";
	}

	public static string GetMiniGameAsset(GameplayAreaType areaType, string name)
	{
		return "Res/03_Prefabs/MiniGame/" + areaType.ToString() + "/" + name + ".prefab";
	}

	public static string GetBehavScriptPath(string behavScriptName)
	{
		return "Res/26_BehavScript/" + behavScriptName + ".bytes";
	}

	public static string GetStoryBackground(string name)
	{
		return "Res/05_Images/Texture/Story/Background/" + name + ".png";
	}

	public static string GetSpineAssetPath(string name)
	{
		return "Res/04_ArtModel/Spine/" + name + "/" + name + "_SkeletonData.asset";
	}

	public static string GetSpinePrefabPath(string name)
	{
		return "Res/03_Prefabs/Spine/UI/msu_" + name + ".prefab";
	}

	public static string GetBuffEffectPath(string name)
	{
		return "Res/03_Prefabs/Effect/Buff_Effect/" + name + ".prefab";
	}

	public static string GetUIEffectPath(string name)
	{
		return "Res/03_Prefabs/Effect/UI_Effect/" + name + ".prefab";
	}

	public static string GetStoryIconPath(string name)
	{
		return "Res/05_Images/Sprite/Icon_StoryItem/" + name + ".png";
	}

	public static string GetPushMeshPath(string levelId, string name)
	{
		return "Res/12_ModuleCfg/Level/PushEntity/" + levelId + "/" + name + ".bytes";
	}

	public static string GetPuzzleAdvPrefabPath(string name)
	{
		return "Res/03_Prefabs/UI/PuzzleAdv/" + name + ".prefab";
	}

	public static string GetMemoryBookPath(string name)
	{
		return "Res/03_Prefabs/Memory/" + name;
	}

	public static string GetHeroStarImagePath(string imageName)
	{
		return "Res/05_Images/Sprite/" + "ComImage/" + imageName + ".png";
	}

	public static string GetHomeLandInteractPath()
	{
		return "Res/12_ModuleCfg/HomeLand/Interact/interact.bytes";
	}

	public static string GetHomeLandBtConfigPath(string name)
	{
		return "Res/12_ModuleCfg/HomeLand/BehaviorTrees/" + name + ".bytes";
	}

	public static string GetHUDSpritePath(string spriteName)
	{
		return string.Concat("Res/05_Images/Sprite/HUD/", spriteName + ".png");
	}
}
