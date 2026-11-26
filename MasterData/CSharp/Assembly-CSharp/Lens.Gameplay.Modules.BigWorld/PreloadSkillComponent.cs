using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadSkillComponent : PreloadComponent
{
	private struct SkillInfo
	{
		public int skilLSlot;
	}

	private Dictionary<int, SkillInfo> m_skillConfigStoreDic = new Dictionary<int, SkillInfo>();

	private List<string> m_skillPath = new List<string>();

	private int m_weaponSkinId;

	private const string s_skill_path = "Config/Battle/SkillList/skill_control_{0}.asset";

	private static Dictionary<int, string> s_skillPathDic = new Dictionary<int, string>();

	public bool preloadSkillAnimation = true;

	private ESkillPreloadPhase m_skillPreloadPhase;

	private bool m_configLoaded;

	private bool m_resourcesBuilding;

	private AliveData m_aliveData;

	private static List<int> s_skillTagList;

	private static int SKILL_PRELOAD_PRIORITY => ResStrategyMgr.preloadSkill.preloadPriority;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	protected EEntityType entityType { get; private set; }

	public override string className => "PreloadSkillComponent";

	public LoadPriority configPriority { get; protected set; }

	public bool isMainControl { get; private set; } = true;

	public bool ConfigLoaded => m_configLoaded;

	public void InitPriority(EEntityType entityType, bool isMainControl)
	{
		LoadPriority loadPriority = Priority;
		Priority = GetSkillEffectPriority(entityType, isMainControl);
		configPriority = GetSkillConfigPriority(entityType, isMainControl);
		if (configPriority < loadPriority)
		{
			configPriority = loadPriority;
		}
		this.isMainControl = isMainControl;
	}

	private LoadPriority GetSkillConfigPriority(EEntityType entityType, bool isMainControl)
	{
		LoadPriority result = Priority;
		switch (entityType)
		{
		case EEntityType.KiBoBoss:
		case EEntityType.KiBoMonster:
		case EEntityType.KiBo:
			result = AssetLoadPriority.GetPriority("Battle_Monster_Skill_Config");
			break;
		case EEntityType.Hero:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherHero_Skill_Config") : AssetLoadPriority.GetPriority("Battle_Hero_Skill_Config"));
			break;
		case EEntityType.Pet:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherPet_Skill_Config") : AssetLoadPriority.GetPriority("Battle_Pet_Skill_Config"));
			break;
		case EEntityType.Mount:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherMount_Skill_Config") : AssetLoadPriority.GetPriority("Battle_Mount_Skill_Config"));
			break;
		case EEntityType.Item:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherHero_Skill_Config") : AssetLoadPriority.GetPriority("Battle_Hero_Skill_Config"));
			break;
		case EEntityType.WorldItem:
			result = AssetLoadPriority.GetPriority("Battle_WorldItem_Skill_Config");
			break;
		}
		return result;
	}

	private LoadPriority GetSkillEffectPriority(EEntityType entityType, bool isMainControl)
	{
		LoadPriority result = Priority;
		switch (entityType)
		{
		case EEntityType.KiBoBoss:
		case EEntityType.KiBoMonster:
		case EEntityType.KiBo:
			result = AssetLoadPriority.GetPriority("Battle_Monster_Skill_Effect");
			break;
		case EEntityType.Hero:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherHero_Skill_Effect") : AssetLoadPriority.GetPriority("Battle_Hero_Skill_Effect"));
			break;
		case EEntityType.Pet:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherPet_Skill_Effect") : AssetLoadPriority.GetPriority("Battle_Pet_Skill_Effect"));
			break;
		case EEntityType.Mount:
			result = ((!isMainControl) ? AssetLoadPriority.GetPriority("Battle_OtherMount_Skill_Effect") : AssetLoadPriority.GetPriority("Battle_Mount_Skill_Effect"));
			break;
		case EEntityType.WorldItem:
			result = AssetLoadPriority.GetPriority("Battle_WorldItem_Skill_Effect");
			break;
		}
		return result;
	}

	public void PreloadSkill(AliveData aliveData, Action onStoreOver)
	{
		if (aliveData.skillProperty == null)
		{
			onStoreOver?.Invoke();
			return;
		}
		UpdateSkillTagList();
		m_aliveData = aliveData;
		entityType = aliveData.entityType;
		EntityID = aliveData.entityId;
		m_weaponSkinId = WeaponSkinHelper.GetWeaponSkinId(aliveData);
		InitPriority(entityType, aliveData.isMainControl);
		SkillInitData skillInitData = aliveData.skillProperty.skillInitData;
		AddToSkillConfigStoreDic(skillInitData.attackSkillId, 1);
		int intVal = TDGameTable.GetData("LINK_SKILL").intVal;
		if (aliveData.entityType == EEntityType.Hero && intVal > 0)
		{
			skillInitData.passiveSkillList.Add(new SkillBaseData
			{
				skillSlot = 0,
				skillId = intVal,
				skillLevel = 1
			});
		}
		AddToSkillConfigStoreDic(skillInitData.skillList);
		AddToSkillConfigStoreDic(skillInitData.passiveSkillList);
		AddToSkillConfigStoreDic(skillInitData.backupSkillList);
		AddToSkillConfigStoreDic(skillInitData.popperPartySkillList);
		AddToSkillConfigStoreDic(skillInitData.kiBoVersusSkillList);
		Dictionary<int, int> weaponList = aliveData.weaponProperty.weaponList;
		if (weaponList != null)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, int> item in weaponList)
			{
				AddToSkillConfigStoreDic(item.Key, 0);
			}
		}
		List<int> skills = aliveData.accessoryProperty.skills;
		if (skills != null)
		{
			foreach (int item2 in skills)
			{
				AddToSkillConfigStoreDic(item2, 0);
			}
		}
		BuildSkillConfig(onStoreOver);
	}

	public void PreloadSkill(int skillId, int _entityID, Action onStoreOver)
	{
		UpdateSkillTagList();
		EntityID = _entityID;
		AddToSkillConfigStoreDic(skillId, 0);
		BuildSkillConfig(onStoreOver);
	}

	public void PreloadSkills(List<int> skillList, int _entityID, bool preloadSkillAnimation, long controllerHash, Action onStoreOver)
	{
		UpdateSkillTagList();
		EntityID = _entityID;
		this.preloadSkillAnimation = preloadSkillAnimation;
		base.controllerHash = controllerHash;
		foreach (int skill in skillList)
		{
			AddToSkillConfigStoreDic(skill, 0);
		}
		BuildSkillConfig(onStoreOver);
	}

	public void BuildSkillConfig(Action onStoreOver)
	{
		SkillConfigManager.StoreSkills(EntityID, m_skillPath, () =>
		{
			m_configLoaded = true;
			if (m_skillPreloadPhase == ESkillPreloadPhase.ConfigOnly)
			{
				onStoreOver?.Invoke();
			}
			else
			{
				PreloadSkillResources();
				Build(onStoreOver).Forget();
			}
		}, configPriority);
	}

	private bool CanPreload(int preloadPriority)
	{
		return preloadPriority >= SKILL_PRELOAD_PRIORITY;
	}

	private void PreloadSkillResources()
	{
		SkillPreloadConfig skillPreloadConfig = GetSkillPreloadConfig();
		int num = 0;
		int num2 = (int)Math.Ceiling((float)m_skillConfigStoreDic.Count * ResStrategyMgr.preloadSkill.LoadPercent);
		List<ConfigSkillAnimation> list = null;
		if (Macro.ENTITY_WAIT_ANIMATION_LOADED)
		{
			list = new List<ConfigSkillAnimation>();
		}
		foreach (System.Collections.Generic.KeyValuePair<int, SkillInfo> item in m_skillConfigStoreDic)
		{
			num++;
			EStreamLoadPriority eStreamLoadPriority = EStreamLoadPriority.PriorityLow;
			if (skillPreloadConfig != null)
			{
				int skilLSlot = item.Value.skilLSlot;
				eStreamLoadPriority = (EStreamLoadPriority)skillPreloadConfig.GetPriority(skilLSlot);
			}
			else
			{
				TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(item.Key);
				if (data == null)
				{
					MJLog.LogError("{0}:SkillLogicTable不存在此技能", item.Key);
					continue;
				}
				eStreamLoadPriority = (EStreamLoadPriority)data.streamLoadPriority;
			}
			if (m_skillPreloadPhase == ESkillPreloadPhase.High && eStreamLoadPriority < EStreamLoadPriority.PriorityMax)
			{
				continue;
			}
			ConfigArray<ConfigResourceMap> skillResourceMap = SkillConfigManager.GetSkillResourceMap(item.Key);
			if (!(skillResourceMap != null))
			{
				continue;
			}
			for (int i = 0; i < skillResourceMap.Count; i++)
			{
				PreloadBullets(skillResourceMap[i]);
				if (!CanPreload((int)eStreamLoadPriority) || num > num2)
				{
					continue;
				}
				EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority0;
				if (i > 0)
				{
					streamLoadSubPriority = (EStreamLoadSubPriority)Math.Min(1, 5);
				}
				PreloadModelByPath(skillResourceMap[i]);
				if (!isMainControl && Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT)
				{
					if (entityType != EEntityType.Hero && entityType != EEntityType.Mount && entityType != EEntityType.Pet)
					{
						PreloadTimeline(skillResourceMap[i], eStreamLoadPriority);
						PreloadHitEffect(skillResourceMap[i], 1, EStreamLoadPriority.PriorityLow, streamLoadSubPriority);
						PreloadEffect(skillResourceMap[i], eStreamLoadPriority, streamLoadSubPriority);
					}
				}
				else
				{
					PreloadTimeline(skillResourceMap[i], eStreamLoadPriority);
					PreloadHitEffect(skillResourceMap[i], 1, EStreamLoadPriority.PriorityLow, streamLoadSubPriority);
					PreloadEffect(skillResourceMap[i], eStreamLoadPriority, streamLoadSubPriority);
				}
				PreloadWeaponSkinEffects(skillResourceMap[i], eStreamLoadPriority, streamLoadSubPriority);
				PreloadTexture(skillResourceMap[i]);
				PreloadAudio(skillResourceMap[i]);
				PreloadSummonUnit(skillResourceMap[i]);
				PreloadHenShinUnit(skillResourceMap[i]);
				if (!preloadSkillAnimation)
				{
					continue;
				}
				if (!Macro.ENTITY_WAIT_ANIMATION_LOADED)
				{
					PreloadSkillAnimation(skillResourceMap[i], eStreamLoadPriority);
				}
				else
				{
					if (skillResourceMap[i].allSkillAnimations.Count <= 0)
					{
						continue;
					}
					foreach (ConfigSkillAnimation allSkillAnimation in skillResourceMap[i].allSkillAnimations)
					{
						list.Add(allSkillAnimation);
					}
				}
			}
			if (Macro.ENTITY_WAIT_ANIMATION_LOADED)
			{
				PreloadSkillAnimationList(list, eStreamLoadPriority);
			}
		}
	}

	private void PreloadWeaponSkinEffects(ConfigResourceMap data, EStreamLoadPriority streamLoadPriority = EStreamLoadPriority.PriorityMax, EStreamLoadSubPriority streamLoadSubPriority = EStreamLoadSubPriority.Priority0)
	{
		if (m_weaponSkinId <= 0 || data.weaponSkinEffects == null || data.weaponSkinEffects.Count == 0)
		{
			return;
		}
		foreach (ConfigWeaponSkinEffectEntry weaponSkinEffect in data.weaponSkinEffects)
		{
			if (weaponSkinEffect.skinId == m_weaponSkinId && !string.IsNullOrEmpty(weaponSkinEffect.effectPath))
			{
				PreloadEffect(weaponSkinEffect.effectPath, streamLoadPriority, streamLoadSubPriority);
			}
		}
	}

	private SkillPreloadConfig GetSkillPreloadConfig()
	{
		SkillPreloadConfig result = null;
		if (entityType == EEntityType.Monster)
		{
			TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(configID);
			if (data != null)
			{
				string graphaPath = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId).behavior).behaviorTree[0];
				result = BattleConfigManager.skillPreloadCommonConfig.GetPreloadConfig(graphaPath);
			}
		}
		else if (entityType == EEntityType.KiBo)
		{
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			if (data2 != null)
			{
				string graphaPath2 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId).behavior).kiboBehaviorTree[0];
				result = BattleConfigManager.skillPreloadCommonConfig.GetPreloadConfig(graphaPath2);
			}
		}
		else if (entityType == EEntityType.Pet)
		{
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			if (data3 != null)
			{
				string graphaPath3 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data3.propertyId).behavior).behaviorTree[0];
				result = BattleConfigManager.skillPreloadCommonConfig.GetPreloadConfig(graphaPath3);
			}
		}
		return result;
	}

	public override void Build()
	{
	}

	private void AddToSkillConfigStoreDic(List<SkillBaseData> skill)
	{
		if (skill != null)
		{
			for (int i = 0; i < skill.Count; i++)
			{
				AddToSkillConfigStoreDic(skill.get_Item(i).skillId, skill.get_Item(i).skillSlot);
			}
		}
	}

	private void AddToSkillConfigStoreDic(int skillId, int skillSlot)
	{
		if (skillId > 0)
		{
			int skinSkillId = skillId;
			if (m_aliveData != null)
			{
				m_aliveData.skillProperty.TryGetSkinSkillId(skillId, out skinSkillId);
			}
			if (!m_skillConfigStoreDic.ContainsKey(skinSkillId) && ShouldPreload(skinSkillId))
			{
				string skillPath = GetSkillPath(skinSkillId);
				m_skillConfigStoreDic.Add(skinSkillId, new SkillInfo
				{
					skilLSlot = skillSlot
				});
				m_skillPath.Add(skillPath);
			}
		}
	}

	private bool ShouldPreload(int skillId)
	{
		if (!Macro.USE_SKILL_MODE)
		{
			return true;
		}
		if (Macro.IsBattleSimulator)
		{
			return true;
		}
		if (s_skillTagList != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillId);
			if (data != null)
			{
				if (data.skillModuleTag == 0)
				{
					MJLog.LogError("PreloadSkill: {0} has no skill module tag, skip preload", skillId);
					return false;
				}
				if (s_skillTagList.Contains(data.skillModuleTag))
				{
					return true;
				}
			}
		}
		else
		{
			MJLog.LogError("PreloadSkill: skillTagList is null, {0} skip preload", skillId);
		}
		return false;
	}

	private void UpdateSkillTagList()
	{
		ESkillMode key;
		if (BattleManager.IsInKiBoBattle())
		{
			key = ESkillMode.Kibo;
		}
		else
		{
			ESkillMode eSkillMode;
			switch (AzurWorld.proxyCenter.curProxy.proxyType)
			{
			case EWorldType.KiboDuel:
			case EWorldType.KiboDuelSimulator:
			case EWorldType.NestCoop:
			case EWorldType.KiboDuelArena:
				eSkillMode = ESkillMode.Kibo;
				break;
			case EWorldType.Home:
			case EWorldType.HomeBase:
			case EWorldType.HomeDorm:
			case EWorldType.HomeStory:
				eSkillMode = ESkillMode.Home;
				break;
			case EWorldType.Rogue:
				eSkillMode = ESkillMode.Rogue;
				break;
			case EWorldType.PopperParty:
				eSkillMode = ESkillMode.PopperParty;
				break;
			default:
				eSkillMode = ESkillMode.World;
				break;
			}
			key = eSkillMode;
		}
		s_skillTagList = TDBaseTable<TDSkillModuleTable, TDSkillModule, int>.GetData((int)key).moduleTags;
	}

	public static string GetSkillPath(int skillId)
	{
		if (s_skillPathDic.TryGetValue(skillId, out var value))
		{
			return value;
		}
		s_skillPathDic.Add(skillId, $"Config/Battle/SkillList/skill_control_{skillId}.asset");
		return s_skillPathDic.get_Item(skillId);
	}

	public static string CreateSkillPath(int skillId)
	{
		return $"Config/Battle/SkillList/skill_control_{skillId}.asset";
	}

	public override void OnReset()
	{
		base.OnReset();
		controllerHash = 0L;
		preloadSkillAnimation = true;
		isMainControl = true;
		m_skillConfigStoreDic.Clear();
		m_skillPath.Clear();
		entityType = EEntityType.None;
		m_aliveData = null;
		m_skillPreloadPhase = ESkillPreloadPhase.All;
		m_configLoaded = false;
		m_resourcesBuilding = false;
	}

	public static PreloadSkillComponent Create(AliveData aliveData, Action onStoreOver, LoadPriority priority = LoadPriority.Low, ESkillPreloadPhase phase = ESkillPreloadPhase.All)
	{
		PreloadSkillComponent preloadSkillComponent = ClassManager.Get<PreloadSkillComponent>();
		preloadSkillComponent.EntityID = aliveData.entityId;
		preloadSkillComponent.configID = aliveData.configId;
		preloadSkillComponent.controllerHash = aliveData.controllerHash;
		preloadSkillComponent.Priority = priority;
		preloadSkillComponent.m_skillPreloadPhase = phase;
		preloadSkillComponent.PreloadSkill(aliveData, () =>
		{
			onStoreOver?.Invoke();
		});
		return preloadSkillComponent;
	}

	public void SkillCaptureSnapshot()
	{
	}
}
