using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Description("")]
[Name("设置属性至黑板", 0)]
[Icon("", false, "")]
public class SetEntityPropertyToBB : ActionTask
{
	public enum PropertySource
	{
		BATTLE_INFO_PROPERTY,
		UNIT_PROPERTY,
		ANIMATOR_PROPERTY,
		CURRENT_MOVE_TYPE,
		WORLD_ENEMY_GROUP
	}

	public enum UnitPropertyType
	{
		[InspectorName("对峙距离")]
		ConfrontDistance
	}

	public enum AnimatorPropertyType
	{
		[InspectorName("动画覆写Id")]
		OverrideTypeId
	}

	public enum WorldEnemyGroupType
	{
		[InspectorName("大世界怪物组类型")]
		EnemyGroupType
	}

	public PropertySource propertySource;

	[Obsolete]
	private EBattlePropertyType battlePropertyType;

	public int battlePropertyTypeID;

	public UnitPropertyType unitPropertyType;

	public AnimatorPropertyType animatorPropertyType;

	public WorldEnemyGroupType enemyGroupType;

	[RequiredField]
	[BlackboardOnly]
	[Name("黑板参数", 0)]
	public BBParameter<float> BBVariable;

	protected override void OnUpdate()
	{
		switch (propertySource)
		{
		case PropertySource.BATTLE_INFO_PROPERTY:
		{
			float battlePropertyCurrentValue = entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(battlePropertyTypeID);
			BBVariable.value = battlePropertyCurrentValue;
			break;
		}
		case PropertySource.UNIT_PROPERTY:
			if (unitPropertyType == UnitPropertyType.ConfrontDistance)
			{
				BBVariable.value = entity.GetEntity<AliveEntity>().data.unitPropertyConfig.confrontDistance;
			}
			break;
		case PropertySource.ANIMATOR_PROPERTY:
			if (animatorPropertyType == AnimatorPropertyType.OverrideTypeId)
			{
				BBVariable.value = entity.GetEntity<AliveEntity>().data.animator.GetOverrideTypeId();
			}
			break;
		case PropertySource.CURRENT_MOVE_TYPE:
			BBVariable.value = (float)entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType;
			break;
		case PropertySource.WORLD_ENEMY_GROUP:
			if (enemyGroupType == WorldEnemyGroupType.EnemyGroupType)
			{
				AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
				if (aliveEntity != null && aliveEntity is MonsterEntity monsterEntity)
				{
					BBVariable.value = monsterEntity.data.BelongGroup.Config.enemyGroupType;
				}
			}
			break;
		}
		EndAction();
	}

	protected override void OnStop()
	{
	}
}
