using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TranslateBehaviorV2Data : SkillBehaviorData
{
	[Serializable]
	public class RandomPos
	{
		public Vector3 offsetPos;

		public int weight;
	}

	public enum ETranslateType
	{
		[Description("FixedDistance")]
		FixedDistance,
		[Description("FollowTarget")]
		FollowTarget,
		[Description("传送")]
		Teleportation,
		[Description("移到目标点")]
		MoveTowardsPoint,
		[Description("穿过目标")]
		MoveThroughUnit,
		[Description("实时追踪目标")]
		RealTimeFollowTarget,
		[Description("弹弹弹移动")]
		DuangDuangDuangMove,
		[Description("模拟RootMotion位移")]
		AnimationRootMotion
	}

	public enum ETranslateTargetType
	{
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
		BlackBoardPos,
		[Description("坐标变量")]
		RecordPos
	}

	public enum ETranslateTargetAxis
	{
		[Description("自身与目标的连线")]
		TargetToOwn,
		[Description("目标的朝向")]
		Forward,
		[Description("自身与主控英雄的连线")]
		TargetToMainControl
	}

	public enum EAngleOffsetType
	{
		Local,
		World,
		Target,
		ToTarget
	}

	public enum EOrientationType
	{
		[Description("保持自身朝向")]
		Self,
		[Description("朝向目标")]
		Target
	}

	public int followItemId;

	public bool followForward;

	public bool ground;

	public bool toGround;

	public bool awayFrom;

	public ETranslateTargetType targetType;

	public string blackBoardName;

	public string recordPosIndex;

	public bool translateInCamera;

	public ETranslateTargetAxis targetAxis;

	public bool ignoreEntityCollision;

	public ETranslateType type;

	public float moveDistance = 10f;

	public float m_angleOffset;

	public float maxHeight;

	public float spacing = 10f;

	public float maxDistance = 10f;

	public MyCurve heightCurve;

	public MyCurve distanceCurve;

	public MyCurve xDistanceCurve;

	public MyCurve zDistanceCurve;

	public bool accumulatedVelocity;

	public bool customSpace;

	public bool addSpacingToCustomSpace;

	public EAngleOffsetType posOffsetType;

	public Vector3 offsetPosition;

	public EOrientationType orientationType;

	public EAngleOffsetType angleOffsetType;

	public List<RandomPos> randomPositions;

	public float heightDiff;

	public bool ignoreLookAt;

	public string reboundFxMediaPackName;

	public int reboundFxDuration;

	public float reboundLossMoveDistance;

	public float reboundLossSpeed;

	public float moveSpeed;

	public int maxReboundCount;

	public Vector3 reboundFxOffsetPosition;

	public Vector3 reboundFxOffsetEuler;

	public Vector3 reboundFxScale;

	public List<TElementParams> reboundElementDataList = new List<TElementParams>();

	public override Type runtimeType => typeof(TranslateBehaviorV2);

	public override Type runtimeRemoteType => typeof(RemoteTranslateBehaviorV2);

	public override bool runOnRemote => true;
}
