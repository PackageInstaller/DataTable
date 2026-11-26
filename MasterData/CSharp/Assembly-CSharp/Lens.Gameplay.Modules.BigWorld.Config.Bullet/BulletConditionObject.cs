using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletConditionObject
{
	public enum EValueConditionType
	{
		Normal,
		Range
	}

	public enum ERotationType
	{
		X,
		Y,
		Z
	}

	[Serializable]
	public struct RotationInfo
	{
		public ERotationType rotationType;

		public float angle;
	}

	[Serializable]
	public struct FloatValueInfo
	{
		public float minDistance;

		public float maxDistance;
	}

	[Serializable]
	public struct CustomVariable
	{
		public enum EMathOperatorType
		{
			Equal,
			NoEqual,
			GreaterThan,
			LessThan
		}

		public int variableKey;

		public float variableValue;

		public EMathOperatorType mathOperatorType;
	}

	public enum LoopType
	{
		TotalTime,
		LoopCount
	}

	public enum ETargetDirType
	{
		Left,
		Right,
		Forward
	}

	public List<CustomVariable> customVariables;

	public EBulletConditionType conditionType;

	public bool useBulletTarget;

	public List<RotationInfo> rotationInfos;

	public FloatValueInfo targetAngleInfo;

	public int eCollisionLayer;

	public int collisionLayerCount;

	public uint collisionEntityType;

	public uint collisionEntityTypeCount;

	public float moveDistance;

	public FloatValueInfo moveInfo;

	public EValueConditionType moveValueType;

	public int lifeTime;

	public float rayCastDistance;

	public float heightDistance = 2f;

	public bool useHeightCheck;

	public EValueConditionType heightDistanceType;

	public FloatValueInfo heightDistanceInfo;

	public bool realTarget;

	public Vector3 offset;

	public float targetPosDistance;

	public EValueConditionType targePosDistanceType;

	public FloatValueInfo targePosDistanceInfo;

	public int elementId;

	public bool sumInjectCount;

	public int injectCount;

	public Vector3 eulerOffset;

	public float radius;

	public float intervalTime;

	public ETargetType campType;

	public int skillBoardType;

	public int delayTime;

	public int loopInterval;

	public int totalTime;

	public int loopCount;

	public LoopType loopType;

	public ETargetDirType targetDirType;
}
