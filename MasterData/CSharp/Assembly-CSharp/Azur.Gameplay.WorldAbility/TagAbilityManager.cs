using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility;

public class TagAbilityManager : BasePlay, ITagAbilityManager
{
	private const string ABILITY_PATH_ROOT = "Config/Gameplay/Ability/{0}.asset";

	private IGameplayTagManagerOperate tagManager;

	private Dictionary<int, ITagAbility> m_abilityToRid;

	private Dictionary<string, AbilityTagSettingData> m_settingCache;

	private static int m_rid;

	private static int GetRid
	{
		get
		{
			m_rid++;
			return m_rid;
		}
	}

	public static void AddTagAbilityToEntity(EntityHandle entityHandle, int interactId)
	{
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact;
		moduleToEntityTagAbilityChange.interactId = interactId;
		entityHandle.entity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			ulong worldUnitId = entity.worldData.worldUnitId;
			(AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.GetComponent<TagAbilityComponent>())?.ModuleAddTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact,
				interactId = interactId
			});
		}
	}

	public static void RemoveTagAbilityFromEntity(EntityHandle entityHandle, int interactId)
	{
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.module = ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Interact;
		moduleToEntityTagAbilityChange.interactId = interactId;
		entityHandle.entity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			ulong worldUnitId = entity.worldData.worldUnitId;
			(AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.GetComponent<TagAbilityComponent>())?.ModuleRemoveTagAbility(new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Interact,
				interactId = interactId
			});
		}
	}

	public static void AddTagAbilityToEntity(EntityHandle entity, string abilityPath, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.module = module;
		moduleToEntityTagAbilityChange.abilityPath = abilityPath;
		entity.entity.Transmit(ETransmitType.ModuleToEntityAddTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
	}

	public static void RemoveTagAbilityFromEntity(EntityHandle entity, string abilityPath, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule module)
	{
		ModuleToEntityTagAbilityChange moduleToEntityTagAbilityChange = PoolManager.Instance.FastGet<ModuleToEntityTagAbilityChange>();
		moduleToEntityTagAbilityChange.module = module;
		moduleToEntityTagAbilityChange.abilityPath = abilityPath;
		entity.entity.Transmit(ETransmitType.ModuleToEntityRemoveTagAbility, moduleToEntityTagAbilityChange);
		moduleToEntityTagAbilityChange.OnReset();
		PoolManager.Instance.FastRecycle(moduleToEntityTagAbilityChange);
	}

	public bool CreateAbility(CreateAbilityData data, out int abilityRid)
	{
		abilityRid = 0;
		if (!CreateAbility(data.abilityPath, out var tagAbility))
		{
			return false;
		}
		abilityRid = GetRid;
		if (data.targetRid >= 0)
		{
			tagAbility.SetAbilityRid(abilityRid, data.sourceRid, data.targetRid);
		}
		else
		{
			tagAbility.SetAbilityRid(abilityRid, data.sourceUnitId, data.targetUnitId);
		}
		m_abilityToRid.Add(abilityRid, tagAbility);
		return true;
	}

	public bool GetAbility(int abilityRid, out ITagAbility tagAbility)
	{
		return m_abilityToRid.TryGetValue(abilityRid, out tagAbility);
	}

	public bool RemoveAbility(int abilityRid)
	{
		if (m_abilityToRid.TryGetValue(abilityRid, out var value))
		{
			value.OnDispose();
			m_abilityToRid.Remove(abilityRid);
		}
		return true;
	}

	private bool CreateAbility(string abilityPath, out ITagAbility tagAbility)
	{
		tagAbility = null;
		if (!GetOrLoadSetting(abilityPath, out var settingData))
		{
			return false;
		}
		tagAbility = new TagAbility();
		if (!tagAbility.Init(abilityPath, settingData, tagManager))
		{
			return false;
		}
		return true;
	}

	private bool GetOrLoadSetting(string abilityPath, out AbilityTagSettingData settingData)
	{
		if (m_settingCache.TryGetValue(abilityPath, out settingData))
		{
			return true;
		}
		settingData = LoadAbilitySetting(abilityPath);
		if (settingData.CancelTags != null || settingData.BlockedTags != null || settingData.OwnedTags != null || settingData.ActionList != null)
		{
			m_settingCache.set_Item(abilityPath, settingData);
			return true;
		}
		return false;
	}

	private AbilityTagSettingData LoadAbilitySetting(string abilityPath)
	{
		string address = $"Config/Gameplay/Ability/{abilityPath}.asset";
		return BuildSettingData(AssetManager.Instance.LoadAssetSync<AbilityTagSetting>(address, EAssetOperationModule.World));
	}

	public void PreloadSetting(string abilityPath)
	{
		if (m_settingCache.ContainsKey(abilityPath))
		{
			return;
		}
		string address = $"Config/Gameplay/Ability/{abilityPath}.asset";
		AssetManager.Instance.LoadAssetAsync<AbilityTagSetting>(address, EAssetOperationModule.World, (AssetOperation operation) =>
		{
			AbilityTagSettingData value = BuildSettingData(operation);
			if ((value.CancelTags != null || value.BlockedTags != null || value.OwnedTags != null || value.ActionList != null) && !m_settingCache.ContainsKey(abilityPath))
			{
				m_settingCache.set_Item(abilityPath, value);
			}
		});
	}

	private static AbilityTagSettingData BuildSettingData(AssetOperation assetOperation)
	{
		AbilityTagSetting asset = assetOperation.GetAsset<AbilityTagSetting>();
		if (asset == null)
		{
			assetOperation.Dispose();
			return default;
		}
		AbilityTagSettingData result = new AbilityTagSettingData
		{
			CancelTags = ((asset.CancelTags != null) ? new List<GameplayTag>(asset.CancelTags) : null),
			BlockedTags = ((asset.BlockedTags != null) ? new List<GameplayTag>(asset.BlockedTags) : null),
			OwnedTags = ((asset.OwnedTags != null) ? new List<GameplayTag>(asset.OwnedTags) : null),
			ActionList = ((asset.ActionList != null) ? new List<CommonActionDataBase>(asset.ActionList) : null)
		};
		assetOperation.Dispose();
		return result;
	}

	protected override void OnCreate()
	{
		tagManager = GameplayTagManager.Instance;
		m_abilityToRid = new Dictionary<int, ITagAbility>();
		m_settingCache = new Dictionary<string, AbilityTagSettingData>();
	}

	protected override void OnDispose()
	{
		m_abilityToRid.Clear();
		m_settingCache.Clear();
	}
}
