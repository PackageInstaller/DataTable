using System;
using System.ComponentModel;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PositionRecorderBehaviorData : SkillBehaviorData
{
	[Serializable]
	public enum ETargetType
	{
		[Description("世界坐标")]
		WorldPosition,
		[Description("SkillLockTarget")]
		SkillLockTarget,
		[Description("Item")]
		Item,
		[Description("Pet")]
		Pet,
		[Description("Master")]
		Master,
		[Description("自身")]
		Self,
		[Description("怪物组配置位置")]
		MonsterGroupConfigPos,
		[Description("怪物出生的位置")]
		SpawnLocation,
		[Description("怪物进战时位置")]
		BattleFieldBornLocation,
		[Description("技能目标位置")]
		SkillTargetPosition,
		[Description("BlackBoardPos")]
		BlackBoardPos
	}

	public enum ETargetAxis
	{
		[Description("自身与目标的连线")]
		TargetToOwn,
		[Description("目标的朝向")]
		Forward,
		[Description("自身与主控英雄的连线")]
		TargetToMainControl
	}

	public enum EOrientationType
	{
		Self,
		World,
		Target,
		ToTarget
	}

	public bool hasTarget;

	public Vector3 worldPosition;

	public ETargetType targetType = ETargetType.Self;

	public EOrientationType orientationType;

	public int followItemId;

	public string blackBoardName;

	public Vector3 chosenPosition;

	public Vector3 posOffset = Vector3.zero;

	public Vector3 rotOffset = Vector3.zero;

	public string RecordMap = "";

	public override Type runtimeType => typeof(PositionRecorderBehavior);

	public override bool runOnRemote => false;
}
