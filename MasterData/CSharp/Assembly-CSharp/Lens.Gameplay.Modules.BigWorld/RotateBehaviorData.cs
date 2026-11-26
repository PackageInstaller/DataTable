using System;
using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class RotateBehaviorData : SkillBehaviorData
{
	public enum TargetType
	{
		[Description("锁定目标")]
		LockTarget,
		[Description("玩家操作的英雄")]
		MainHero,
		[Description("技能缓存目标点")]
		SkillTargetPosition,
		[Description("怪物组配置位置")]
		MonsterGroupConfigPos,
		[Description("怪物出生的位置")]
		SpawnLocation,
		[Description("怪物进战时位置")]
		BattleFieldBornLocation,
		[Description("瞄准目标位置")]
		AimTargetPosition,
		[Description("坐标变量")]
		RecordPosition
	}

	public enum RotateType
	{
		FixedSpeed,
		FixedTime,
		FixedAngle,
		AcceleratorSpeed
	}

	public TargetType targetType;

	public RotateType rotateType;

	public MyCurve curve;

	public string recordPositionIndex;

	public float maxRotateAngle = 360f;

	public float maxRotateSpeed = 360f;

	public float offsetAngle;

	public bool checkOnce;

	public bool recordFacing;

	public bool checkMinDisThreshold;

	public float minDisThreshold;

	public bool ignoreLookAt;

	public int acceleratorFrameCount;

	public bool enableIK;

	public string aimTransform;

	public bool leftAim;

	public bool rightAim;

	public override Type runtimeType => typeof(RotateBehavior);

	public override bool runOnRemote => true;
}
