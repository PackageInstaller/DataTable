using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查当前单位左右两侧热力值相对不热的一侧", 0)]
[Description("在半径范围内,检查当前单位左右两侧热力值相对不热的一侧,左侧true,右侧返回false")]
public class CheckHeatValue : ConditionTask
{
	[Name("检测半径", 0)]
	public BBParameter<float> radius = 1f;

	[Name("注视目标", 0)]
	public BBParameter<EntityWrap> lookAtEntity;

	private List<EntityHandle> leftEntities;

	private List<EntityHandle> rightEntities;

	private List<float> leftHeat;

	private List<float> rightHeat;

	private float _HeatThresHold = 0.1f;

	protected override bool OnCheck()
	{
		if (lookAtEntity.value.entity?.entity == null)
		{
			return true;
		}
		return GetMaxHeat();
	}

	private bool GetMaxHeat()
	{
		ETargetType targetCampType = ETargetType.Ally;
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
		{
			targetCampType = ETargetType.Enemy;
		}
		else if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster)
		{
			targetCampType = ETargetType.Ally;
		}
		ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(entity.GetEntity<AliveEntity>().data.campType, targetCampType);
		if ((targetCampType2 & ECampTypeFilter.Player) != 0)
		{
			List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
			if (leftEntities == null)
			{
				leftEntities = new List<EntityHandle>();
			}
			if (rightEntities == null)
			{
				rightEntities = new List<EntityHandle>();
			}
			GetInRangeEntitys(allHeroes, leftEntities, rightEntities);
			return CalMaxHeatValueEntity(leftEntities, rightEntities);
		}
		if ((targetCampType2 & ECampTypeFilter.Monster) != 0)
		{
			List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
			if (leftEntities == null)
			{
				leftEntities = new List<EntityHandle>();
			}
			if (rightEntities == null)
			{
				rightEntities = new List<EntityHandle>();
			}
			GetInRangeEntitys(allMonsters, leftEntities, rightEntities);
			return CalMaxHeatValueEntity(leftEntities, rightEntities);
		}
		return true;
	}

	private void GetInRangeEntitys<T>(List<T> sources, List<EntityHandle> lResultList, List<EntityHandle> rResultList) where T : EntityHandle
	{
		lResultList.Clear();
		rResultList.Clear();
		if (sources == null || sources.Count <= 0)
		{
			return;
		}
		foreach (T source in sources)
		{
			if (source != entity)
			{
				Vector3 vec = lookAtEntity.value.entity.entity.transform.position - entity.GetEntity<AliveEntity>().data.transform.position;
				Vector3 lhs = Quaternion.Euler(0f, 90f, 0f) * vec.toXZ();
				Vector3 vec2 = source.entity.data.transform.position - entity.GetEntity<AliveEntity>().data.transform.position;
				if (Vector3.Dot(lhs, vec2.toXZ()) >= 0f)
				{
					rResultList.Add(source);
				}
				else
				{
					lResultList.Add(source);
				}
			}
		}
	}

	private bool CalMaxHeatValueEntity(List<EntityHandle> l, List<EntityHandle> r)
	{
		if (leftHeat == null)
		{
			leftHeat = new List<float>();
		}
		if (rightHeat == null)
		{
			rightHeat = new List<float>();
		}
		leftHeat.Clear();
		rightHeat.Clear();
		if (l == null || l.Count == 0)
		{
			leftHeat.Add(0f);
		}
		else
		{
			foreach (EntityHandle item5 in l)
			{
				if (!(item5.entity is AliveEntity aliveEntity) || aliveEntity.data.unitPropertyConfig == null)
				{
					continue;
				}
				float avoidnessHeatLevel = aliveEntity.data.unitPropertyConfig.avoidnessHeatLevel;
				float avoidnessHeatDecayRate = aliveEntity.data.unitPropertyConfig.avoidnessHeatDecayRate;
				float num = Vector3.Distance(aliveEntity.data.transform.position, entity.GetEntity<AliveEntity>().data.transform.position);
				float num2 = CalZeroHeatDistance(avoidnessHeatLevel, avoidnessHeatDecayRate);
				float value = radius.value;
				if (!(num2 + value <= num))
				{
					float num3 = Mathf.Max(num2, value);
					if (num >= num3)
					{
						float distance = num - num3;
						float item = CalHeatAtDistance(avoidnessHeatLevel, avoidnessHeatDecayRate, distance);
						leftHeat.Add(item);
					}
					else if (value >= num2)
					{
						leftHeat.Add(avoidnessHeatLevel);
					}
					else
					{
						float item2 = CalHeatAtDistance(avoidnessHeatLevel, avoidnessHeatDecayRate, num);
						leftHeat.Add(item2);
					}
				}
			}
		}
		if (r == null || r.Count == 0)
		{
			rightHeat.Add(0f);
		}
		else
		{
			foreach (EntityHandle item6 in r)
			{
				if (!(item6.entity is AliveEntity aliveEntity2) || aliveEntity2.data.unitPropertyConfig == null)
				{
					continue;
				}
				float avoidnessHeatLevel2 = aliveEntity2.data.unitPropertyConfig.avoidnessHeatLevel;
				float avoidnessHeatDecayRate2 = aliveEntity2.data.unitPropertyConfig.avoidnessHeatDecayRate;
				float num4 = Vector3.Distance(aliveEntity2.data.transform.position, entity.GetEntity<AliveEntity>().data.transform.position);
				float num5 = CalZeroHeatDistance(avoidnessHeatLevel2, avoidnessHeatDecayRate2);
				float value2 = radius.value;
				if (!(num5 + value2 <= num4))
				{
					float num6 = Mathf.Max(num5, value2);
					if (num4 >= num6)
					{
						float distance2 = num4 - num6;
						float item3 = CalHeatAtDistance(avoidnessHeatLevel2, avoidnessHeatDecayRate2, distance2);
						rightHeat.Add(item3);
					}
					else if (value2 >= num5)
					{
						rightHeat.Add(avoidnessHeatLevel2);
					}
					else
					{
						float item4 = CalHeatAtDistance(avoidnessHeatLevel2, avoidnessHeatDecayRate2, num4);
						rightHeat.Add(item4);
					}
				}
			}
		}
		float num7 = 0f;
		float num8 = 0f;
		foreach (float item7 in leftHeat)
		{
			if (item7 > num7)
			{
				num7 = item7;
			}
			num8 += item7;
		}
		float num9 = 0f;
		float num10 = 0f;
		foreach (float item8 in rightHeat)
		{
			if (item8 > num9)
			{
				num9 = item8;
			}
			num10 += item8;
		}
		if (num7 == num9 && num7 != 0f)
		{
			if (num8 <= num10)
			{
				return true;
			}
			return false;
		}
		return num7 <= num9;
	}

	private float CalZeroHeatDistance(float initialHeat, float heatDecayRate)
	{
		return (0f - Mathf.Log(_HeatThresHold / initialHeat)) / heatDecayRate;
	}

	private static float CalHeatAtDistance(float initialHeat, float heatDecayRate, float distance)
	{
		return initialHeat * Mathf.Exp((0f - heatDecayRate) * distance);
	}
}
