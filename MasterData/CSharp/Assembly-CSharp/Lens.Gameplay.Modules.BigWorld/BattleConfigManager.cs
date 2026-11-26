using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld;
using Gameplay.Modules.BigWorld.Config;
using Gameplay.Modules.BigWorld.Config.Data;
using Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;
using JetBrains.Annotations;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Tools.WeaknessRatio;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleConfigManager : Singleton<BattleConfigManager>
{
	public delegate void LoadAsset(string assetName, Action<UnityEngine.Object> callback);

	public readonly string tableConfigPath = "Config/Table/Battle";

	public readonly string tableConfigPathNonBattle = "Config/Table/non_battle";

	public readonly string langTableConfigPath = "Config/Table/Lang";

	public readonly string tableExtension = ".bytes";

	private const string SETTINGS_PATH = "Config/ast_characterCommonControlSO.asset";

	private const string KIBO_CATCH_AIM_ASSIST_CONFIG_PATH = "Config/ast_kiboCatchAimAssistConfig.asset";

	private const string BATTLE_CONFIG_PATH = "Config/Battle/ast_globalBattleConfig.asset";

	private const string FX_RANDOM_CFGPATH = "Config/Battle/ast_FXRandomConfig.asset";

	private const string SkillPreloadCommonConfig = "Config/Battle/ast_SkillPreloadCommonConfig.asset";

	private const string ANIMATOR_TIMELINE_AUDIO_GROUP_CONFIG = "Config/Battle/ast_animatorTimelineAudioGroups.asset";

	private BattleConfigData m_data;

	private CharacterCommonControlSO m_characterCommonControlConfig;

	private KiboCatchAimAssistConfigSO m_kiboCatchAimAssistConfig;

	private readonly KiboCatchAimAssistRuntimeConfig m_kiboCatchAimAssistRuntimeConfig = new KiboCatchAimAssistRuntimeConfig();

	private DissolveConfig m_dissolveConfig;

	private WeaknessRatioSO m_weaknessRatioConfig;

	private ElementFormulaData m_elementFormulaConfig;

	private KnockBackConfig m_knockData;

	private JumpConfig m_jumpData;

	private TableData m_tableData;

	private FXRandomConfig m_fxRandomConfig;

	private DamageEffect m_damageEffect;

	private EntityPreloadConfig m_entityPreloadConfig;

	private PetSkillCastPosAdaptive m_PetSkillPerfectLocationConfig;

	private AnimatorTimelineAudioGroupConfig m_animatorTimelineAudioGroupConfig;

	[CanBeNull]
	private SkillPreloadCommonConfig m_skillPreloadCommonConfig;

	private WeaponPositionParsedData m_weaponPositionParsedData;

	private List<AssetOperation> m_configHandles = new List<AssetOperation>();

	private bool m_Initialized;

	public static SkillPreloadCommonConfig skillPreloadCommonConfig => Singleton<BattleConfigManager>.p_instance.m_skillPreloadCommonConfig;

	public new static BattleConfigManager Instance => Singleton<BattleConfigManager>.p_instance;

	public static BattleConfigData Data => Singleton<BattleConfigManager>.p_instance.m_data;

	public static KnockBackConfig KnockData => Singleton<BattleConfigManager>.p_instance.m_knockData;

	public static JumpConfig jumpData => Singleton<BattleConfigManager>.p_instance.m_jumpData;

	public static FXRandomConfig FXRandomConfig => Singleton<BattleConfigManager>.p_instance.m_fxRandomConfig;

	public static ElementFormulaData elementFormulaConfig => Singleton<BattleConfigManager>.p_instance.m_elementFormulaConfig;

	public static DamageEffect damageEffect => Singleton<BattleConfigManager>.p_instance.m_damageEffect;

	public static AnimatorTimelineAudioGroupConfig AnimatorTimelineAudioGroupConfig => Singleton<BattleConfigManager>.p_instance.m_animatorTimelineAudioGroupConfig;

	public static EntityPreloadConfig EntityPreloadConfig => Singleton<BattleConfigManager>.p_instance.m_entityPreloadConfig;

	public static PetSkillCastPosAdaptive PetSkillPerfectLocationConfig => Singleton<BattleConfigManager>.p_instance.m_PetSkillPerfectLocationConfig;

	public static TableData tableData => Singleton<BattleConfigManager>.p_instance.m_tableData;

	public override void Initialize(Options options = null)
	{
		LoadData();
		LoadWeaponPositionData();
		m_Initialized = true;
		_ = Macro.isDebugMode;
	}

	public async Task Initialize(Action loadOverHandler, Options options = null)
	{
		LoadData();
		LoadWeaponPositionData();
	}

	private void LoadWeaponPositionData()
	{
		m_weaponPositionParsedData = new WeaponPositionParsedData();
		m_weaponPositionParsedData.dic = new MyDictionary<int, MyDictionary<string, int>>();
		foreach (KeyValuePair<int, TDWeaponPosition> item in TDBaseTable<TDWeaponPositionTable, TDWeaponPosition, int>.GetInstance())
		{
			TDWeaponPosition value = item.Value;
			MyDictionary<string, int> myDictionary = new MyDictionary<string, int>();
			foreach (KeyValuePair<string, int> item2 in value.stateParameterBattle)
			{
				myDictionary.Add(item2.Key, item2.Value);
			}
			m_weaponPositionParsedData.dic.Add(item.Key, myDictionary);
		}
	}

	public static WeaponPositionParsedData GetWeaponPositionData()
	{
		if (Singleton<BattleConfigManager>.p_instance == null)
		{
			return null;
		}
		if (Singleton<BattleConfigManager>.p_instance.m_weaponPositionParsedData == null)
		{
			Singleton<BattleConfigManager>.p_instance.LoadWeaponPositionData();
		}
		return Singleton<BattleConfigManager>.p_instance.m_weaponPositionParsedData;
	}

	private void LoadData()
	{
		ExternalManager.LoadAssetSyncNew<BattleConfigData>("Config/Battle/ast_globalBattleConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_data = o as BattleConfigData;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<AnimatorTimelineAudioGroupConfig>("Config/Battle/ast_animatorTimelineAudioGroups.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_animatorTimelineAudioGroupConfig = o as AnimatorTimelineAudioGroupConfig;
			m_configHandles.Add(h);
		});
		AssetOperation item = AssetManager.Instance.LoadAssetSync<UnityEngine.Object>("Config/Battle/ast_SkillPreloadCommonConfig.asset", EAssetOperationModule.Battle);
		if (item.Success)
		{
			m_skillPreloadCommonConfig = item.GetAsset<SkillPreloadCommonConfig>();
			m_skillPreloadCommonConfig?.Init();
			m_configHandles.Add(item);
		}
		ExternalManager.LoadAssetSyncNew<FXRandomConfig>("Config/Battle/ast_FXRandomConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_fxRandomConfig = o as FXRandomConfig;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<KnockBackConfig>("Config/Battle/ast_battleKnockBackConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_knockData = o as KnockBackConfig;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<JumpConfig>("Config/Battle/ast_battleJumpConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_jumpData = o as JumpConfig;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<CharacterCommonControlSO>("Config/ast_characterCommonControlSO.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_characterCommonControlConfig = o as CharacterCommonControlSO;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<KiboCatchAimAssistConfigSO>("Config/ast_kiboCatchAimAssistConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_kiboCatchAimAssistConfig = o as KiboCatchAimAssistConfigSO;
			m_kiboCatchAimAssistRuntimeConfig.Disable();
			KiboCatchAimAssistSetting.Refresh();
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<DissolveConfig>("Config/Battle/ast_deadDissolveConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_dissolveConfig = o as DissolveConfig;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<WeaknessRatioSO>("Config/Battle/ast_weaknessRatioConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_weaknessRatioConfig = o as WeaknessRatioSO;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<ElementFormulaData>("Config/Battle/ast_elementFormulaConfig.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_elementFormulaConfig = o as ElementFormulaData;
			m_elementFormulaConfig.Init();
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<DamageEffect>("Config/Battle/ast_damageEffect.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_damageEffect = o as DamageEffect;
			m_configHandles.Add(h);
		});
		ExternalManager.LoadAssetSyncNew<DamageEffect>("Config/Battle/ast_PetSkillCastPosAdaptive.asset", (UnityEngine.Object o, AssetOperation h) =>
		{
			m_PetSkillPerfectLocationConfig = o as PetSkillCastPosAdaptive;
			m_configHandles.Add(h);
		});
	}

	public static CharacterCommonControlSO GetCharacterCommonControlConfig()
	{
		return Singleton<BattleConfigManager>.p_instance.m_characterCommonControlConfig;
	}

	public static KiboCatchAimAssistRuntimeConfig GetKiboCatchAimAssistConfig()
	{
		return Singleton<BattleConfigManager>.p_instance.m_kiboCatchAimAssistRuntimeConfig;
	}

	public static bool ApplyKiboCatchAimAssistPreset(EAimAssistPlatform platform, EAimAssistStrength strength)
	{
		if (Singleton<BattleConfigManager>.p_instance == null)
		{
			return false;
		}
		KiboCatchAimAssistPreset kiboCatchAimAssistPreset = Singleton<BattleConfigManager>.p_instance.m_kiboCatchAimAssistConfig?.GetPreset(platform, strength);
		if (kiboCatchAimAssistPreset == null)
		{
			return false;
		}
		Singleton<BattleConfigManager>.p_instance.m_kiboCatchAimAssistRuntimeConfig.ApplyPreset(kiboCatchAimAssistPreset);
		return true;
	}

	public static void DisableKiboCatchAimAssist()
	{
		if (Singleton<BattleConfigManager>.p_instance != null)
		{
			Singleton<BattleConfigManager>.p_instance.m_kiboCatchAimAssistRuntimeConfig.Disable();
		}
	}

	public static DissolveConfig GetDissolveConfig()
	{
		return Singleton<BattleConfigManager>.p_instance.m_dissolveConfig;
	}

	public static float GetWeaknessRatio(PreciseCollisionType collisionType, int unitId)
	{
		WeaknessRatioSO weaknessRatioConfig = Singleton<BattleConfigManager>.p_instance.m_weaknessRatioConfig;
		WeaknessRatioUnit weaknessRatioUnit = weaknessRatioConfig.GetWeaknessRatioUnit(unitId);
		if (weaknessRatioUnit != null && weaknessRatioUnit.GetWeaknessRatio(collisionType, out var weaknessRatio))
		{
			return weaknessRatio;
		}
		if (weaknessRatioConfig.defaultWeaknessRatio.GetWeaknessRatio(collisionType, out weaknessRatio))
		{
			return weaknessRatio;
		}
		return 1f;
	}

	public static int GetPreloadPriority(PreloadComponent component)
	{
		return Singleton<BattleConfigManager>.p_instance.m_entityPreloadConfig.GetPriority(component.GetType());
	}

	public static int GetPreloadPriority(Type componentType)
	{
		return Singleton<BattleConfigManager>.p_instance.m_entityPreloadConfig.GetPriority(componentType);
	}

	public static TableData Get()
	{
		return Singleton<BattleConfigManager>.p_instance.m_tableData;
	}

	public static BattleConfigData GetBattleConfigData()
	{
		return Singleton<BattleConfigManager>.p_instance.m_data;
	}

	public static void ReloadData()
	{
		Singleton<BattleConfigManager>.p_instance?.LoadData();
	}

	private object Deserialize(byte[] bytes)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		MemoryStream memoryStream = new MemoryStream(bytes);
		object result = binaryFormatter.Deserialize(memoryStream);
		memoryStream.Close();
		return result;
	}

	public override void Dispose()
	{
		m_weaponPositionParsedData = null;
		m_tableData = null;
		m_data = null;
		base.Dispose();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		if (m_Initialized)
		{
			ReloadData();
		}
	}

	public override void ExitGame()
	{
		base.ExitGame();
	}

	public void ExitGameClearConfig()
	{
		m_data = null;
		m_characterCommonControlConfig = null;
		m_kiboCatchAimAssistConfig = null;
		m_kiboCatchAimAssistRuntimeConfig.Disable();
		m_dissolveConfig = null;
		m_weaknessRatioConfig = null;
		m_elementFormulaConfig = null;
		m_knockData = null;
		m_jumpData = null;
		m_tableData = null;
		m_fxRandomConfig = null;
		m_damageEffect = null;
		m_entityPreloadConfig = null;
		m_animatorTimelineAudioGroupConfig = null;
		m_weaponPositionParsedData = null;
		foreach (AssetOperation configHandle in m_configHandles)
		{
			configHandle.Dispose();
		}
		m_configHandles.Clear();
	}
}
