using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class FormulaUtility
{
	public struct OutputDamageData
	{
		public float outputDamage;

		public float realDamage;

		public float texFreeDamage;

		public bool isCritical;

		public bool isShield;

		public static OutputDamageData s_null = new OutputDamageData
		{
			outputDamage = 0f,
			realDamage = 0f,
			texFreeDamage = 0f,
			isCritical = false,
			isShield = false
		};
	}

	public static float Calculate(this TElement_formula formulaData, IElement element, List<int> functionParams, AliveData self, AliveData target, AliveData source)
	{
		using (new ProfilerScopeName("FU.Calculate.entityLookup"))
		{
			AliveEntity self2 = null;
			if (self != null)
			{
				self2 = EntityManager.GetEntity(self.entityId)?.GetEntity<AliveEntity>();
			}
			AliveEntity target2 = null;
			if (target != null)
			{
				target2 = EntityManager.GetEntity(target.entityId)?.GetEntity<AliveEntity>();
			}
			AliveEntity source2 = null;
			if (source != null)
			{
				source2 = EntityManager.GetEntity(source.entityId)?.GetEntity<AliveEntity>();
			}
			return CombatNumericalCalculationUtility.Calculate(formulaData, (BaseElement)element, functionParams, self2, target2, source2);
		}
	}

	public static Vector3 GetHitPosition(EntityHandle executor, IElement elementConfig = null)
	{
		Vector3 result;
		using (new ProfilerScopeName("GetHitPosition"))
		{
			Vector3 vector = executor.entity.data.transform.position;
			if (elementConfig != null && elementConfig.customFloatParams.Count > 0)
			{
				ref float y = ref vector.y;
				y += elementConfig.customFloatParams.get_Item(0);
			}
			if (executor.entity.data.collisionProperty == null)
			{
				goto IL_00c4;
			}
			result = executor.entity.data.collisionProperty.GetHitOffset();
			if (result.Equals(Vector3.zero))
			{
				goto IL_00c4;
			}
			result = executor.entity.data.transform.localToWorldMatrix.MultiplyPoint(executor.entity.data.collisionProperty.GetHitOffset());
			goto end_IL_000c;
			IL_00c4:
			if (executor.GetEntity<AliveEntity>().model != null && executor.GetEntity<AliveEntity>().model is ICollider collider)
			{
				Collider collider2 = collider.GetCollider(null);
				if (collider2 != null)
				{
					vector = collider2.bounds.center;
				}
			}
			result = vector;
			end_IL_000c:;
		}
		return result;
	}

	public static float Restraint(IConfigTDamageElementParams config, AliveData executorData)
	{
		float num = 0f;
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData((int)config.damageElementalType);
		if (data != null)
		{
			List<List<int>> restraint = data.GetRestraint(KiboDuelAPI.IsInKiBoDuel());
			for (int i = 0; i < restraint.Count; i++)
			{
				int damageElementalType = restraint.get_Item(i).get_Item(0);
				int num2 = restraint.get_Item(i).get_Item(1);
				if (executorData.elementProperty.HasTargetElementType((EDamageElementalType)damageElementalType))
				{
					num += (float)num2 / 10000f;
				}
			}
		}
		return num;
	}

	public static float Restraint(TDElementType elementType, AliveData executorData)
	{
		float num = 0f;
		if (elementType != null)
		{
			for (int i = 0; i < elementType.GetRestraint(KiboDuelAPI.IsInKiBoDuel()).Count; i++)
			{
				int damageElementalType = elementType.GetRestraint(KiboDuelAPI.IsInKiBoDuel()).get_Item(i).get_Item(0);
				int num2 = elementType.GetRestraint(KiboDuelAPI.IsInKiBoDuel()).get_Item(i).get_Item(1);
				if (executorData.elementProperty.HasTargetElementType((EDamageElementalType)damageElementalType))
				{
					num += (float)num2 / 10000f;
				}
			}
		}
		return num;
	}

	public static bool ShieldHitValue(EntityHandle executor, EntityHandle source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IElement element)
	{
		using (new ProfilerScopeName("ShieldHitValue"))
		{
			bool result = false;
			bool flag = false;
			AliveData data = executor.GetEntity<AliveEntity>().data;
			int count = data.aliveProperty.shieldHitValueList.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					ShieldData shieldData = data.aliveProperty.shieldHitValueList.get_Item(i);
					for (int j = 0; j < shieldData.absorbDamageTypes.Count; j++)
					{
						if (((shieldData.absorbDamageTypes.get_Item(j) == outputType1 || shieldData.absorbDamageTypes.get_Item(j) == 9) && (shieldData.absorbDamageElementTypes.get_Item(j) == outputType2 || shieldData.absorbDamageElementTypes.get_Item(j) == 10)) || shieldData.absorbDamageTypes.get_Item(0) == -1 || outputType1 == 11)
						{
							_ = shieldData.shieldHp;
							shieldData.shieldHp--;
							if (shieldData.shieldHp <= 0)
							{
								shieldData.removeShieldHandler(data.entityId);
							}
							else
							{
								DamageRecord damageRecord = data.damageRecordProperty.DealDamage(source, outputDamage.ToFloat(), (BaseElement)element, (EDamageType)outputType1, (EDamageElementalType)outputType2, skillGroupId, isCritical, shieldData.id, -1);
								damageRecord.RealDamage = 0f;
								damageRecord.isBreak = data.controlProperty.inWeakState;
								damageRecord.TargetEntity = executor;
								damageRecord.hpBefore = data.aliveProperty.LocalHp;
								damageRecord.hpAfter = data.aliveProperty.LocalHp;
								damageRecord.preShieldDamage = outputDamage;
								damageRecord.shieldedValue = outputDamage;
								damageRecord.BreakItemDmgRate = GetBreakItemDamageRate(element as DamageElement, executor);
								executor.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler?.Invoke(damageRecord);
							}
							result = true;
							break;
						}
					}
					if (shieldData.isShowShieldUI)
					{
						flag = true;
					}
				}
				if (flag)
				{
					VarList varList = VarList.Get();
					CombatShieldRefreshProcess.ShieldInfo shieldInfo = ClassManager.Get<CombatShieldRefreshProcess.ShieldInfo>();
					shieldInfo.entityId = data.entityId;
					shieldInfo.campType = data.campType;
					shieldInfo.entityType = data.entityType;
					float num = 0f;
					float num2 = 0f;
					for (int k = 0; k < count; k++)
					{
						ShieldData shieldData2 = data.aliveProperty.shieldHitValueList.get_Item(k);
						if (shieldData2.isShowShieldUI)
						{
							num += (float)shieldData2.shieldHp;
							num2 += (float)shieldData2.shieldMaxHp;
						}
					}
					shieldInfo.shieldPer = ((num2 > 0f) ? (num / num2) : 0f);
					varList.AddObject(shieldInfo);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.UIRefreshEvent, varList);
				}
			}
			return result;
		}
	}

	public static bool ShieldOutputValue(EntityHandle executor, EntityHandle source, int outputType1, int outputType2, ref int outputDamage, int skillGroupId, bool isCritical, IElement element, float restraintValue)
	{
		bool result = false;
		using (new ProfilerScopeName("ShieldOutputValue"))
		{
			bool flag = false;
			AliveData data = executor.GetEntity<AliveEntity>().data;
			int count = data.aliveProperty.shieldOutputValueList.Count;
			if (count > 0)
			{
				int num = outputDamage;
				for (int i = 0; i < count; i++)
				{
					ShieldData shieldData = data.aliveProperty.shieldOutputValueList.get_Item(i);
					for (int j = 0; j < shieldData.absorbDamageTypes.Count; j++)
					{
						if (((shieldData.absorbDamageTypes.get_Item(j) == outputType1 || shieldData.absorbDamageTypes.get_Item(j) == 9) && (shieldData.absorbDamageElementTypes.get_Item(j) == outputType2 || shieldData.absorbDamageElementTypes.get_Item(j) == 10)) || shieldData.absorbDamageTypes.get_Item(0) == -1 || outputType1 == 11)
						{
							if (shieldData.shieldHp <= 0)
							{
								break;
							}
							GetHitPosition(executor);
							if (num < shieldData.shieldHp)
							{
								result = true;
								_ = shieldData.shieldHp;
								shieldData.shieldHp -= num;
								DamageRecord damageRecord = data.damageRecordProperty.DealDamage(source, num.ToFloat(), (BaseElement)element, (EDamageType)outputType1, (EDamageElementalType)outputType2, skillGroupId, isCritical, shieldData.id, (-num).ToFloat());
								damageRecord.RealDamage = 0f;
								damageRecord.restraintValue = restraintValue;
								damageRecord.isBreak = data.controlProperty.inWeakState;
								damageRecord.TargetEntity = executor;
								damageRecord.hpBefore = data.aliveProperty.LocalHp;
								damageRecord.hpAfter = data.aliveProperty.LocalHp;
								damageRecord.preShieldDamage = num;
								damageRecord.shieldedValue = num;
								damageRecord.BreakItemDmgRate = GetBreakItemDamageRate(element as DamageElement, executor);
								executor.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler?.Invoke(damageRecord);
								outputDamage = 0;
								num = 0;
								break;
							}
							int shieldHp = shieldData.shieldHp;
							DamageRecord damageRecord2 = data.damageRecordProperty.DealDamage(source, shieldData.shieldHp, (BaseElement)element, (EDamageType)outputType1, (EDamageElementalType)outputType2, skillGroupId, isCritical, shieldData.id, -shieldData.shieldHp);
							damageRecord2.RealDamage = 0f;
							damageRecord2.restraintValue = restraintValue;
							damageRecord2.isBreak = data.controlProperty.inWeakState;
							damageRecord2.TargetEntity = executor;
							damageRecord2.hpBefore = data.aliveProperty.LocalHp;
							damageRecord2.hpAfter = data.aliveProperty.LocalHp;
							damageRecord2.preShieldDamage = num;
							damageRecord2.shieldedValue = shieldHp;
							damageRecord2.BreakItemDmgRate = GetBreakItemDamageRate(element as DamageElement, executor);
							executor.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler?.Invoke(damageRecord2);
							num -= shieldData.shieldHp;
							outputDamage -= shieldData.shieldHp;
							shieldData.shieldHp = 0;
							shieldData.removeShieldHandler(data.entityId);
							result = true;
						}
					}
					if (shieldData.isShowShieldUI)
					{
						flag = true;
					}
					if (num <= 0)
					{
						break;
					}
				}
				if (flag)
				{
					VarList varList = VarList.Get();
					CombatShieldRefreshProcess.ShieldInfo shieldInfo = ClassManager.Get<CombatShieldRefreshProcess.ShieldInfo>();
					shieldInfo.entityId = data.entityId;
					shieldInfo.campType = data.campType;
					shieldInfo.entityType = data.entityType;
					float num2 = 0f;
					float num3 = 0f;
					for (int k = 0; k < count; k++)
					{
						ShieldData shieldData2 = data.aliveProperty.shieldOutputValueList.get_Item(k);
						if (shieldData2.isShowShieldUI)
						{
							num2 += (float)shieldData2.shieldHp;
							num3 += (float)shieldData2.shieldMaxHp;
						}
					}
					shieldInfo.shieldPer = ((num3 > 0f) ? (num2 / num3) : 0f);
					varList.AddObject(shieldInfo);
					EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.UIRefreshEvent, varList);
				}
			}
			return result;
		}
	}

	public static bool ChangeProperty(float output, ChangePropertyInfo elementConfig, EntityHandle exector, ref float changeValue, int counts = 1)
	{
		using (new ProfilerScopeName("ChangeProperty"))
		{
			AliveData data = exector.GetEntity<AliveEntity>().data;
			int attributeID = (int)elementConfig.attributeID;
			EPropertyCalculateType calculateType = elementConfig.calculateType;
			return data.aliveProperty.ChangeProperty(calculateType, attributeID, output, ref changeValue, counts, elementConfig.propertyTags);
		}
	}

	public static bool ResetProperty(ChangePropertyInfo elementConfig, EntityHandle exector, ref float changeValue)
	{
		using (new ProfilerScopeName("ChangeProperty"))
		{
			AliveData data = exector.GetEntity<AliveEntity>().data;
			int attributeID = (int)elementConfig.attributeID;
			EPropertyCalculateType calculateType = elementConfig.calculateType;
			return data.aliveProperty.ResetProperty(calculateType, attributeID, ref changeValue, elementConfig.propertyTags);
		}
	}

	public static Dictionary<int, AttrInfo> CalculateAttribute(TDTemplateValue baseValue, TDTemplateValue extralValue)
	{
		using (new ProfilerScopeName("CalculateAttribute"))
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (KeyValuePair<int, float> item in baseValue.GetBaseAttribute())
			{
				int key = item.Key;
				if (!extralValue.GetBaseAttribute().ContainsKey(key))
				{
					continue;
				}
				int num = 1;
				float num2 = extralValue.GetBaseAttribute().get_Item(key) * baseValue.GetBaseAttribute().get_Item(key);
				int[] battlePropertyRatioFilter = DataPropertyUtility.battlePropertyRatioFilter;
				for (int i = 0; i < battlePropertyRatioFilter.Length; i++)
				{
					if (battlePropertyRatioFilter[i] == key)
					{
						num = 10000;
					}
				}
				dictionary.Add(key, new AttrInfo
				{
					id = key,
					baseValue = num2 / (float)num,
					extraValue = 0f,
					percent = 0f
				});
			}
			return dictionary;
		}
	}

	public static Dictionary<int, AttrInfo> GetDefaultAttribute(TDTemplateValue baseValue)
	{
		using (new ProfilerScopeName("GetDefaultAttribute"))
		{
			Dictionary<int, AttrInfo> dictionary = new Dictionary<int, AttrInfo>();
			foreach (KeyValuePair<int, float> item in baseValue.GetBaseAttribute())
			{
				int key = item.Key;
				float baseValue2 = baseValue.GetBaseAttribute().get_Item(key);
				dictionary.Add(key, new AttrInfo
				{
					id = key,
					baseValue = baseValue2,
					extraValue = 0f,
					percent = 0f
				});
			}
			return dictionary;
		}
	}

	public static int GetBreakItemDamageRate(DamageElement element, EntityHandle entityHandle)
	{
		if (element != null)
		{
			IConfigTDamageElementParams iConfig = element.iConfig;
			if (iConfig != null && iConfig.collectionDamage)
			{
				WorldItemEntity worldItemEntity = entityHandle?.GetEntity<WorldItemEntity>();
				if (worldItemEntity != null && worldItemEntity.data.entityType == EEntityType.BreakableItem)
				{
					foreach (ConfigCollectionDamageValue2 item in iConfig.collectionDamageConfigs2)
					{
						if (item.id == worldItemEntity.worldData.spawnerId)
						{
							return item.damageRate;
						}
					}
					TDWorldItem data = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldItemEntity.worldData.spawnerId).resourceId);
					TDWorldBreakableOverwrite data2 = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(data.overwriteId);
					TDWorldBreakableTemplate data3 = TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(data.templateId);
					int num = 0;
					if (data2 != null && data2.toolTypeID != 0)
					{
						num = data2.toolTypeID;
					}
					else if (data3 != null && data3.toolTypeID != 0)
					{
						num = data3.toolTypeID;
					}
					foreach (ConfigCollectionDamageValue1 item2 in iConfig.collectionDamageConfigs1)
					{
						if (item2.toolType == (WorldConst.BreakItemToolType)num)
						{
							return item2.damageRate;
						}
					}
				}
			}
		}
		return 10000;
	}
}
