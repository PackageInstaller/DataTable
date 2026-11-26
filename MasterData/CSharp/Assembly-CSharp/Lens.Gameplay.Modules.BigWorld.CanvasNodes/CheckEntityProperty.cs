using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查Entity属性", 0)]
[Description("检查Entity的属性是否满足条件。")]
public class CheckEntityProperty : ConditionTask
{
	public enum TargetType
	{
		Single,
		List
	}

	public enum CheckType
	{
		[InspectorName("BattleProperty")]
		BattleProperty,
		[InspectorName("生命百分比")]
		HpPercent,
		[InspectorName("血条序号")]
		HpIndex,
		[InspectorName("战场定位")]
		BattleTag,
		[InspectorName("大招能量")]
		Sp
	}

	public TargetType targetType;

	[ShowIf("targetType", 0, false)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> target;

	[ShowIf("targetType", 1, false)]
	[BlackboardOnly]
	public BBParameter<List<EntityWrap>> targetList;

	[ShowIf("targetType", 1, false)]
	public ListCompareMethod listCompareMethod;

	[Name("检查类型", 0)]
	public CheckType checkType;

	[ShowIf("checkType", 0, false)]
	public EBattlePropertyType battlePropertyType;

	public CompareMethod compareMethod;

	public float value;

	[ShowIf("checkType", 3, false)]
	[Name("检测战场定位", 0)]
	public EHeroBattleTag battleTag;

	protected override string info
	{
		get
		{
			string text = ((checkType == CheckType.BattleProperty) ? battlePropertyType.ToName() : checkType.ToName());
			string text2 = ((targetType == TargetType.Single) ? target.ToString() : targetList.ToString());
			return $"{text2}的{text} {compareMethod.ToName()} {value}";
		}
	}

	protected override bool OnCheck()
	{
		if (!(target.value.entity?.entity is AliveEntity aliveEntity) || !aliveEntity.IsValid())
		{
			return false;
		}
		if (aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (targetType == TargetType.Single)
		{
			return Check(target.value.entity);
		}
		foreach (EntityWrap item in targetList.value)
		{
			if (item.entity.entity is AliveEntity aliveEntity2 && aliveEntity2.IsValid())
			{
				if (aliveEntity2.data.aliveState != EEntityAliveState.Alive)
				{
					return false;
				}
				bool flag = Check(item.entity);
				if (listCompareMethod == ListCompareMethod.All && !flag)
				{
					return false;
				}
				if ((listCompareMethod == ListCompareMethod.Any) & flag)
				{
					return true;
				}
			}
		}
		return listCompareMethod == ListCompareMethod.All;
	}

	private bool Check(EntityHandle _entity)
	{
		switch (checkType)
		{
		case CheckType.BattleProperty:
			return OperationTools.Compare(_entity.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue((int)battlePropertyType).ToFloat(), value, compareMethod, 0.01f);
		case CheckType.HpPercent:
		{
			float hp = _entity.GetEntity<AliveEntity>().data.aliveProperty.hp;
			float maxHp = _entity.GetEntity<AliveEntity>().data.aliveProperty.maxHp;
			return OperationTools.Compare(hp / maxHp, value, compareMethod, 0.01f);
		}
		case CheckType.HpIndex:
			return OperationTools.Compare(_entity.GetEntity<AliveEntity>().data.aliveProperty.hpIndex, value, compareMethod, 0.01f);
		case CheckType.BattleTag:
			return false;
		case CheckType.Sp:
			return OperationTools.Compare(_entity.GetEntity<AliveEntity>().data.aliveProperty.sp, value, compareMethod, 0.01f);
		default:
			return false;
		}
	}
}
