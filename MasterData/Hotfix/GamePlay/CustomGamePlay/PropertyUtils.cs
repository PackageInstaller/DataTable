using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class PropertyUtils
{
	public static void RegisterProperty_Common(World world, Entity entity)
	{
		PropertyComponent component = entity.GetComponent<PropertyComponent>();
		component.RegisterProperty(world, EPropertyEnum.BeHurtEnemyDamageRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.BeHurtTeammateDamageRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.FireColliderNormalHurtRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.FireColliderWeakHurtRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.FireColliderHardHurtRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.MultiplyCauseDamageRate, 1f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.MaxArmorRate, 0f, bIsNeedRep: true);
		component.RegisterProperty(world, EPropertyEnum.MaxHealthRate, 0f, bIsNeedRep: true);
	}

	public static float GetOriginPropertyValue(World world, uint entityId, EPropertyEnum propertyEnum)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return 0f;
		}
		return entity.GetComponent<PropertyComponent, Game>()?.GetOriginValue(world, propertyEnum) ?? 0f;
	}

	public static float GetValueByValueGetter(World world, uint userId, int valueGetterConfigId)
	{
		TbValueGetterConfig tbValueGetterConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbValueGetterConfig;
		if (!tbValueGetterConfig.DataMap.ContainsKey(valueGetterConfigId))
		{
			return 0f;
		}
		ValueGetterConfig valueGetterConfig = tbValueGetterConfig.DataMap[valueGetterConfigId];
		bool flag = valueGetterConfig.ParamAIsProperty == 1;
		bool flag2 = valueGetterConfig.ParamBIsProperty == 1;
		bool flag3 = valueGetterConfig.ParamCIsProperty == 1;
		bool flag4 = valueGetterConfig.ParamDIsProperty == 1;
		float num = (flag ? GetFinalPropertyValue(world, userId, (EPropertyEnum)valueGetterConfig.ParamA) : ((float)valueGetterConfig.ParamA * 0.001f));
		float num2 = (flag2 ? GetFinalPropertyValue(world, userId, (EPropertyEnum)valueGetterConfig.ParamB) : ((float)valueGetterConfig.ParamB * 0.001f));
		float num3 = (flag3 ? GetFinalPropertyValue(world, userId, (EPropertyEnum)valueGetterConfig.ParamC) : ((float)valueGetterConfig.ParamC * 0.001f));
		float num4 = (flag4 ? GetFinalPropertyValue(world, userId, (EPropertyEnum)valueGetterConfig.ParamD) : ((float)valueGetterConfig.ParamD * 0.001f));
		return (num + num2) * num3 + num4;
	}

	public static float GetFinalPropertyValue(World world, uint entityId, EPropertyEnum propertyEnum, GamePlayTagContainerCfg matchTag = null, List<BDRaisePropertyValue> CollectBDRaising = null, float BDRaisingScale = 1f, bool isRefreshCache = false)
	{
		Entity entity = world.GetEntity(entityId);
		if (entity == null)
		{
			return 0f;
		}
		PropertyComponent component = entity.GetComponent<PropertyComponent, Game>();
		if (component == null)
		{
			return 0f;
		}
		bool flag = true;
		if (((matchTag != null && matchTag.Count != 0) || CollectBDRaising != null) | isRefreshCache)
		{
			flag = false;
		}
		if (flag)
		{
			return component.GetFinalPropertyCache(world, propertyEnum);
		}
		float originValue = component.GetOriginValue(world, propertyEnum);
		float curValue = originValue;
		if (propertyEnum != EPropertyEnum.Armor && propertyEnum != EPropertyEnum.Health)
		{
			curValue = CalculateBuffModifierToFinalPropertyValue(world, entityId, propertyEnum, originValue, matchTag, CollectBDRaising, BDRaisingScale);
			curValue = ModifyPropertyByRate(world, entityId, propertyEnum, curValue, matchTag);
		}
		return ClampProperty(world, entityId, propertyEnum, curValue);
	}

	private static float CalculateBuffModifierToFinalPropertyValue(World world, uint entityId, EPropertyEnum propertyEnum, float originValue, GamePlayTagContainerCfg matchTag = null, List<BDRaisePropertyValue> CollectBDRaising = null, float BDRaisingScale = 1f)
	{
		float num = originValue;
		BuffComponent buffComponent = world.GetEntity(entityId)?.GetComponent<BuffComponent, Game>();
		if (buffComponent == null)
		{
			return num;
		}
		for (int i = 0; i < buffComponent.AppendBuffData.buffInstanceList.Count; i++)
		{
			BuffBase buffBase = buffComponent.AppendBuffData.buffInstanceList[i];
			if (buffBase is PropertyChangeBuff propertyChangeBuff)
			{
				float beforeValue = num;
				num = propertyChangeBuff.ApplyModifier(world, propertyEnum, num, matchTag);
				CollectBDRaisingValue(buffBase.BDSource, beforeValue, num, CollectBDRaising, BDRaisingScale);
			}
		}
		return num;
	}

	private static float ModifyPropertyByRate(World world, uint entityId, EPropertyEnum propertyEnum, float value, GamePlayTagContainerCfg matchTag = null)
	{
		return propertyEnum switch
		{
			EPropertyEnum.MaxHealth => value * (1f + GetFinalPropertyValue(world, entityId, EPropertyEnum.MaxHealthRate, matchTag)), 
			EPropertyEnum.MaxArmor => value * (1f + GetFinalPropertyValue(world, entityId, EPropertyEnum.MaxArmorRate, matchTag)), 
			_ => value, 
		};
	}

	private static void CollectBDRaisingValue(BDSource BDSource, float beforeValue, float resultValue, List<BDRaisePropertyValue> CollectBuffInstanceList, float BDRaisingScale)
	{
		if (BDSource.BDSourceId == 0 || CollectBuffInstanceList == null)
		{
			return;
		}
		for (int i = 0; i < CollectBuffInstanceList.Count; i++)
		{
			if (CollectBuffInstanceList[i].BDSource.Equals(BDSource))
			{
				CollectBuffInstanceList[i].Value += math.max(0f, resultValue - beforeValue) * BDRaisingScale;
				return;
			}
		}
		float num = (resultValue - beforeValue) * BDRaisingScale;
		if (!BDUtils.ApproximatelyEqual(num, 0f))
		{
			BDRaisePropertyValue oneObject = CommonObjectPool.Instance().GetOneObject<BDRaisePropertyValue>();
			oneObject.Value = num;
			oneObject.BDSource = BDSource;
			CollectBuffInstanceList.Add(oneObject);
		}
	}

	private static float ClampProperty(World world, uint targetEntityId, EPropertyEnum propertyEnum, float curValue)
	{
		PropertyClampConfig propertyClampConfig = GameConfigManager.GetIConfigData<PropertyClampTableInterface>(world).GetPropertyClampConfig((int)propertyEnum);
		if (propertyClampConfig != null)
		{
			curValue = math.clamp(curValue, (float)propertyClampConfig.ConstMin * 0.001f, (float)propertyClampConfig.ConstMax * 0.001f);
			if (propertyClampConfig.BindPropertyMin > 0)
			{
				float finalPropertyValue = GetFinalPropertyValue(world, targetEntityId, (EPropertyEnum)propertyClampConfig.BindPropertyMin);
				if (curValue < finalPropertyValue)
				{
					curValue = finalPropertyValue;
				}
			}
			if (propertyClampConfig.BindPropertyMax > 0)
			{
				float finalPropertyValue2 = GetFinalPropertyValue(world, targetEntityId, (EPropertyEnum)propertyClampConfig.BindPropertyMax);
				if (curValue > finalPropertyValue2)
				{
					curValue = finalPropertyValue2;
				}
			}
		}
		return curValue;
	}

	public static void ChangeProperty(World world, uint entityId, EPropertyEnum propertyEnum, float changeValue)
	{
		world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.ChangeOriginValue(world, propertyEnum, changeValue);
	}

	public static void OverridePropertyNoCommand(World world, uint entityId, EPropertyEnum propertyEnum, float overrideNum)
	{
		world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.OverridePropertyOriginValue(world, propertyEnum, overrideNum, ignoreCommand: true);
	}

	public static void OverrideProperty(World world, uint entityId, EPropertyEnum propertyEnum, float overrideNum)
	{
		world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.OverridePropertyOriginValue(world, propertyEnum, overrideNum);
	}

	public static float ApplyPropertyModifier(World world, EPropertyEnum propertyEnum, float originValue, uint ownerEntityId, GamePlayTagContainerCfg matchTag = null)
	{
		float num = originValue;
		Entity entity = world.GetEntity(ownerEntityId);
		if (entity == null)
		{
			return num;
		}
		BuffComponent component = entity.GetComponent<BuffComponent, Game>();
		if (component == null)
		{
			return num;
		}
		for (int i = 0; i < component.AppendBuffData.buffInstanceList.Count; i++)
		{
			if (component.AppendBuffData.buffInstanceList[i] is PropertyChangeBuff propertyChangeBuff)
			{
				num = propertyChangeBuff.ApplyModifier(world, propertyEnum, num, matchTag);
			}
		}
		return ClampProperty(world, ownerEntityId, propertyEnum, num);
	}

	public static PropertyRegisterHandler? RegisterOnValueChangeEvent(World world, uint entityId, EPropertyEnum propertyEnum, OnPropertyChange propertyChange)
	{
		return world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(propertyEnum, propertyChange);
	}

	public static void UnRegisterOnValueChangeEvent(World world, uint entityId, EPropertyEnum propertyEnum, OnPropertyChange propertyChange)
	{
		if (propertyChange != null)
		{
			world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(propertyEnum, propertyChange);
		}
	}

	public static void UnRegisterOnValueChangeEvent(World world, uint entityId, PropertyRegisterHandler? handler)
	{
		if (handler.HasValue)
		{
			world.GetEntity(entityId)?.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(handler);
		}
	}

	public static void RebuildPropertyByForceRepInfo(World world, VersionList<FPropertyForceRepInfo> PropertyForceRepInfos)
	{
		Entity entity = null;
		PropertyComponent propertyComponent = null;
		foreach (FPropertyForceRepInfo PropertyForceRepInfo in PropertyForceRepInfos)
		{
			if (entity == null || propertyComponent == null || entity.ID != PropertyForceRepInfo.OwnerEntityId)
			{
				entity = world.GetEntity(PropertyForceRepInfo.OwnerEntityId);
				propertyComponent = entity?.GetComponent<PropertyComponent, Game>();
			}
			propertyComponent?.ApplyPropertyForceRepInfo(PropertyForceRepInfo);
		}
	}

	public static void AfterRebuildPropertyByForceRepInfo(World world)
	{
		IMatcher matcher = Matcher.AllOf(ComponentIndex<Game, PropertyComponent>.value);
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			entities[i].GetComponent<PropertyComponent, Game>().SetAllPropertyCacheDirty(world);
		}
	}
}
