#define LOG_PUBLISH
#define LOG_WARNING
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class PropertyComponent : BaseComponent
{
	public Dictionary<EPropertyEnum, float> PropertyDictionary = new Dictionary<EPropertyEnum, float>();

	public uint OwnerId;

	[DontSerialize]
	public List<FBulletBehaviorModifyInfo> bulletModifyBehaviorList;

	[DontSerialize]
	public List<FInstantFireBehaviorModifyInfo> InstantFireBehaviorModifyInfoList;

	[DontSerialize]
	private Dictionary<EPropertyEnum, List<OnPropertyChange>> PropertyChangeEvents;

	[DontSerialize]
	private Dictionary<EPropertyEnum, float> PropertyCacheDictionary;

	[DontSerialize]
	private Dictionary<EPropertyEnum, List<EPropertyEnum>> SubPropertyDic;

	[DontSerialize]
	private Dictionary<EPropertyEnum, List<EPropertyEnum>> RelativePropertyDic;

	[DontSerialize]
	private HashSet<EPropertyEnum> DirectBroadcastPropertyHashSet;

	public void Initialize(World world)
	{
		bulletModifyBehaviorList = CollectionPool<List<FBulletBehaviorModifyInfo>, FBulletBehaviorModifyInfo>.Get();
		InstantFireBehaviorModifyInfoList = CollectionPool<List<FInstantFireBehaviorModifyInfo>, FInstantFireBehaviorModifyInfo>.Get();
		PropertyChangeEvents = CollectionPool<Dictionary<EPropertyEnum, List<OnPropertyChange>>, KeyValuePair<EPropertyEnum, List<OnPropertyChange>>>.Get();
		PropertyCacheDictionary = CollectionPool<Dictionary<EPropertyEnum, float>, KeyValuePair<EPropertyEnum, float>>.Get();
		ProcessedConfigSingletonComponent singletonComponent = world.GetSingletonComponent<ProcessedConfigSingletonComponent>();
		SubPropertyDic = singletonComponent.SubPropertyDic;
		RelativePropertyDic = singletonComponent.RelativePropertyDic;
		DirectBroadcastPropertyHashSet = singletonComponent.DirectBroadcastPropertyHashSet;
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			ClientInitializePropertyCache(world);
		}
	}

	private void ClientInitializePropertyCache(World world)
	{
		PropertyClampTableInterface iConfigData = GameConfigManager.GetIConfigData<PropertyClampTableInterface>(world);
		foreach (KeyValuePair<EPropertyEnum, float> item in PropertyDictionary)
		{
			float num = item.Value;
			PropertyClampConfig propertyClampConfig = iConfigData.GetPropertyClampConfig((int)item.Key);
			if (propertyClampConfig != null)
			{
				num = math.clamp(num, (float)propertyClampConfig.ConstMin * 0.001f, (float)propertyClampConfig.ConstMax * 0.001f);
			}
			PropertyCacheDictionary.Add(item.Key, num);
		}
	}

	public override void OnReset()
	{
		PropertyDictionary?.Clear();
		if (bulletModifyBehaviorList != null)
		{
			CollectionPool<List<FBulletBehaviorModifyInfo>, FBulletBehaviorModifyInfo>.Release(bulletModifyBehaviorList);
			bulletModifyBehaviorList = null;
		}
		if (InstantFireBehaviorModifyInfoList != null)
		{
			CollectionPool<List<FInstantFireBehaviorModifyInfo>, FInstantFireBehaviorModifyInfo>.Release(InstantFireBehaviorModifyInfoList);
			InstantFireBehaviorModifyInfoList = null;
		}
		if (PropertyChangeEvents != null)
		{
			foreach (EPropertyEnum key in PropertyChangeEvents.Keys)
			{
				List<OnPropertyChange> list = PropertyChangeEvents[key];
				CollectionPool<List<OnPropertyChange>, OnPropertyChange>.Release(list);
				list.Clear();
			}
			CollectionPool<Dictionary<EPropertyEnum, List<OnPropertyChange>>, KeyValuePair<EPropertyEnum, List<OnPropertyChange>>>.Release(PropertyChangeEvents);
			PropertyChangeEvents = null;
		}
		if (PropertyCacheDictionary != null)
		{
			CollectionPool<Dictionary<EPropertyEnum, float>, KeyValuePair<EPropertyEnum, float>>.Release(PropertyCacheDictionary);
			PropertyCacheDictionary = null;
		}
		SubPropertyDic = null;
		RelativePropertyDic = null;
		DirectBroadcastPropertyHashSet = null;
	}

	public void RegisterProperty(World world, EPropertyEnum propertyEnum, float value, bool bIsNeedRep = false, bool isOverride = false, bool islog = false)
	{
		bool flag = false;
		if (!PropertyDictionary.TryAdd(propertyEnum, value))
		{
			if (!isOverride)
			{
				Log.Error($"[RegisterProperty]:{OwnerId} Try To Add already exist property  {propertyEnum.ToString()} ");
			}
			WritePropertyOriginValue(propertyEnum, value);
			PropertyCacheDictionary[propertyEnum] = value;
			flag = true;
		}
		if (bIsNeedRep && world.IsRunningDedicatedServer())
		{
			RepPropertyComponent component = world.GetEntity(OwnerId).GetComponent<RepPropertyComponent, Game>();
			if (component == null)
			{
				if (islog)
				{
					Log.Warning($"[RegisterProperty]:{OwnerId}Try To Add Rep property  {propertyEnum.ToString()} But Entity does not have RepPropertyComponent");
				}
				return;
			}
			for (int i = 0; i < component.RepPropertyInfoList.Count; i++)
			{
				if (propertyEnum == component.RepPropertyInfoList.get_Item(i).PropertyEnum)
				{
					if (islog)
					{
						Log.Warning($"[RegisterProperty]:{OwnerId} Try To Add already exist Rep property {propertyEnum.ToString()} ");
					}
					return;
				}
			}
			FRepPropertyInfo fRepPropertyInfo = new FRepPropertyInfo();
			fRepPropertyInfo.PropertyEnum = propertyEnum;
			fRepPropertyInfo.CurrentValue = (int)value;
			fRepPropertyInfo.OwnerEntityId = OwnerId;
			FRepPropertyInfo repPropertyInfo = fRepPropertyInfo;
			component.RepPropertyInfoList.Add(repPropertyInfo);
			AddPropertyChangeInfoToActorRemoteEvent(world, ref repPropertyInfo);
		}
		if (flag)
		{
			SendOnValueChangeEvent(world, propertyEnum, 0f, value);
		}
	}

	public float ChangeOriginValue(World world, EPropertyEnum propertyEnum, float value)
	{
		if (!PropertyDictionary.ContainsKey(propertyEnum))
		{
			RegisterProperty(world, propertyEnum, 0f, bIsNeedRep: true);
		}
		float newValue = PropertyDictionary[propertyEnum] + value;
		return DoChangeProperty(world, propertyEnum, newValue);
	}

	public void OverridePropertyOriginValue(World world, EPropertyEnum propertyEnum, float value, bool ignoreCommand = false)
	{
		if (!PropertyDictionary.ContainsKey(propertyEnum))
		{
			RegisterProperty(world, propertyEnum, 0f, bIsNeedRep: true);
		}
		DoChangeProperty(world, propertyEnum, value, ignoreCommand);
	}

	public float GetOriginValue(World world, EPropertyEnum propertyEnum)
	{
		float value = 0f;
		if (!PropertyDictionary.TryGetValue(propertyEnum, out value))
		{
			RegisterProperty(world, propertyEnum, value, bIsNeedRep: true);
		}
		return value;
	}

	public PropertyRegisterHandler RegisterOnValueChangeEvent(EPropertyEnum propertyEnum, OnPropertyChange propertyChange)
	{
		if (!PropertyChangeEvents.ContainsKey(propertyEnum))
		{
			List<OnPropertyChange> value = CollectionPool<List<OnPropertyChange>, OnPropertyChange>.Get();
			PropertyChangeEvents.Add(propertyEnum, value);
		}
		PropertyChangeEvents[propertyEnum].Add(propertyChange);
		return new PropertyRegisterHandler
		{
			PropertyEnum = propertyEnum,
			PropertyChange = propertyChange
		};
	}

	public void UnRegisterOnValueChangeEvent(EPropertyEnum propertyEnum, OnPropertyChange propertyChange)
	{
		if (propertyChange != null && PropertyChangeEvents.TryGetValue(propertyEnum, out List<OnPropertyChange> value))
		{
			value.Remove(propertyChange);
		}
	}

	public void UnRegisterOnValueChangeEvent(PropertyRegisterHandler? handler)
	{
		if (handler.HasValue)
		{
			UnRegisterOnValueChangeEvent(handler.Value.PropertyEnum, handler.Value.PropertyChange);
		}
	}

	public void RefreshPropertyCache(World world, EPropertyEnum propertyEnum, bool ignoreEvent, int depth = 1)
	{
		if (!PropertyCacheDictionary.TryGetValue(propertyEnum, out var value))
		{
			value = GetOriginValue(world, propertyEnum);
		}
		float finalPropertyValue = PropertyUtils.GetFinalPropertyValue(world, OwnerId, propertyEnum, null, null, 1f, isRefreshCache: true);
		PropertyCacheDictionary[propertyEnum] = finalPropertyValue;
		if (!((double)math.abs(finalPropertyValue - value) < 0.001) || DirectBroadcastPropertyHashSet.Contains(propertyEnum))
		{
			if (!ignoreEvent)
			{
				SendOnValueChangeEvent(world, propertyEnum, value, finalPropertyValue);
			}
			if (world.IsRunningDedicatedServer() || world.IsStandalone)
			{
				ScalePropertyWithMax(world, propertyEnum, value, finalPropertyValue);
			}
			else
			{
				CheckClientPropertyChangeWithMax(world, propertyEnum, depth);
			}
			SetRelativePropertyCacheDirty(world, propertyEnum, ignoreEvent, depth);
		}
	}

	private void SetRelativePropertyCacheDirty(World world, EPropertyEnum propertyEnum, bool IgnoreEvent, int depth)
	{
		if (depth > 4)
		{
			Log.Error($"[SetSubPropertyCacheDirty] depth:{depth} too deep !!! {propertyEnum}");
		}
		else
		{
			if (!RelativePropertyDic.TryGetValue(propertyEnum, out List<EPropertyEnum> value))
			{
				return;
			}
			foreach (EPropertyEnum item in value)
			{
				if (PropertyDictionary.ContainsKey(item))
				{
					RefreshPropertyCache(world, item, IgnoreEvent, depth++);
				}
			}
		}
	}

	public void SetAllPropertyCacheDirty(World world, bool ignoreEvent = false)
	{
		List<EPropertyEnum> list = CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Get();
		foreach (EPropertyEnum key in PropertyDictionary.Keys)
		{
			list.Add(key);
		}
		foreach (EPropertyEnum item in list)
		{
			RefreshPropertyCache(world, item, ignoreEvent);
		}
		list.Clear();
		CollectionPool<List<EPropertyEnum>, EPropertyEnum>.Release(list);
	}

	public float GetFinalPropertyCache(World world, EPropertyEnum propertyEnum)
	{
		if (PropertyCacheDictionary.TryGetValue(propertyEnum, out var value))
		{
			return value;
		}
		value = GetOriginValue(world, propertyEnum);
		PropertyCacheDictionary[propertyEnum] = value;
		return value;
	}

	private void WritePropertyOriginValue(EPropertyEnum propertyEnum, float value)
	{
		if (!PropertyDictionary.ContainsKey(propertyEnum))
		{
			Log.Error("not found property " + propertyEnum);
		}
		else
		{
			PropertyDictionary[propertyEnum] = value;
		}
	}

	public void Client_OverridePropertyOriginValue(World world, ref FRepPropertyInfo fRepPropertyInfo)
	{
		EPropertyEnum propertyEnum = fRepPropertyInfo.PropertyEnum;
		PropertyDictionary.TryAdd(propertyEnum, 0f);
		float currentValue = fRepPropertyInfo.CurrentValue;
		WritePropertyOriginValue(propertyEnum, currentValue);
		OverrideRepPropertyComponentValue(world, propertyEnum, currentValue);
		RefreshPropertyCache(world, propertyEnum, ignoreEvent: false);
		DoChangeRepProperty(world, propertyEnum, currentValue);
	}

	private void SendCommand_Server(World world, EPropertyEnum propertyEnum, float oldValue, float newValue)
	{
		Entity entity = world.GetEntity(OwnerId);
		if (entity != null && entity.HasTag(1001) && (propertyEnum == EPropertyEnum.Health || propertyEnum == EPropertyEnum.Armor) && ((math.abs(oldValue - newValue) > 0.001f && world.IsRunningDedicatedServer()) || world.IsStandalone))
		{
			OnSelfPropertyChangeArgs obj = CommonObjectPool.Instance().GetOneObject<OnSelfPropertyChangeArgs>();
			obj.PropertyEnum = propertyEnum;
			obj.ChangeNum = newValue - oldValue;
			switch (propertyEnum)
			{
			case EPropertyEnum.Health:
				PassiveSkillUtils.DoCommand(world, OwnerId, OwnerId, CommandID.EOnHealthChange, obj);
				break;
			case EPropertyEnum.Armor:
				PassiveSkillUtils.DoCommand(world, OwnerId, OwnerId, CommandID.EOnArmorChange, obj);
				break;
			default:
				CommonObjectPool.Instance().RecycleToPool(ref obj);
				break;
			}
		}
	}

	private void SendOnValueChangeEvent(World world, EPropertyEnum propertyEnum, float oldValue, float newValue, int depth = 1)
	{
		PropertyChangeInfo propertyChangeInfo = new PropertyChangeInfo
		{
			oldValue = oldValue,
			newValue = newValue,
			propertyEnum = propertyEnum,
			entityID = OwnerId
		};
		if (PropertyChangeEvents.TryGetValue(propertyEnum, out List<OnPropertyChange> value))
		{
			if (value == null)
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				value[i]?.Invoke(propertyChangeInfo);
			}
		}
		switch (propertyEnum)
		{
		case EPropertyEnum.ClipAmmoCountRate:
			PropertyClamp_ClipAmmoCountRate(world);
			break;
		case EPropertyEnum.ClipMaxCarriedAmmoCountRate:
			PropertyClamp_ClipMaxCarriedAmmoCountRate(world);
			break;
		}
	}

	private void ScalePropertyWithMax(World world, EPropertyEnum propertyEnum, float oldValue, float newValue)
	{
		if (math.abs(oldValue) <= 0.001f || !SubPropertyDic.TryGetValue(propertyEnum, out List<EPropertyEnum> value))
		{
			return;
		}
		foreach (EPropertyEnum item in value)
		{
			if (PropertyDictionary.TryGetValue(item, out var value2))
			{
				OverridePropertyOriginValue(world, item, value2 * (newValue / oldValue));
			}
		}
	}

	private void CheckClientPropertyChangeWithMax(World world, EPropertyEnum propertyEnum, int depth)
	{
		if (depth > 4)
		{
			Log.Error($"[CheckClientPropertyChangeWithMax] depth:{depth} too deep !!! {propertyEnum}");
		}
		else
		{
			if (!SubPropertyDic.TryGetValue(propertyEnum, out List<EPropertyEnum> value))
			{
				return;
			}
			foreach (EPropertyEnum item in value)
			{
				if (PropertyDictionary.TryGetValue(item, out var _))
				{
					RefreshPropertyCache(world, item, ignoreEvent: false);
				}
			}
		}
	}

	private bool CheckCanModify(World world, EPropertyEnum propertyEnum)
	{
		if (world.IsRunningClient() && !world.IsStandalone)
		{
			return false;
		}
		return true;
	}

	private float DoChangeProperty(World world, EPropertyEnum propertyEnum, float newValue, bool ignoreCommand = false)
	{
		float num = 0f;
		if (!CheckCanModify(world, propertyEnum))
		{
			return 0f;
		}
		float valueOrDefault = PropertyDictionary.GetValueOrDefault(propertyEnum, 0f);
		newValue = PropertyClamp(world, propertyEnum, newValue);
		WritePropertyOriginValue(propertyEnum, newValue);
		num = newValue - valueOrDefault;
		if (math.abs(newValue - valueOrDefault) <= 0.001f)
		{
			return 0f;
		}
		DoChangeRepProperty(world, propertyEnum, newValue);
		RefreshPropertyCache(world, propertyEnum, ignoreEvent: false);
		if (!ignoreCommand)
		{
			SendCommand_Server(world, propertyEnum, valueOrDefault, newValue);
		}
		return num;
	}

	private void DoChangeRepProperty(World world, EPropertyEnum propertyEnum, float newValue)
	{
		if (!CheckIsRepValue(world, propertyEnum))
		{
			return;
		}
		RepPropertyComponent repPropertyComponent = GetRepPropertyComponent(world);
		if (repPropertyComponent == null)
		{
			Log.Warning($"[PropertyComp]:Entity{OwnerId} does not have RepPropertyComponent or repPropertyChangeNotifyComp,Please Check");
			return;
		}
		bool flag = false;
		for (int i = 0; i < repPropertyComponent.RepPropertyInfoList.Count; i++)
		{
			FRepPropertyInfo value = repPropertyComponent.RepPropertyInfoList.get_Item(i);
			if (value.PropertyEnum == propertyEnum)
			{
				value.CurrentValue = (int)newValue;
				repPropertyComponent.RepPropertyInfoList.set_Item(i, value);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			FRepPropertyInfo fRepPropertyInfo = new FRepPropertyInfo();
			fRepPropertyInfo.PropertyEnum = propertyEnum;
			fRepPropertyInfo.CurrentValue = newValue;
			fRepPropertyInfo.OwnerEntityId = OwnerId;
			FRepPropertyInfo item = fRepPropertyInfo;
			repPropertyComponent.RepPropertyInfoList.Add(item);
		}
		if (world.IsRunningDedicatedServer())
		{
			FRepPropertyInfo fRepPropertyInfo = new FRepPropertyInfo();
			fRepPropertyInfo.PropertyEnum = propertyEnum;
			fRepPropertyInfo.CurrentValue = newValue;
			fRepPropertyInfo.OwnerEntityId = OwnerId;
			FRepPropertyInfo repPropertyInfo = fRepPropertyInfo;
			AddPropertyChangeInfoToActorRemoteEvent(world, ref repPropertyInfo);
		}
	}

	private float PropertyClamp(World world, EPropertyEnum propertyEnum, float value)
	{
		switch (propertyEnum)
		{
		case EPropertyEnum.Health:
			if (PropertyDictionary.ContainsKey(EPropertyEnum.MaxHealth))
			{
				return math.clamp(value, 0f, GamePlayStaticUtils.GetFinalPropertyValue(world, OwnerId, EPropertyEnum.MaxHealth));
			}
			break;
		case EPropertyEnum.Armor:
			if (PropertyDictionary.ContainsKey(EPropertyEnum.MaxArmor))
			{
				return math.clamp(value, 0f, GamePlayStaticUtils.GetFinalPropertyValue(world, OwnerId, EPropertyEnum.MaxArmor));
			}
			break;
		case EPropertyEnum.ImmuneDamageTimes:
			return math.max(value, 0f);
		case EPropertyEnum.ImmuneHPDamageTimes:
			return math.max(value, 0f);
		}
		return value;
	}

	private void PropertyClamp_ClipMaxCarriedAmmoCountRate(World world)
	{
		Entity entity = world.GetEntity(OwnerId);
		if (entity == null)
		{
			return;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity != null)
		{
			uint weaponId = currentWeaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			ClipDataComponent component = currentWeaponEntity.GetComponent<ClipDataComponent, Game>();
			ushort currentCarriedAmmoCount = component.GetCurrentCarriedAmmoCount(FireMode.First);
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, FireMode.First);
			if (weaponFireLogicValue != null)
			{
				ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, currentWeaponEntity, entity, weaponFireLogicValue.MaxAmmoCount);
				if (finalMaxClipAmmo < 0)
				{
					Log.Error($"[Property] clamp ClipMaxCarriedAmmoCountRate  请策划检查配置 不应该配出负数 role={entity.ID} " + $"ClipMaxCarriedAmmoCountRate={GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.ClipMaxCarriedAmmoCountRate)}");
				}
				currentCarriedAmmoCount = ((currentCarriedAmmoCount <= finalMaxClipAmmo) ? currentCarriedAmmoCount : finalMaxClipAmmo);
				component.SetCurrentCarriedAmmoCount(FireMode.First, currentCarriedAmmoCount);
			}
		}
		else
		{
			Log.Warning($"[Property] clamp ClipMaxCarriedAmmoCountRate role={entity?.ID} 身上没有武器entity 因此无法改变当前携带子弹数量");
		}
	}

	private void PropertyClamp_ClipAmmoCountRate(World world)
	{
		Entity entity = world.GetEntity(OwnerId);
		if (entity == null)
		{
			return;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, world);
		if (currentWeaponEntity != null)
		{
			uint weaponId = currentWeaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			ClipDataComponent component = currentWeaponEntity.GetComponent<ClipDataComponent, Game>();
			ushort ammoCount = component.GetAmmoCount(FireMode.First);
			BaseFireLogicConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue(world, weaponId, FireMode.First);
			if (weaponFireLogicValue != null)
			{
				ushort finalMaxClipAmmo = WeaponUtil.GetFinalMaxClipAmmo(world, currentWeaponEntity, entity, weaponFireLogicValue.ClipAmmoCount);
				if (finalMaxClipAmmo < 0)
				{
					Log.Error($"[Property] clamp ClipAmmoCountRate  请策划检查配置 不应该配出负数 role={entity.ID} " + $"ClipAmmoCountRate={GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.ClipAmmoCountRate)}");
				}
				ammoCount = ((ammoCount <= finalMaxClipAmmo) ? ammoCount : finalMaxClipAmmo);
				component.SetAmmoCount(FireMode.First, ammoCount);
			}
		}
		else
		{
			Log.Warning($"[Property] clamp ClipAmmoCountRate role={entity?.ID} 身上没有武器entity 因此无法改变当前子弹数量");
		}
	}

	private bool CheckIsRepValue(World world, EPropertyEnum propertyEnum)
	{
		RepPropertyComponent component = world.GetEntity(OwnerId).GetComponent<RepPropertyComponent, Game>();
		if (component == null)
		{
			return true;
		}
		for (int i = 0; i < component.RepPropertyInfoList.Count; i++)
		{
			if (component.RepPropertyInfoList.get_Item(i).PropertyEnum == propertyEnum)
			{
				return true;
			}
		}
		return false;
	}

	private void OverrideRepPropertyComponentValue(World world, EPropertyEnum propertyEnum, float newValue)
	{
		RepPropertyComponent repPropertyComponent = GetRepPropertyComponent(world);
		if (repPropertyComponent == null)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < repPropertyComponent.RepPropertyInfoList.Count; i++)
		{
			FRepPropertyInfo fRepPropertyInfo = repPropertyComponent.RepPropertyInfoList.get_Item(i);
			if (fRepPropertyInfo.PropertyEnum == propertyEnum)
			{
				fRepPropertyInfo.CurrentValue = (int)newValue;
				flag = false;
				break;
			}
		}
		if (flag)
		{
			FRepPropertyInfo fRepPropertyInfo2 = new FRepPropertyInfo();
			fRepPropertyInfo2.PropertyEnum = propertyEnum;
			fRepPropertyInfo2.CurrentValue = (int)newValue;
			fRepPropertyInfo2.OwnerEntityId = OwnerId;
			FRepPropertyInfo item = fRepPropertyInfo2;
			repPropertyComponent.RepPropertyInfoList.Add(item);
		}
	}

	private RepPropertyComponent? GetRepPropertyComponent(World world)
	{
		Entity entity = world?.GetEntity(OwnerId);
		if (entity == null)
		{
			return null;
		}
		RepPropertyComponent component = entity.GetComponent<RepPropertyComponent, Game>();
		if (component == null)
		{
			Log.Warning($"[PropertyComp]:Entity{OwnerId} does not have RepPropertyComponent,Please Check");
			return null;
		}
		return component;
	}

	private void AddPropertyChangeInfoToActorRemoteEvent(World world, ref FRepPropertyInfo repPropertyInfo)
	{
		BattleRepPropertyNetNotifyKeyMsg oneObject = CommonObjectPool.Instance().GetOneObject<BattleRepPropertyNetNotifyKeyMsg>();
		oneObject.RepPropertyInfo = repPropertyInfo;
		BattleKeyInfoUtils.AddBattleKeyInfoNotify(world, oneObject);
	}

	public void GetPropertyForceRepInfo(ref VersionList<FPropertyForceRepInfo> propForceRepInfos)
	{
		foreach (var (propertyEnum, value) in PropertyDictionary)
		{
			propForceRepInfos.Add(new FPropertyForceRepInfo
			{
				OwnerEntityId = OwnerId,
				PropertyEnum = propertyEnum,
				Value = value
			});
		}
	}

	public void ApplyPropertyForceRepInfo(FPropertyForceRepInfo forceRepInfo)
	{
		PropertyDictionary[forceRepInfo.PropertyEnum] = forceRepInfo.Value;
	}
}
